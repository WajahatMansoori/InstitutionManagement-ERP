using IMERP.Application.DTOs.LookUp.ResponseDTO;
using IMERP.Application.Interfaces.LookUp;
using Shared.Data;
using Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IMERP.Application.Services.LookUp
{
    public class LookUpService : ILookUpService
    {
        private readonly HttpClient _http;
        private readonly AppDbContext _context;

        public LookUpService(HttpClient http, AppDbContext context)
        {
            _http = http;
            _context = context;
        }

        public async Task SeedCountriesAsync()
        {
            // ✅ FIXED API (fields added to avoid 400 error)
            var url = "https://restcountries.com/v3.1/all?fields=name,cca2";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0");

            var response = await _http.SendAsync(request);

            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API Error: {response.StatusCode} - {content}");
            }

            var countries = JsonSerializer.Deserialize<List<CountryResponseDTO>>(
                content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (countries == null || !countries.Any())
                return;

            // ✅ Load existing once (performance optimization)
            var existingCountries = _context.Countries
                .Select(x => x.CountryName)
                .ToHashSet();

            foreach (var country in countries)
            {
                var name = country?.name?.common;

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                if (!existingCountries.Contains(name))
                {
                    _context.Countries.Add(new Country
                    {
                        CountryName = name
                    });

                    existingCountries.Add(name);
                }
            }

            await _context.SaveChangesAsync();
        }

    public async Task SeedCitiesAsync()
        {
            var countries = _context.Countries.ToList();

            if (countries == null || !countries.Any())
                return;

            // ✅ Load existing cities once (performance)
            var existingCities = _context.Cities
                .Select(x => x.CityName)
                .ToHashSet();

            foreach (var country in countries)
            {
                var requestBody = new
                {
                    country = country.CountryName
                };

                var json = JsonSerializer.Serialize(requestBody);

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://countriesnow.space/api/v0.1/countries/cities"
                );

                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                request.Headers.Add("User-Agent", "Mozilla/5.0");

                var response = await _http.SendAsync(request);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    continue; // skip failed country instead of breaking entire process
                }

                var result = JsonSerializer.Deserialize<CityApiResponseDTO>(
                    content,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result?.data == null || !result.data.Any())
                    continue;

                foreach (var cityName in result.data)
                {
                    if (string.IsNullOrWhiteSpace(cityName))
                        continue;

                    if (!existingCities.Contains(cityName))
                    {
                        _context.Cities.Add(new City
                        {
                            CityName = cityName
                        });

                        existingCities.Add(cityName);
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    } 
}

