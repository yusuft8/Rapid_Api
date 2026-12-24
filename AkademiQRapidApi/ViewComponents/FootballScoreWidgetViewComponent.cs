using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.ViewComponents
{
    public class FootballScoreWidgetViewComponent(IConfiguration configuration) : ViewComponent
    {

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://free-api-live-football-data.p.rapidapi.com/football-current-live"),
                Headers =
    {
        { "x-rapidapi-key", configuration["RapidApi:Key"] },
        { "x-rapidapi-host", "free-api-live-football-data.p.rapidapi.com" },
    },
            };

            var response = await client.SendAsync(request);


            var jsonBody = await response.Content.ReadAsStringAsync();


            var values = JsonSerializer.Deserialize<Models.FootballscoreViewModel.Rootobject>(jsonBody);


            return View(values);
        }
      }
}
