using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {

        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all authors
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AuthorDto>>> GetAll()
        {
            var authors = await _context.Authors
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                }).ToListAsync();

            return Ok(authors);
        }

        /// <summary>
        /// gets the author by ID
        /// </summary>
        /// <param name="id">the id of the author</param>
        /// <response code="200">the author was found</response>
        /// <response code="404">no author with the given id</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AuthorDto>> GetById(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            return Ok(ToDto(author));
        }

        /// <summary>
        /// creates author with new id and given data
        /// </summary>
        /// <param name="dto">the author to create</param>
        /// <response code="201">the author created</response>
        /// <response code="400">broken json</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuthorDto>> Create(CreateAuthorDto dto)
        {
            var author = new Author
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = author.Id }, ToDto(author));
        }

        /// <summary>
        /// updates author with new datas
        /// </summary>
        /// <param name="id">The id of the author to update</param>
        /// <param name="dto">the new author data</param>
        /// <response code="204">author updated</response>    
        /// <response code="400">broken json</response>
        /// <response code="404">no author with the given ID</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, UpdateAuthorDto dto)
        {
            var author = await _context.Authors.FindAsync(id);

            if(author == null)
            {
                return NotFound();
            }

            author.Name = dto.Name;
            author.BirthYear = dto.BirthYear;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// deletes author in the given id
        /// </summary>
        /// <param name="id">the id of the author to delete</param>
        /// <response code="204">the author deleted</response>
        /// <response code="404">no author with the given id</response>
        /// /// <response code="409">The author has books and cannot be deleted</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> Delete(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if(author == null)
            {
                return NotFound();
            }

            var hasBooks = await _context.Books.AnyAsync(b => b.AuthorId == id);

            if (hasBooks)
            {
                return Conflict("This author has books, delete or move the books first");
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static AuthorDto ToDto(Author author)
        {
            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                BirthYear = author.BirthYear
            };
        }
    }
}
