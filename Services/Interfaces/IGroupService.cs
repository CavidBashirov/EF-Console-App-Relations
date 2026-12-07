using ORMApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMApp.Services.Interfaces
{
    internal interface IGroupService
    {
        Task<IEnumerable<Group>> GetAllAsync();
    }
}
