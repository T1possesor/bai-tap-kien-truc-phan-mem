using Microsoft.EntityFrameworkCore;
using SampleAPI.Data;
using SampleAPI.Models;

namespace SampleAPI.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAsync() =>
        await _context.Books.ToListAsync();

    public async Task<Book?> GetAsync(int id) =>
        await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

    public async Task CreateAsync(Book newBook)
    {
        _context.Books.Add(newBook);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, Book updatedBook)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book == null) return;

        book.Name = updatedBook.Name;
        book.Price = updatedBook.Price;
        book.Category = updatedBook.Category;
        book.Author = updatedBook.Author;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book == null) return;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
}