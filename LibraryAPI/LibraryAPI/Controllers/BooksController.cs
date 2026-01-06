using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /books?authorId=5
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] string? authorId)
        {
            var query = _context.Books.Include(b => b.Author).AsQueryable();

            if (!string.IsNullOrEmpty(authorId))
            {
                if (int.TryParse(authorId, out int authId))
                {
                     query = query.Where(b => b.AuthorId == authId);
                }
                else
                {
                     // Return empty list if authorId is invalid (e.g. overflow)
                     return new List<BookDto>();
                }
            }

            return await query
                .OrderBy(b => b.Id)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year,
                    AuthorId = b.AuthorId,
                    Author = new AuthorDto
                    {
                        Id = b.Author.Id,
                        FirstName = b.Author.FirstName,
                        LastName = b.Author.LastName
                    }
                })
                .ToListAsync();
        }

        // GET: /books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(string id)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
            {
                return NotFound();
            }

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                AuthorId = book.AuthorId,
                Author = new AuthorDto
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                }
            };
        }

        // POST: /books
        [HttpPost]
        public async Task<ActionResult<BookDto>> PostBook(CreateBookDto createBookDto)
        {
            // Verify author exists
            var author = await _context.Authors.FindAsync(createBookDto.AuthorId);
            if (author == null)
            {
                return BadRequest("Invalid AuthorId");
            }

            var book = new Book
            {
                Title = createBookDto.Title,
                Year = createBookDto.Year,
                AuthorId = createBookDto.AuthorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            
            // Reload to get author info or just construct it if we already have it
            // Better to load it properly or use the object we found
            
            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                AuthorId = book.AuthorId,
                Author = new AuthorDto
                {
                    Id = author.Id,
                    FirstName = author.FirstName,
                    LastName = author.LastName
                }
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
        }

        // PUT: /books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(string id, CreateBookDto bookDto)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }
            
            // Verify author exists if changed or always
            if (!_context.Authors.Any(a => a.Id == bookDto.AuthorId))
            {
                return BadRequest("Invalid AuthorId");
            }

            book.Title = bookDto.Title;
            book.Year = bookDto.Year;
            book.AuthorId = bookDto.AuthorId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(bookId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: /books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(string id)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
