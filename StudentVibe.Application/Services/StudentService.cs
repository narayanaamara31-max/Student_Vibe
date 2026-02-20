using StudentVibe.Application.DTOs;
using StudentVibe.Application.Repositories;
using StudentVibe.Domain.Entities;

namespace StudentVibe.Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _repo.GetAllAsync();
            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            }).ToList();
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return null;
            return new StudentDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            };
        }

        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth
            };
            var created = await _repo.AddAsync(student);
            dto.Id = created.Id;
            return dto;
        }

        public async Task UpdateAsync(Guid id, StudentDto dto)
        {
            var student = new Student
            {
                Id = id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth
            };
            await _repo.UpdateAsync(student);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}