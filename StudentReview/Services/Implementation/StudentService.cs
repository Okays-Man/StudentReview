using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public StudentService(IStudentRepository studentRepo, IUnitOfWork unitOfWork, ICacheService cache)
        {
            _studentRepo = studentRepo;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.StudentsList, async ct =>
            {
                var students = await _studentRepo.GetAllAsync(ct);
                return students.Select(s => new StudentDto(s.Id, s.Name, s.RollNumber, s.ClassId, s.Class?.Name ?? "Unknown", s.GuardianName)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<StudentDto>();
        }

        public async Task<PagedList<StudentDto>> GetPagedStudentsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{CacheKeys.Prefix}{CacheKeys.StudentsPagePrefix}{pageNumber}_{pageSize}";
            return await _cache.GetOrSetAsync(cacheKey, async ct =>
            {
                var paged = await _studentRepo.GetPagedAllAsync(pageNumber, pageSize, ct);
                var dtos = paged.Items.Select(s => new StudentDto(s.Id, s.Name, s.RollNumber, s.ClassId, s.Class?.Name ?? "Unknown", s.GuardianName)).ToList();
                return new PagedList<StudentDto>(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
            }, TimeSpan.FromHours(1), CacheKeys.StudentsPagePrefix, cancellationToken) ?? new PagedList<StudentDto>();
        }

        public async Task<StudentDto?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Student(id), async ct =>
            {
                var student = await _studentRepo.GetByIdAsync(id, ct);
                if (student == null) return null;
                return new StudentDto(student.Id, student.Name, student.RollNumber, student.ClassId, student.Class?.Name ?? "Unknown", student.GuardianName);
            }, TimeSpan.FromHours(2), CacheKeys.StudentPrefix, cancellationToken);
        }

        public async Task CreateStudentAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
        {
            var student = new Student(Guid.NewGuid(), dto.Name, dto.RollNumber, dto.ClassId, dto.GuardianName);
            await _studentRepo.AddAsync(student, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearStudentCachesAsync(null, cancellationToken);
        }

        public async Task UpdateStudentAsync(Guid id, StudentDto dto, CancellationToken cancellationToken = default)
        {
            var student = await _studentRepo.GetByIdAsync(id, cancellationToken);
            if (student == null) throw new KeyNotFoundException("Student record not found.");

            student.UpdateDetails(dto.Name, dto.RollNumber, dto.ClassId, dto.GuardianName);
            _studentRepo.Update(student);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearStudentCachesAsync(id, cancellationToken);
        }

        public async Task DeleteStudentAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _studentRepo.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearStudentCachesAsync(id, cancellationToken);
        }

        public async Task<List<ClassDto>> GetClassesAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.ClassesList, async ct =>
            {
                var classes = await _studentRepo.GetClassesAsync(ct);
                return classes.Select(c => new ClassDto(c.Id, c.Name)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<ClassDto>();
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _studentRepo.GetTotalCountAsync(cancellationToken);
        }

        private async Task ClearStudentCachesAsync(Guid? id = null, CancellationToken cancellationToken = default)
        {
            var keys = new List<string>
            {
                CacheKeys.Prefix + CacheKeys.StudentsList,
                CacheKeys.Prefix + CacheKeys.Dashboard
            };
            if (id.HasValue) keys.Add(CacheKeys.Prefix + CacheKeys.Student(id.Value));

            var prefixes = new List<string>
            {
                CacheKeys.StudentsPagePrefix,
                CacheKeys.ResultsPagePrefix,
                CacheKeys.ResultPrefix
            };

            await _cache.RemoveMultipleAsync(keys, prefixes, cancellationToken);
        }
    }
}