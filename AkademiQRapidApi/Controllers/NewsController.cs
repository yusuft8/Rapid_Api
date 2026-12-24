using AkademiQRapidApi.Models;
using Microsoft.AspNetCore.Mvc;
 using System.Text.Json;

 namespace AkademiQRapidApi.Controllers
{
    public class NewsController(IConfiguration configuration) : Controller
    {
        public async Task<IActionResult> Index()
        {
        
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://google-news13.p.rapidapi.com/latest?lr=tr-TR"),
                Headers =
    {
        { "x-rapidapi-key", configuration["RapidApi:Key"] },
        { "x-rapidapi-host", "google-news13.p.rapidapi.com" },
    },
            };
            

            var response = await client.SendAsync(request);


            var jsonBody = await response.Content.ReadAsStringAsync();


            var values = JsonSerializer.Deserialize<Models.NewsViewModel.Rootobject>(jsonBody);


            return View(values);

        }
    }
}
