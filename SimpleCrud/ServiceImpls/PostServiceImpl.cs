using SimpleCrud.Models.Requests;
using SimpleCrud.Models.Responses;
using SimpleCrud.Services;
using System.Text.Json;

namespace SimpleCrud.ServiceImpls
{
    public class PostServiceImpl : IPostService
    {
        private HttpClient _httpClient;

        public PostServiceImpl(HttpClient http)
        {
            _httpClient = http;
        }
        public async Task<IEnumerable<PostObjectResponse>> Get()
        {
            var result = await _httpClient.GetAsync(_httpClient.BaseAddress);
            var body = await result.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var postRequest = JsonSerializer.Deserialize<IEnumerable<PostObjectRequest>>(body, options);

            var responses = postRequest?
                .Select(req => new PostObjectResponse
                {
                    Title = req.Title,
                    Body = req.Body,
                });

            return responses ?? Enumerable.Empty<PostObjectResponse>();
        }
    }
}
