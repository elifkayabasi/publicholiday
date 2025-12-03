using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class HolidayService
{
    private readonly HttpClient _client = new HttpClient();
    private readonly Dictionary<int, List<Holiday>> _cache = new Dictionary<int, List<Holiday>>();

    public async Task LoadAllAsync()
    {
        int[] years = { 2023, 2024, 2025 };

        foreach (int year in years)
        {
            string url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/TR";

            string json = await _client.GetStringAsync(url);

            var holidays = JsonSerializer.Deserialize<List<Holiday>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            _cache[year] = holidays;
        }
    }

    public List<Holiday> GetHolidaysByYear(int year)
    {
        return _cache.ContainsKey(year) ? _cache[year] : new List<Holiday>();
    }

    public Holiday SearchByDate(string dayMonth)
    {
        foreach (var year in _cache.Keys)
        {
            foreach (var h in _cache[year])
            {
                string dm = h.date.Substring(5, 5); // yyyy-mm-dd -> mm-dd

                if (dm == dayMonth)
                    return h;
            }
        }

        return null;
    }

    public List<Holiday> SearchByName(string name)
    {
        List<Holiday> results = new List<Holiday>();

        foreach (var year in _cache.Keys)
        {
            foreach (var h in _cache[year])
            {
                if (h.localName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                    h.name.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(h);
                }
            }
        }

        return results;
    }

    public List<Holiday> GetAll()
    {
        List<Holiday> all = new List<Holiday>();

        foreach (var list in _cache.Values)
            all.AddRange(list);

        return all;
    }
}
