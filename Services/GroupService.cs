using Microsoft.EntityFrameworkCore;
using ORMApp.Data;
using ORMApp.Models;
using ORMApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMApp.Services
{
    internal class GroupService : IGroupService
    {
        private readonly AppDbContext _context;
        public GroupService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Group>> GetAllAsync()
        {
            var groups = await _context.Groups.Include(m=>m.Room).ToListAsync();
            return groups;
        }
    }
}
