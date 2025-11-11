// CourseHub.Application/Interfaces/ICourseRepository.cs
using CourseHub.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseHub.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course> AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
    }
}
