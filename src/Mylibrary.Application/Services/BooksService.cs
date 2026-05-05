using System;
using MyLibrary.Application.DTOs;
using MyLibrary.Domain.Entities;

namespace MyLibrary.Application.Services;

// BooksService ahora "implementa" la interfaz IBooksService.
// Eso significa que promete tener todos los métodos que la interfaz define.
public class BooksService : IBooksService
{
    private readonly List<Book> _books;

    public BooksService()
    {
        _books = new List<Book>();
    }

    public Book AddBook(BookDTO bookDTO)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = bookDTO.Title,
            Author = bookDTO.Author
        };

        _books.Add(book);
        return book;
    }

    public List<Book> GetBooks()
    {
        return _books;
    }

    public List<Book> GetBooksByFilter(string? title, string? author)
    {
        return _books
            .Where(book =>
                (string.IsNullOrWhiteSpace(title) || book.Title.Contains(title, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(author) || book.Author.Contains(author, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public Book? UpdateBook(Guid id, BookDTO bookDTO)
    {
        var existingBook = _books.FirstOrDefault(book => book.Id == id);
        if (existingBook is null)
        {
            return null;
        }

        existingBook.Title = bookDTO.Title;
        existingBook.Author = bookDTO.Author;

        return existingBook;
    }

    public bool DeleteBook(Guid id)
    {
        var existingBook = _books.FirstOrDefault(book => book.Id == id);
        if (existingBook is null)
        {
            return false;
        }

        _books.Remove(existingBook);
        return true;
    }
}
