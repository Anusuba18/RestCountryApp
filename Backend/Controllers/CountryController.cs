using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestCountryAPIWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string baseUrl = "https://restcountries.com/v3.1";

        public CountryController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/all?fields=name,capital,region,languages,currencies,cca3,flags");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/name/{name}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("alpha/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/alpha/{code}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("capital/{capital}")]
        public async Task<IActionResult> GetByCapital(string capital)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/capital/{capital}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("currency/{currency}")]
        public async Task<IActionResult> GetByCurrency(string currency)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/currency/{currency}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("lang/{lang}")]
        public async Task<IActionResult> GetByLanguage(string lang)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/lang/{lang}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }

        [HttpGet("region/{region}")]
        public async Task<IActionResult> GetByRegion(string region)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/region/{region}");
            var data = await response.Content.ReadAsStringAsync();
            return Content(data, "application/json");
        }
    }
}

