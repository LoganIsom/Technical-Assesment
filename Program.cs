using System;
using System.Net.Http;
using System.Text.Json;
using System.Linq;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async () =>
{
    try
    {
        var apiKey = "NIE57LGRDHWYTUD3";
        var apiUrl = $"https://www.alphavantage.co/query?function=TIME_SERIES_INTRADAY&symbol=NVDA&outputsize=full&interval=15min&apikey={apiKey}";

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("X-API_KEY", apiKey);

        var response = await httpClient.GetAsync(apiUrl);

        if (!response.IsSuccessStatusCode)
        {
            return Results.StatusCode((int)response.StatusCode);
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var data = JsonSerializer.Deserialize<AlphaVantageResponse>(jsonResponse, options);

        if (data == null || data.TimeSeriesIntraday == null)
        {
            return Results.NotFound();
        }

        var result = data.TimeSeriesIntraday.Select(ts => new
        {
            day = DateTime.Parse(ts.Key).Date,
            low = ts.Value.Low,
            high = ts.Value.High,
            volume = ts.Value.Volume
        })
        .GroupBy(x => x.day)
        .Select(g => new
        {
            day = g.Key.ToString("yyyy-MM-dd"),
            lowAverage = decimal.Round(g.Average(x => x.low ?? 0m), 4),
            highAverage = decimal.Round(g.Average(x => x.high ?? 0m), 4),
            volume = g.Sum(x => Convert.ToInt64(x.volume ?? 0L))
        })
        .OrderBy(entry => entry.day);

        return Results.Json(result, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
    catch (HttpRequestException)
    {
        return Results.StatusCode(502);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message);
    }
});
app.Run();