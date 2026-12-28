using BookNest.DTOs.Authors;
using BookNest.Models;
using BookNest.Services.Authors;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorsService _service;
        public AuthorsController(IAuthorsService service)
        {
            _service = service;
        }





        // GET: api/Authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorResponse>>> GetAuthors()
        {
            // Retrieve all authors from the service.
            var authors = await _service.GetAllAuthors();

            var response = authors.Select(a => new AuthorResponse
            {
                AuthorId = a.AuthorId,
                FirstName = a.FirstName,
                LastName = a.LastName
            });

            //Returns a 200 OK response with author or authors data
            return Ok(response);
        }






        // GET: api/Authors/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AuthorResponse>> GetAuthor(int id)
        {
            if (id <= 0)
            {
                // Returns a 400 Bad Request response if the author ID is less than or equal to zero.
                return BadRequest(new { Message = "Author ID must be greater than zero" });
            }

            // Retrieve the author from the service.
            var author = await _service.GetAuthor(id);

            if (author == null)
            {
                // Returns a 404 Not Found response if the item doesn't exist
                return NotFound(new { Message = $"Author with ID {id} not found." });
            }


            // Maps the author entity to response DTO.
            var response = new AuthorResponse
            {
                AuthorId = author.AuthorId,
                FirstName = author.FirstName,
                LastName= author.LastName
            };

            //Returns a 200 OK response with the author data
            return Ok(response);
        }






        // POST api/Authors
        [HttpPost]
        public async Task<ActionResult<AuthorResponse>> CreateAuthor([FromBody] CreateAuthorRequest request)
        {
            //Maps request data from user to database Author entity
            var author= new Author
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
            };


            // Calls the service to create a new author in the database
            var createdAuthor = await _service.CreateAuthorAsync(author);


            // Return 409 Conflict if the information already exists.
            if (createdAuthor == null)
            {
                return Conflict(new
                {
                    Message = "An author with this information already exists."
                });
            }


            // Maps createdAuthor entity to response DTO.
            var response = new AuthorResponse
            {
                AuthorId = createdAuthor.AuthorId,
                FirstName = createdAuthor.FirstName,
                LastName= createdAuthor.LastName

            };


            // Returns a 201 Created response and provides information about the created resource
            return CreatedAtAction(
                nameof(GetAuthor),
                new { id = response.AuthorId },
                response);
        }






        // PUT api/Authors/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorRequest request)
        {
            if (id <= 0)
            {
                // Returns a 400 Bad Request response if the author ID is less than or equal to zero.
                return BadRequest(new { Message = "Author ID must be greater than zero" });
            }


            // Maps the update request data to an Author entity.
            var author = new Author
            {
                FirstName = request.FirstName,
                LastName = request.LastName
            };


            // Calls the service to update the author.
            var updatedAuthor = await _service.UpdateAuthorAsync(id, author);


            // Returns a 404 Not Found response if no author with the specified ID exists.
            if (updatedAuthor == null)
            {
                return NotFound(new
                {
                    Message = $"Author with ID {id} not found."
                });
            }


            // Returns a 204 No Content response after a successful update
            return NoContent();
        }






        // DELETE api/Authors/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAuthor(int id)
        {
            if (id <= 0)
            {
                // Returns a 400 Bad Request response if the author ID is less than or equal to zero
                return BadRequest(new { Message = "Author ID must be greater than zero" });
            }


            // Deletes the category through the service
            var isDeleted = await _service.DeleteAuthorAsync(id);


            if (!isDeleted)
            {
                // Returns a 404 Not Found if the author does not exist
                return NotFound(new { Message = $"Author with ID {id} not found." });
            }


            // Return a 204 No Content after a successful deletion
            return NoContent();

        }





    }
}
