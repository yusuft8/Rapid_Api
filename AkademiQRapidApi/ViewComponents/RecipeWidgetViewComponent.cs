using Microsoft.AspNetCore.Mvc;
using System.Text.Json;


namespace AkademiQRapidApi.ViewComponents
{
    public class RecipeWidgetViewComponent(IConfiguration configuration) : ViewComponent
    {

        public async Task<IViewComponentResult> InvokeAsync()
        {

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://spoonacular-recipe-food-nutrition-v1.p.rapidapi.com/recipes/random?tags=vegetarian%2Cdessert&number=1"),
                Headers =
    {
        { "x-rapidapi-key", configuration["RapidApi:Key"] },
        { "x-rapidapi-host", "spoonacular-recipe-food-nutrition-v1.p.rapidapi.com" },
    },
            };


            var response = await client.SendAsync(request);


            var jsonBody = await response.Content.ReadAsStringAsync();


            var values = JsonSerializer.Deserialize<Models.RecipeViewModel.Rootobject>(jsonBody);


            return View(values);
        }
    }
}
