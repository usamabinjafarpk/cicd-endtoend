using System;
using Microsoft.EntityFrameworkCore;
using Rev.Models;

namespace Rev.Repositories
{
    public class BookRepository : IBookRepository
    {

        private readonly BookContext _context;

        public BookRepository(BookContext context)
        {
            _context = context;
        }

        public async Task<List<Books>> GetAllBooks()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Books> GetById(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task AddBook(Books book)
        {
            Console.WriteLine("Before Save");
            _context.Books.Add(book);
            var result = await _context.SaveChangesAsync();
            Console.WriteLine("After Save, Rows affected = " + result);
        }
        public async Task DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
    }
}
