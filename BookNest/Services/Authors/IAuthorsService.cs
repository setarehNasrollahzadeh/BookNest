using BookNest.Models;

namespace BookNest.Services.Authors
{
    public interface IAuthorsService
    {

        //Returns all authors in the database
        Task<IReadOnlyList<Author>> GetAllAuthors();


        //Returns an author by ID in the database
        Task<Author?> GetAuthor(int id);


        // Creates a new author and returns the created entity
        Task<Author?> CreateAuthorAsync(Author author);


        // Updates an existing author and returns the updated entity
        Task<Author?> UpdateAuthorAsync(int id, Author author);


        // Deletes an existing author, returns true if author was deleted or false if it was not found
        Task<bool> DeleteAuthorAsync(int id);


    }
}
