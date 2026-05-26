using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public interface IClassService
    {
        Task<PagedList<ClassDto>> GetPagedClassesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<IEnumerable<ClassDto>> GetAllClassesAsync(CancellationToken cancellationToken = default);
        Task<ClassDto?> GetClassByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateClassAsync(string name, CancellationToken cancellationToken = default);
        Task UpdateClassAsync(Guid id, string name, CancellationToken cancellationToken = default);
        Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}