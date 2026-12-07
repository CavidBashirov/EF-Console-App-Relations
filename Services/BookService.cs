using Microsoft.EntityFrameworkCore;
using ORMApp.Data;
using ORMApp.Models;
using ORMApp.Services.Interfaces;

namespace ORMApp.Services
{
    internal class BookService : IBookService
    {
        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }
    }
}
