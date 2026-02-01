using System.Net.Http.Json;

namespace MathMicroservice.Client
{
    public class MathClient : IMathClient
    {
        private readonly HttpClient _httpClient;

        public MathClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> AddAsync(int a, int b)
        {
            return await _httpClient.GetFromJsonAsync<int>($"/Math/Add?a={a}&b={b}");
        }

        public async Task<int> SubtractAsync(int a, int b)
        {
            return await _httpClient.GetFromJsonAsync<int>($"/Math/Subtract?a={a}&b={b}");
        }

        public async Task<int> MultiplyAsync(int a, int b)
        {
            return await _httpClient.GetFromJsonAsync<int>($"/Math/Multiply?a={a}&b={b}");
        }
    }
}
