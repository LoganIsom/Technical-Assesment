using System.Text.Json.Serialization;
using System.Collections.Generic;

public class AlphaVantageResponse
{
    [JsonPropertyName("Meta Data")]
    public MetaData MetaData { get; set; }

    [JsonPropertyName("Time Series (15min)")]
    public Dictionary<string, TimeSeries> TimeSeriesIntraday { get; set; }
}

public class MetaData
{
    [JsonPropertyName("1. Information")]
    public string Information { get; set; }

    [JsonPropertyName("2. Symbol")]
    public string Symbol { get; set; }

    [JsonPropertyName("3. Last Refreshed")]
    public string LastRefreshed { get; set; }

    [JsonPropertyName("4. Interval")]
    public string Interval { get; set; }

    [JsonPropertyName("5. Output Size")]
    public string OutputSize { get; set; }

    [JsonPropertyName("6. Time Zone")]
    public string TimeZone { get; set; }
}

[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
public class TimeSeries
{
    [JsonPropertyName("1. open")]
    public decimal? Open { get; set; }

    [JsonPropertyName("2. high")]
    public decimal? High { get; set; }

    [JsonPropertyName("3. low")]
    public decimal? Low { get; set; }

    [JsonPropertyName("4. close")]
    public decimal? Close { get; set; }

    [JsonPropertyName("5. volume")]
    public long? Volume { get; set; }
}
