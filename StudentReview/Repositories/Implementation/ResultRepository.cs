using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Implementation
{
    public class ResultRepository : IResultRepository
    {
        private readonly AppDbContext _context;

        public ResultRepository(AppDbContext context) => _context = context;

        public async Task<PagedList<ResultDto>> GetPagedResultsByTermAndClassAsync(Guid termId, Guid classId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.Results.AsNoTracking()
                .Where(r => r.TermId == termId && r.Student!.ClassId == classId);

            var count = await query.CountAsync(cancellationToken);

            var rawItems = await query
                .OrderBy(r => r.Rank).ThenBy(r => r.Id)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(r => new {
                    r.Id,
                    StudentName = r.Student!.Name,
                    ClassName = r.Student.Class!.Name,
                    r.TermId,
                    TermName = r.Term!.Name,
                    r.ExamType,
                    r.TotalMarksObtained,
                    r.Percentage,
                    r.IsPassed,
                    r.Rank,
                    r.OverallRemarks,
                    r.PublishedAt,
                    Marks = r.SubjectMarks.Select(sm => new {
                        sm.SubjectId,
                        SubjectName = sm.Subject!.Name,
                        sm.MarksObtained,
                        sm.Subject.FullMarks,
                        sm.IsPassed,
                        sm.SubjectRemarks
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            var items = rawItems.Select(r => new ResultDto(
                r.Id,
                r.StudentName,
                r.ClassName,
                r.TermId,
                r.TermName,
                r.ExamType,
                r.TotalMarksObtained,
                r.Percentage,
                r.IsPassed,
                r.Rank,
                r.OverallRemarks,
                r.PublishedAt,
                r.Marks.Select(m => new ResultSubjectMarkDto(
                    m.SubjectId,
                    m.SubjectName,
                    m.MarksObtained,
                    m.FullMarks,
                    m.IsPassed,
                    m.SubjectRemarks
                )).ToList()
            )).ToList();

            return new PagedList<ResultDto>(items, count, pageNumber, pageSize);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetResultByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.Results.Remove(entity);
            }
        }

        public async Task<Result?> GetResultByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Results
                .Include(r => r.Term)
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Class)
                .Include(r => r.SubjectMarks)
                    .ThenInclude(sm => sm.Subject)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        }

        public async Task AddAsync(Result result, CancellationToken cancellationToken = default) => await _context.Results.AddAsync(result, cancellationToken);

        public void Update(Result result) => _context.Results.Update(result);

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default) => await _context.Results.CountAsync(cancellationToken);

        public async Task<double> GetAveragePassRateAsync(CancellationToken cancellationToken = default)
        {
            var total = await _context.Results.CountAsync(cancellationToken);
            if (total == 0) return 0;
            var passed = await _context.Results.CountAsync(r => r.IsPassed, cancellationToken);
            return (double)passed / total * 100;
        }

        public async Task RecalculateRanksAsync(Guid termId, Guid classId, CancellationToken cancellationToken = default)
        {
            var sql = @"
                WITH RankedResults AS (
                    SELECT r.Id, 
                           ROW_NUMBER() OVER(ORDER BY r.Percentage DESC, r.TotalMarksObtained DESC) AS NewRank
                    FROM Results r
                    INNER JOIN Students s ON r.StudentId = s.Id
                    WHERE r.TermId = {0} AND s.ClassId = {1} AND r.ExamType = 'Regular' AND r.IsPassed = 1
                )
                UPDATE r
                SET r.Rank = rr.NewRank
                FROM Results r
                INNER JOIN RankedResults rr ON r.Id = rr.Id;

                UPDATE r
                SET r.Rank = NULL
                FROM Results r
                INNER JOIN Students s ON r.StudentId = s.Id
                WHERE r.TermId = {0} AND s.ClassId = {1} AND (r.ExamType != 'Regular' OR r.IsPassed = 0);
            ";

            await _context.Database.ExecuteSqlRawAsync(sql, new object[] { termId, classId }, cancellationToken);
        }

        public async Task<IEnumerable<RecentResultDto>> GetRecentResultsAsync(int count, CancellationToken cancellationToken = default)
        {
            return await _context.Results
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Class)
                .Include(r => r.Term)
                .OrderByDescending(r => r.PublishedAt)
                .Select(r => new RecentResultDto(
                    r.Id,
                    r.Student != null ? r.Student.Name : "Unknown",
                    (r.Student != null && r.Student.Class != null) ? r.Student.Class.Name : "N/A",
                    r.Term != null ? r.Term.Name : "N/A",
                    r.Percentage,
                    r.IsPassed
                ))
                .Take(count)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Term>> GetTermsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Terms.OrderBy(t => t.Name).ToListAsync(cancellationToken);
        }
    }
}