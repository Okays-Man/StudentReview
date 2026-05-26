using Microsoft.EntityFrameworkCore;
using StudentReview.Data;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Implementation
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;

        public SubjectRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Subject>> GetAllAsync(CancellationToken cancellationToken = default) => await _context.Subjects.ToListAsync(cancellationToken);

        public async Task<PagedList<Subject>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var count = await _context.Subjects.CountAsync(cancellationToken);
            var items = await _context.Subjects
                .OrderBy(s => s.Code)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedList<Subject>(items, count, pageNumber, pageSize);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.Subjects.Remove(entity);
            }
        }

        public async Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => await _context.Subjects.FindAsync(new object[] { id }, cancellationToken);

        public async Task AddAsync(Subject subject, CancellationToken cancellationToken = default) => await _context.Subjects.AddAsync(subject, cancellationToken);

        public void Update(Subject subject) => _context.Subjects.Update(subject);

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default) => await _context.Subjects.CountAsync(cancellationToken);
    }
}