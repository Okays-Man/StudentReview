using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.Models.Entities;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Interface
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedList<Student>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Student student, CancellationToken cancellationToken = default);
        void Update(Student student);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
        Task<List<Class>> GetClassesAsync(CancellationToken cancellationToken = default);
    }
}

