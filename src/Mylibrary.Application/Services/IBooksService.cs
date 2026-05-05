using MyLibrary.Application.DTOs;
using MyLibrary.Domain.Entities;
namespace MyLibrary.Application.Services;

// Esta interfaz define el "contrato" que debe cumplir cualquier servicio de libros.
// Gracias a esto, el controlador no necesita saber CÓMO está implementado el servicio,
// solo necesita saber QUÉ puede hacer. Eso es Inversión de Control (IoC).
public interface IBooksService
{
    Book AddBook(BookDTO bookDTO);

    List<Book> GetBooks();

    List<Book> GetBooksByFilter(string? title, string? author);

    Book? UpdateBook(Guid id, BookDTO bookDTO);

    bool DeleteBook(Guid id);
}
