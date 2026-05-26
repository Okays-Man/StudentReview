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
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;

        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Class>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Classes.OrderBy(c => c.Name).ToListAsync(cancellationToken);
        }

        public async Task<PagedList<Class>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var count = await _context.Classes.CountAsync(cancellationToken);
            var items = await _context.Classes
                .OrderBy(c => c.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedList<Class>(items, count, pageNumber, pageSize);
        }

        public async Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Classes.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task AddAsync(Class entity, CancellationToken cancellationToken = default)
        {
            await _context.Classes.AddAsync(entity, cancellationToken);
        }

        public void Update(Class entity)
        {
            _context.Classes.Update(entity);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.Classes.Remove(entity);
            }
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Classes.CountAsync(cancellationToken);
        }
    }
}