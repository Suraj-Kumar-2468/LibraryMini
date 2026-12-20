using Librarymini.Models;

namespace Librarymini.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book> CreateAsync(CreateBookDto request);
    Task<bool> DeleteAsync(int id);
}