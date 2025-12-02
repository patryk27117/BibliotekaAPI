using BibliotekaAPI.Data;
using BibliotekaAPI.DTOs;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
        {
            return await _context.Copies.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Copy>> GetCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null) return NotFound();
            return copy;
        }

        [HttpPost]
        public async Task<ActionResult<Copy>> CreateCopy(CreateCopyDto dto)
        {
            if (!await _context.Books.AnyAsync(b => b.Id == dto.BookId))
                return BadRequest("Invalid BookId");

            var copy = new Copy { BookId = dto.BookId };
            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copy);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null) return NotFound();

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}