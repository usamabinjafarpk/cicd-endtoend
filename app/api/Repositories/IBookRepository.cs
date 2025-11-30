using Rev.Models;

namespace Rev.Repositories
{
    public interface IBookRepository
    {
        Task<List<Books>> GetAllBooks();
        Task<Books> GetById(int id);
        Task AddBook(Books book);
        Task DeleteBook(int id);
    }
}
