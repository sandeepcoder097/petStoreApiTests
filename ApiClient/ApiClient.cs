using PetstoreApiTests.Models;
using System.Net.Http;
using System.Net.Http.Json; 
using System.Threading.Tasks;

namespace PetstoreApiTests.Clients
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new System.Uri("https://petstore.swagger.io/v2/")
            };
            _httpClient.DefaultRequestHeaders.Add("api_key", "special-key");
        }
        public async Task<HttpResponseMessage> PostAsync<T>(string endpoint, T payload)
        {
            return await _httpClient.PostAsJsonAsync(endpoint, payload);
        }

        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            return await _httpClient.GetAsync(endpoint);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string endpoint, T payload)
        {
            return await _httpClient.PutAsJsonAsync(endpoint, payload);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return await _httpClient.DeleteAsync(endpoint);
        }
    }
}