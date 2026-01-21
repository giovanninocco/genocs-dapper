using Dapper;
using Genocs.DapperDemo.Domain.Data;
using Genocs.DapperDemo.Domain.Models;
using System.Data;

namespace Genocs.DapperDemo.Domain.Repositories;

public class BookRepository : IBookRepository
{
    private readonly DapperContext _context;

    public BookRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        var query = @"
                SELECT b.*, g.* 
                FROM Books b
                LEFT JOIN BookGenres bg ON b.Id = bg.BookId
                LEFT JOIN Genres g ON bg.GenreId = g.Id";

        using var connection = _context.CreateConnection();
        var bookDictionary = new Dictionary<int, Book>();

        var books = await connection.QueryAsync<Book, Genre, Book>(
            query,
            (book, genre) =>
            {
                if (!bookDictionary.TryGetValue(book.Id, out var currentBook))
                {
                    currentBook = book;
                    bookDictionary.Add(currentBook.Id, currentBook);
                }

                if (genre != null)
                {
                    currentBook.Genres.Add(genre);
                }

                return currentBook;
            },
            splitOn: "Id"
        );

        return bookDictionary.Values;
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        var query = @"
                SELECT b.*, g.* 
                FROM Books b
                LEFT JOIN BookGenres bg ON b.Id = bg.BookId
                LEFT JOIN Genres g ON bg.GenreId = g.Id
                WHERE b.Id = @Id";

        using var connection = _context.CreateConnection();
        var bookDictionary = new Dictionary<int, Book>();

        var books = await connection.QueryAsync<Book, Genre, Book>(
            query,
            (book, genre) =>
            {
                if (!bookDictionary.TryGetValue(book.Id, out var currentBook))
                {
                    currentBook = book;
                    bookDictionary.Add(currentBook.Id, currentBook);
                }

                if (genre != null)
                {
                    currentBook.Genres.Add(genre);
                }

                return currentBook;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return bookDictionary.Values.FirstOrDefault();
    }

    public async Task<int> CreateBookAsync(Book book)
    {
        var query = "INSERT INTO Books (Title, Author, Price, Stock) VALUES (@Title, @Author, @Price, @Stock); SELECT CAST(SCOPE_IDENTITY() as int)";

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        
        try
        {
            var id = await connection.QuerySingleAsync<int>(query, book, transaction);
            
            if (book.Genres != null && book.Genres.Any())
            {
                var genreLinks = book.Genres.Select(g => new { BookId = id, GenreId = g.Id });
                var linkQuery = "INSERT INTO BookGenres (BookId, GenreId) VALUES (@BookId, @GenreId)";
                await connection.ExecuteAsync(linkQuery, genreLinks, transaction);
            }

            transaction.Commit();
            return id;
        }
        catch(Exception)
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateBookAsync(Book book)
    {
        var query = "UPDATE Books SET Title = @Title, Author = @Author, Price = @Price, Stock = @Stock WHERE Id = @Id";
        var deleteLinks = "DELETE FROM BookGenres WHERE BookId = @Id";
        var insertLinks = "INSERT INTO BookGenres (BookId, GenreId) VALUES (@BookId, @GenreId)";

        using var connection = _context.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(query, book, transaction);
            await connection.ExecuteAsync(deleteLinks, new { Id = book.Id }, transaction);

            if (book.Genres != null && book.Genres.Any())
            {
                 var genreLinks = book.Genres.Select(g => new { BookId = book.Id, GenreId = g.Id });
                 await connection.ExecuteAsync(insertLinks, genreLinks, transaction);
            }

            transaction.Commit();
        }
        catch(Exception)
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task DeleteBookAsync(int id)
    {
        var query = "DELETE FROM Books WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(query, new { Id = id });
    }
}
