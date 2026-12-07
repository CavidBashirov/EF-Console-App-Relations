using ORMApp.Models;

namespace ORMApp.Services.Interfaces
{
    internal interface IBookService
    {
        Task CreateAsync(Book book);
        Task<IEnumerable<Book>> GetAllAsync();
    }
}
