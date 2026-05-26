using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentReview.Data;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Students
                .Include(s => s.Class)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagedList<Student>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var count = await _context.Students.CountAsync(cancellationToken);
            var items = await _context.Students
                .Include(s => s.Class)
                .OrderBy(s => s.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedList<Student>(items, count, pageNumber, pageSize);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.Students.Remove(entity);
            }
        }

        public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Students
                .Include(s => s.Class)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task AddAsync(Student student, CancellationToken cancellationToken = default) => await _context.Students.AddAsync(student, cancellationToken);

        public void Update(Student student) => _context.Students.Update(student);

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default) => await _context.Students.CountAsync(cancellationToken);

        public async Task<List<Class>> GetClassesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Classes.OrderBy(c => c.Name).ToListAsync(cancellationToken);
        }
    }
}