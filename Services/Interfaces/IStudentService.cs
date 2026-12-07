using ORMApp.Helpers.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMApp.Services.Interfaces
{
    internal interface IStudentService
    {
        Task CreateAsync(StudentCreateDto model);
    }
}
