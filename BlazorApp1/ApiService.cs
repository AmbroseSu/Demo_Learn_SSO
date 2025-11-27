using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace BlazorApp1
{
    public class ApiService(IHttpContextAccessor ascessor, IHttpClientFactory factory)
    {
        public async Task<string> GetSecureDataAsync()
        {
            var accessToken = await ascessor.HttpContext.GetTokenAsync("access_token");
            var client = factory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:6003/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync("demo/secure");
            var text = await response.Content.ReadAsStringAsync();
            return response.StatusCode.ToString() + " " + text;
        }
    }
}
