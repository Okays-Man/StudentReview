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
    public class TermRepository : ITermRepository
    {
        private readonly AppDbContext _context;

        public TermRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Term>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Terms.OrderBy(t => t.Name).ToListAsync(cancellationToken);
        }

        public async Task<PagedList<Term>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var count = await _context.Terms.CountAsync(cancellationToken);
            var items = await _context.Terms
                .OrderBy(t => t.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedList<Term>(items, count, pageNumber, pageSize);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.Terms.Remove(entity);
            }
        }
        public async Task<Term?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Terms.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task AddAsync(Term entity, CancellationToken cancellationToken = default)
        {
            await _context.Terms.AddAsync(entity, cancellationToken);
        }

        public void Update(Term entity)
        {
            _context.Terms.Update(entity);
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Terms.CountAsync(cancellationToken);
        }
    }
}