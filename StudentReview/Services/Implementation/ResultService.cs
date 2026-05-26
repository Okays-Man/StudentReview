using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultRepo;
        private readonly IStudentRepository _studentRepo;
        private readonly ISubjectRepository _subjectRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAIService _aiService;
        private readonly ILogger<ResultService> _logger;
        private readonly ICacheService _cache;

        public ResultService(
            IResultRepository resultRepo,
            IStudentRepository studentRepo,
            ISubjectRepository subjectRepo,
            IUnitOfWork unitOfWork,
            IAIService aiService,
            ILogger<ResultService> logger,
            ICacheService cache)
        {
            _resultRepo = resultRepo;
            _studentRepo = studentRepo;
            _subjectRepo = subjectRepo;
            _unitOfWork = unitOfWork;
            _aiService = aiService;
            _logger = logger;
            _cache = cache;
        }

        public async Task<PagedList<ResultDto>> GetResultsByTermAndClassPagedAsync(Guid termId, Guid classId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{CacheKeys.Prefix}{CacheKeys.ResultsPagePrefix}{termId}_{classId}_{pageNumber}_{pageSize}";
            return await _cache.GetOrSetAsync(cacheKey, async ct =>
            {
                var resultsPaged = await _resultRepo.GetPagedResultsByTermAndClassAsync(termId, classId, pageNumber, pageSize, ct);
                return resultsPaged;
            }, TimeSpan.FromHours(1), CacheKeys.ResultsPagePrefix, cancellationToken) ?? new PagedList<ResultDto>();
        }

        public async Task<ResultDto?> GetResultByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Result(id), async ct =>
            {
                var result = await _resultRepo.GetResultByIdAsync(id, ct);
                return result == null ? null : MapToDto(result);
            }, TimeSpan.FromHours(2), CacheKeys.ResultPrefix, cancellationToken);
        }

        public async Task<Guid> PublishResultAsync(CreateResultDto dto, CancellationToken cancellationToken = default)
        {
            var student = await _studentRepo.GetByIdAsync(dto.StudentId, cancellationToken)
                ?? throw new KeyNotFoundException("Student record not found.");

            var subjects = await _subjectRepo.GetAllAsync(cancellationToken);
            var subjectDict = subjects.ToDictionary(s => s.Id);

            var resultId = Guid.NewGuid();
            var result = new Result(resultId, dto.StudentId, dto.TermId, dto.ExamType);

            foreach (var inputMark in dto.SubjectMarks)
            {
                if (!subjectDict.TryGetValue(inputMark.SubjectId, out var subject))
                    throw new KeyNotFoundException($"Subject with ID {inputMark.SubjectId} not found.");

                result.AddOrUpdateSubjectMark(Guid.NewGuid(), subject, inputMark.MarksObtained, string.Empty);
            }

            result.Recalculate(subjectDict);

            var subjectsInput = dto.SubjectMarks.Select(inputMark =>
            {
                var s = subjectDict[inputMark.SubjectId];
                return (inputMark.SubjectId, s.Code, s.Name, inputMark.MarksObtained, s.FullMarks, s.PassMarks);
            }).ToList();

            var (overallRemarks, subjectRemarks) = await _aiService.GenerateReportCardRemarksAsync(
                student.Name,
                result.TotalMarksObtained,
                result.SubjectMarks.Sum(sm => subjectDict[sm.SubjectId].FullMarks),
                result.Percentage,
                result.IsPassed,
                subjectsInput,
                cancellationToken
            );

            result.SetOverallRemarks(overallRemarks);
            foreach (var sm in result.SubjectMarks)
            {
                if (subjectRemarks.TryGetValue(sm.SubjectId, out var remark))
                {
                    var s = subjectDict[sm.SubjectId];
                    sm.UpdateMarks(sm.MarksObtained, s.PassMarks, remark);
                }
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _resultRepo.AddAsync(result, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await RecalculateRanksAsync(dto.TermId, student.ClassId, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                await ClearResultCachesAsync(cancellationToken);

                return resultId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish results");
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task UpdateResultAsync(Guid id, EditResultDto dto, CancellationToken cancellationToken = default)
        {
            var result = await _resultRepo.GetResultByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException("Result not found.");

            var student = result.Student!;
            var subjects = (await _subjectRepo.GetAllAsync(cancellationToken)).ToDictionary(s => s.Id);

            result.UpdateDetails(dto.TermId, dto.ExamType);
            bool triggerAiRegeneration = false;

            foreach (var inputMark in dto.SubjectMarks)
            {
                var existingMark = result.SubjectMarks.FirstOrDefault(sm => sm.SubjectId == inputMark.SubjectId);
                if (existingMark == null) continue;

                var subject = subjects[existingMark.SubjectId];

                if (existingMark.MarksObtained != inputMark.MarksObtained)
                {
                    triggerAiRegeneration = true;
                    result.AddOrUpdateSubjectMark(existingMark.Id, subject, inputMark.MarksObtained, string.Empty);
                }
            }

            result.Recalculate(subjects);

            if (triggerAiRegeneration)
            {
                var subjectsInput = result.SubjectMarks.Select(sm =>
                {
                    var s = subjects[sm.SubjectId];
                    return (sm.SubjectId, s.Code, s.Name, sm.MarksObtained, s.FullMarks, s.PassMarks);
                }).ToList();

                var (overallRemarks, subjectRemarks) = await _aiService.GenerateReportCardRemarksAsync(
                    student.Name,
                    result.TotalMarksObtained,
                    result.SubjectMarks.Sum(sm => subjects[sm.SubjectId].FullMarks),
                    result.Percentage,
                    result.IsPassed,
                    subjectsInput,
                    cancellationToken
                );

                result.SetOverallRemarks(overallRemarks);
                foreach (var sm in result.SubjectMarks)
                {
                    if (subjectRemarks.TryGetValue(sm.SubjectId, out var remark))
                    {
                        var s = subjects[sm.SubjectId];
                        sm.UpdateMarks(sm.MarksObtained, s.PassMarks, remark);
                    }
                }
            }

            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                _resultRepo.Update(result);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await RecalculateRanksAsync(result.TermId, student.ClassId, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                await ClearResultCachesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update results");
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task DeleteResultAsync(Guid id, CancellationToken cancellationToken = default)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await _resultRepo.GetResultByIdAsync(id, cancellationToken);
                if (result != null)
                {
                    var termId = result.TermId;
                    var classId = result.Student!.ClassId;

                    await _resultRepo.DeleteAsync(id, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    await RecalculateRanksAsync(termId, classId, cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    await ClearResultCachesAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete result");
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task RecalculateRanksAsync(Guid termId, Guid classId, CancellationToken cancellationToken = default)
        {
            await _resultRepo.RecalculateRanksAsync(termId, classId, cancellationToken);
            _logger.LogInformation("Relative ranks successfully updated for Term ID: {TermId}, Class ID: {ClassId}.", termId, classId);
        }

        public async Task<List<TermDto>> GetTermsAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.TermsList, async ct =>
            {
                var terms = await _resultRepo.GetTermsAsync(ct);
                return terms.Select(t => new TermDto(t.Id, t.Name)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<TermDto>();
        }

        public async Task<List<ClassDto>> GetClassesAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.ClassesList, async ct =>
            {
                var classes = await _studentRepo.GetClassesAsync(ct);
                return classes.Select(c => new ClassDto(c.Id, c.Name)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<ClassDto>();
        }

        private async Task ClearResultCachesAsync(CancellationToken cancellationToken = default)
        {
            var keys = new List<string> { CacheKeys.Prefix + CacheKeys.Dashboard };
            var prefixes = new List<string> { CacheKeys.ResultsPagePrefix, CacheKeys.ResultPrefix };

            await _cache.RemoveMultipleAsync(keys, prefixes, cancellationToken);
        }

        private ResultDto MapToDto(Result r)
        {
            return new ResultDto(
                r.Id,
                r.Student?.Name ?? "Unknown",
                r.Student?.Class?.Name ?? "N/A",
                r.TermId,
                r.Term?.Name ?? "Unknown",
                r.ExamType,
                r.TotalMarksObtained,
                r.Percentage,
                r.IsPassed,
                r.Rank,
                r.OverallRemarks,
                r.PublishedAt,
                r.SubjectMarks.Select(sm => new ResultSubjectMarkDto(
                    sm.SubjectId,
                    sm.Subject?.Name ?? "Unknown",
                    sm.MarksObtained,
                    sm.Subject?.FullMarks ?? 100,
                    sm.IsPassed,
                    sm.SubjectRemarks
                )).ToList()
            );
        }
    }
}