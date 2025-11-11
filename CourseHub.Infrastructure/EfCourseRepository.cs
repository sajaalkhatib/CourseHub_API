// CourseHub.Infrastructure/Repositories/EfCourseRepository.cs
using CourseHub.Application.Interfaces;
using CourseHub.Domain.Entities;
using CourseHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseHub.Infrastructure.Repositories
{
    public class EfCourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;
        public EfCourseRepository(ApplicationDbContext context) => _context = context;

        public async Task<Course> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task DeleteAsync(int id)
        {
            var c = await _context.Courses.FindAsync(id);
            if (c == null) return;
            _context.Courses.Remove(c);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetAllAsync() =>
            await _context.Courses.AsNoTracking().ToListAsync();

        public async Task<Course?> GetByIdAsync(int id) =>
            await _context.Courses.FindAsync(id);

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }
    }
}
