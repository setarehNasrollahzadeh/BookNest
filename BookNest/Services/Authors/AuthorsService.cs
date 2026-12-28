using BookNest.Data;
using BookNest.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services.Authors
{
    public class AuthorsService : IAuthorsService
    {

        private readonly BookNestDbContext _context;

        public AuthorsService(BookNestDbContext context)
        {
            _context = context;
        }





        //Returns all authors in the database
        public async Task<IReadOnlyList<Author>> GetAllAuthors()
        {
            return await _context.Authors
                .AsNoTracking()
                .ToListAsync();
        }






        //Returns an author by ID in the database
        public async Task<Author?> GetAuthor(int id)
        {
            return await _context.Authors
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AuthorId == id);
        }






        // Creates a new author and returns the created entity
        // Returns null if an author with the same firstname and lastname already exists.
        public async Task<Author?> CreateAuthorAsync(Author author)
        {
            // Remove leading and trailing spaces.
            author.FirstName = author.FirstName.Trim();
            author.LastName = author.LastName.Trim();


            // Check whether an author with the same first and last name already exists.
            var authorExists = await _context.Authors
                .AnyAsync(a =>
                    a.FirstName == author.FirstName &&
                    a.LastName == author.LastName);

            if (authorExists)
            {
                return null;
            }



            // Mark the author as added in the DbContext
            _context.Authors.Add(author);


            try
            {
                // Save the changes to the database.
                await _context.SaveChangesAsync();


                // Return the created author, including its generated ID.
                return author;
            }
            catch (DbUpdateException ex)
            when (ex.GetBaseException() is SqlException sqlEx
            && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                // Handle duplicate author caused by concurrent requests.
                return null;
            }


        }






        // Updates an existing author and returns the updated entity
        public async Task<Author?> UpdateAuthorAsync(int id, Author author)
        {
            // Find the existing author in the database.
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);


            // Returns null if the author does not exist.
            if (existingAuthor == null)
            {
                return null;
            }


            // Remove leading and trailing spaces.
            author.FirstName = author.FirstName.Trim();
            author.LastName = author.LastName.Trim();


            // Check whether another author has the same first and last name.
            var authorExists = await _context.Authors
                .AnyAsync(a =>
                    a.AuthorId != id &&
                    a.FirstName == author.FirstName &&
                    a.LastName == author.LastName);



            if (authorExists)
            {
                throw new InvalidOperationException(
                    "An author with this information already exists.");
            }




            // Updates author properties
            existingAuthor.FirstName = author.FirstName;
            existingAuthor.LastName = author.LastName;


            // Save the changes to the database.
            await _context.SaveChangesAsync();


            // Return the updated category.
            return existingAuthor;
        }






        // Deletes an existing author, returns true if author was deleted or false if it was not found
        public async Task<bool> DeleteAuthorAsync(int id)
        {
            // Finds the existing author in the database.
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);


            // Returns false if the author does not exist
            if (existingAuthor == null)
            {
                return false;
            }


            // Marks the author for deletion
            _context.Authors.Remove(existingAuthor);


            // Saves the changes to the database
            await _context.SaveChangesAsync();


            // Returns true to show that the author was deleted.
            return true;

        }


    }
}
