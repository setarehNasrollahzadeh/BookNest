using BookNest.Client.Models.Categories;

namespace BookNest.Client.Services.Categories
{

    /// <summary>
        /// Provides methods for communicating with the Categories API.
    /// </summary>
    public class CategoriesApiService
    {
        private readonly HttpClient _httpClient;

        public CategoriesApiService(IHttpClientFactory httpClientFactory)
        {
            // Creates an HTTP client using the named client configuration.
            _httpClient = httpClientFactory.CreateClient("BookNestApi");
        }





        // Retrieves all categories from the API.
        public async Task<List<CategoryResponse>> GetAllAsync()
        {
            // Sends a GET request to the Categories endpoint
            // and deserializes the JSON response into a list of CategoryResponse objects.
            var categories = await _httpClient
            .GetFromJsonAsync<List<CategoryResponse>>(
                "api/Categories");

            // Returns the retrieved categories, or an empty list if the response is null.
            return categories ?? new List<CategoryResponse>();
        }





        // Creates a new category by sending a POST request to the Categories API
        public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request)
        {
            // Sends the category data to the API and retrieves the created category
            var response = await _httpClient.PostAsJsonAsync("api/Categories", request);

            // Throws an exception if the API returns an unsuccessful status code.
            response.EnsureSuccessStatusCode();

            // Deserializes the response body into a CategoryResponse object
            var createdCategory = await response.Content.ReadFromJsonAsync<CategoryResponse>();

            // Returns the created category or throws an exception if the response body is empty.
            return createdCategory
                ?? throw new InvalidOperationException("The API returned an empty response.");
        }




        // Updates an existing category through the Categories API
        public async Task UpdateAsync(int categoryId, UpdateCategoryRequest request)
        {
            // Sends a PUT request to the API
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Categories/{categoryId}",
                request);

            // Throws an exception if the API returns an unsuccessful status code
            response.EnsureSuccessStatusCode();
        }




        // // Deletes an existing category through the Categories API
        public async Task DeleteAsync(int categoryId)
        {
            // Sends a DELETE request to the API
            var response = await _httpClient.DeleteAsync(
                $"api/Categories/{categoryId}");

            // Throws an exception if the API returns an unsuccessful status code
            response.EnsureSuccessStatusCode();
        }
    }
}
