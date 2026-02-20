using Microsoft.EntityFrameworkCore;
using StudentVibe.Application.Repositories;
using StudentVibe.Domain.Entities;
using StudentVibe.Infrastructure.Persistence;

namespace StudentVibe.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _db;

        public StudentRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Student> AddAsync(Student student)
        {
            student.Id = Guid.NewGuid();
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return student;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Students.FindAsync(id);
            if (entity == null) return;
            _db.Students.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _db.Students.AsNoTracking().ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(Guid id)
        {
            return await _db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(Student student)
        {
            var existing = await _db.Students.FindAsync(student.Id);
            if (existing == null) return;
            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.Email = student.Email;
            existing.DateOfBirth = student.DateOfBirth;
            await _db.SaveChangesAsync();
        }
    }
}