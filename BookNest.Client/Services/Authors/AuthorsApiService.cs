using BookNest.Client.Models.Authors;

namespace BookNest.Client.Services.Authors
{
    /// <summary>
    /// Provides methods for communicating with the Authors API.
    /// </summary>
    public class AuthorsApiService
    {
        private readonly HttpClient _httpClient;

        public AuthorsApiService(IHttpClientFactory httpClientFactory)
        {
            // Creates an HTTP client using the named client configuration.
            _httpClient = httpClientFactory.CreateClient("BookNestApi");    
        }






        // Retrieves all authors from the API.
        public async Task<List<AuthorResponse>> GetAllAsync()
        {
            // Sends a GET request to the Authors endpoint
            // and deserializes the JSON response into a list of AuthorResponse objects.
            var authors = await _httpClient.GetFromJsonAsync<List<AuthorResponse>>("api/Authors");


            // Returns the retrieved authors, or an empty list if the response is null.
            return authors ?? new List<AuthorResponse>();
        }






        // Creates a new author by sending a POST request to the Authors API.
        public async Task<AuthorResponse> CreateAsync(CreateAuthorRequest request)
        {
            // Sends the author data to the API.
            var response = await _httpClient.PostAsJsonAsync("api/Authors", request);

            // Throws an exception if the API returns an unsuccessful status code.
            response.EnsureSuccessStatusCode();

            // Deserializes the response body into an AuthorResponse object.
            var createdAuthor = await response.Content
                .ReadFromJsonAsync<AuthorResponse>();

            // Returns the created author or throws an exception if the response body is empty.
            return createdAuthor
                ?? throw new InvalidOperationException(
                    "The API returned an empty response.");
        }






        // Updates an existing author through the Authors API.
        public async Task UpdateAsync(int authorId, UpdateAuthorRequest request)
        {
            // Sends a PUT request to the API
            var response = await _httpClient.PutAsJsonAsync($"api/Authors/{authorId}", request);


            // Throws an exception if the API returns an unsuccessful status code.
            response.EnsureSuccessStatusCode();
        }






        // Deletes an existing author through the Authors API.
        public async Task DeleteAsync(int authorId)
        {
            // Sends a DELETE request to the API.
            var response = await _httpClient.DeleteAsync(
                $"api/Authors/{authorId}");

            // Throws an exception if the API returns an unsuccessful status code.
            response.EnsureSuccessStatusCode();
        }







    }
}
