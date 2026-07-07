using Newtonsoft.Json;

namespace QuotesStatistique;

public class QuoteInfo
{
    public static List<QuoteInfo> Quotes = [];

    public static bool ReadPotpulateQuotes(string Path)
    {
        if (!File.Exists("quotes.json"))
            return false;

        Quotes = [.. JsonConvert.DeserializeObject<List<QuoteInfo>>(File.OpenText("quotes.json").ReadToEnd())!];
        List<QuoteInfo> quotes = Quotes;
        return true;

    }

    public int id { get; set; } = -1;
    
    public long userId { get; set; } = -1;

    public string nick { get; set; } = "";

    public string text { get; set; } = "";

    [JsonConverter(typeof(DateTimeFromLongConverter))]
    public DateTime time { get; set; } = new(1, 1, 1);
}

public class DateTimeFromLongConverter : JsonConverter<DateTime>
{
    public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
    {
        writer.WriteValue(((DateTimeOffset)value).ToUnixTimeSeconds());
    }

    public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        return reader.TokenType switch {
            JsonToken.Integer => DateTimeOffset.FromUnixTimeSeconds((long)(reader.Value ?? 0)).DateTime,
            _ => new(0, 0, 0)
        };
    }
}