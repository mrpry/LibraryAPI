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
    [Route("copies")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly LibraryContext _context;

        public CopiesController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /copies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyDto>>> GetCopies()
        {
            return await _context.Copies
                .OrderBy(c => c.Id)
                .Select(c => new CopyDto
                {
                    Id = c.Id,
                    BookId = c.BookId
                })
                .ToListAsync();
        }

        // GET: /copies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CopyDto>> GetCopy(string id)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

            var copy = await _context.Copies.FindAsync(copyId);

            if (copy == null)
            {
                return NotFound();
            }

            return new CopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId
            };
        }

        // POST: /copies
        [HttpPost]
        public async Task<ActionResult<CopyDto>> PostCopy(CreateCopyDto createCopyDto)
        {
             // Verify book exists
            if (!_context.Books.Any(b => b.Id == createCopyDto.BookId))
            {
                return BadRequest("Invalid BookId");
            }

            var copy = new Copy
            {
                BookId = createCopyDto.BookId
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            var copyDto = new CopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId
            };

            return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copyDto);
        }

        // PUT: /copies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopy(string id, CreateCopyDto copyDto)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

             // Verify book exists
            if (!_context.Books.Any(b => b.Id == copyDto.BookId))
            {
                return BadRequest("Invalid BookId");
            }

            var copy = await _context.Copies.FindAsync(copyId);
            if (copy == null)
            {
                return NotFound();
            }

            copy.BookId = copyDto.BookId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CopyExists(copyId))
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

        // DELETE: /copies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(string id)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

            var copy = await _context.Copies.FindAsync(copyId);
            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CopyExists(int id)
        {
            return _context.Copies.Any(e => e.Id == id);
        }
    }
}
