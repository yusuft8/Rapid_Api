using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AkademiQRapidApi.ViewComponents
{
    public class MotivasyonWidgetViewComponent(IConfiguration configuration) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://quotes-api12.p.rapidapi.com/quotes"),
                Headers =
    {
        { "x-rapidapi-key", configuration["RapidApi:Key"] },
        { "x-rapidapi-host", "quotes-api12.p.rapidapi.com" },
    },
            };

            var response = await client.SendAsync(request);


            var jsonBody = await response.Content.ReadAsStringAsync();


            var values = JsonSerializer.Deserialize<Models.MotivasyonViewModel.Rootobject>(jsonBody);


            return View(values);

        }
    }
}
