using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using System;
using System.Collections.Generic;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {

        // EF Core DbContext for database operations
        private readonly StudentManagementDbContext _dbContext;

        // Constructor injects dependencies via Dependency Injection
        public StudentService(StudentManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Student> GetAll()
        {
            return _dbContext.Students.ToList();
        }
        public Student? GetById(int id)
        {
            return _dbContext.Students.FirstOrDefault(s => s.Id == id);
        }
        public Student Add(Student student)
        {
            _dbContext.Students.Add(student);
            _dbContext.SaveChangesAsync().Wait();
            return student;
        }
    }
}
