
using BookShelf.Models;

namespace BookShelf.Services;

public class BookRepository
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Pages = 480 },
        new Book { Id = 2, Title = "Преступление и наказание", Author = "Фёдор Достоевский", Year = 1866, Pages = 671 }
    };
    private int _nextId = 3;

    public IEnumerable<Book> GetAll() => _books;

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public void Add(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
    }

    public void Update(Book book)
    {
        var existing = GetById(book.Id);
        if (existing is null) return;
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Year = book.Year;
        existing.Pages = book.Pages;
    }

    public void Delete(int id)
    {
        var book = GetById(id);
        if (book is not null) _books.Remove(book);
    }
}
