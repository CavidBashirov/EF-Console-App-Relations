using ORMApp.Data;
using ORMApp.Helpers.DTOs.Students;
using ORMApp.Models;
using ORMApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMApp.Services
{
    internal class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(StudentCreateDto model)
        {
            StudentInfo stuInfo = new()
            {
                Age = model.Age,
                Email = model.Email,
                Address = model.Address
            };

            Student stu = new()
            {
                FullName = model.FullName,
                StudentInfo = stuInfo
            };

            await _context.Students.AddAsync(stu);
            await _context.SaveChangesAsync();
        }
    }
}
