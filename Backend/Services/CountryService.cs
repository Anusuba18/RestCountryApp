using RestCountryAPIWeb.Models;
using System.Text.Json;

namespace RestCountryAPIWeb.Services
{
    public class CountryService
    {
        private readonly HttpClient _httpClient;
        private readonly string baseUrl = "https://restcountries.com/v3.1";

        public CountryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private async Task<List<Country>?> GetCountries(string url)
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<Country>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        public async Task<List<Country>?> GetAllCountries()
        {
            return await GetCountries($"{baseUrl}/all?fields=name,capital,region,languages,currencies,cca3,flags");
        }

        public async Task<List<Country>?> GetByName(string name)
        {
            return await GetCountries($"{baseUrl}/name/{name}");
        }

        public async Task<List<Country>?> GetByCapital(string capital)
        {
            return await GetCountries($"{baseUrl}/capital/{capital}");
        }

        public async Task<List<Country>?> GetByCurrency(string currency)
        {
            return await GetCountries($"{baseUrl}/currency/{currency}");
        }

        public async Task<List<Country>?> GetByLanguage(string language)
        {
            return await GetCountries($"{baseUrl}/lang/{language}");
        }

        public async Task<List<Country>?> GetByRegion(string region)
        {
            return await GetCountries($"{baseUrl}/region/{region}");
        }

        public async Task<Country?> GetByCode(string code)
        {
            var response = await _httpClient.GetAsync($"{baseUrl}/alpha/{code}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            var list = JsonSerializer.Deserialize<List<Country>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return list?.FirstOrDefault();
        }
    }
}

