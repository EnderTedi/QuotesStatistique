using Newtonsoft.Json;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.TickGenerators;
using System.Globalization;

namespace QuotesStatistique.Statistics;

public static class Analysis
{
    public static void Analyse()
    {
        InternalAnalysisInfo info = new() {
            QuoteCount = QuoteInfo.Quotes.Count
        };

        foreach (QuoteInfo quote in QuoteInfo.Quotes)
        {
            info.IdToLatestNick[quote.userId] = quote.nick;

            if (!info.IdQuoteCount.TryAdd(quote.userId, 1))
                info.IdQuoteCount[quote.userId] += 1;

            info.HourPopularity[quote.time.Hour] += 1;
        }

        ExternalAnalysisInfo extInfo = new() {
            TotalQuoteCount = info.QuoteCount
        };

        extInfo.QuoteCountPerUser = (from entry in info.IdQuoteCount.Select(kvp => new KeyValuePair<string, int>(info.IdToLatestNick[kvp.Key], kvp.Value)) orderby entry.Value descending select entry).ToDictionary();

        extInfo.TopHours = (from entry in info.HourPopularity.Select(kvp => new KeyValuePair<string, int>(kvp.Key == 0 ? "12AM" : kvp.Key == 12 ? "12PM" : kvp.Key < 12 ? $"{kvp.Key}AM" : $"{kvp.Key - 12}PM", kvp.Value)) orderby entry.Value descending select entry).ToDictionary();

        File.WriteAllText("stats.json", JsonConvert.SerializeObject(extInfo, Formatting.Indented));

        if (!Directory.Exists("Charts"))
            Directory.CreateDirectory("Charts");
        
        
        Plot hourChart = new();

        Tick[] ticks = [
            new(0, "1AM"),
            new(1, "2AM"),
            new(2, "3AM"),
            new(3, "4AM"),
            new(4, "5AM"),
            new(5, "6AM"),
            new(6, "7AM"),
            new(7, "8AM"),
            new(8, "9AM"),
            new(9, "10AM"),
            new(10, "11AM"),
            new(11, "12PM"),
            new(12, "1PM"),
            new(13, "2PM"),
            new(14, "3PM"),
            new(15, "4PM"),
            new(16, "5PM"),
            new(17, "6PM"),
            new(18, "7PM"),
            new(19, "8PM"),
            new(20, "9PM"),
            new(21, "10PM"),
            new(22, "11PM"),
            new(23, "12AM")
        ];
        
        hourChart.Axes.Bottom.TickGenerator = new NumericManual(ticks);
        BarPlot bars = hourChart.Add.Bars([.. info.HourPopularity.Values]);
        foreach (Bar bar in bars.Bars)
        {
            bar.Label = bar.Value.ToString(CultureInfo.InvariantCulture);
            bar.FillColor = Colors.DarkViolet;
        }
        hourChart.Axes.Margins(bottom: 0);
        hourChart.YLabel("Number Of Quotes");
        hourChart.XLabel("Time Of Day (UTC)");
        hourChart.SavePng("Charts/hourChart.png",  1000, 500);
        
        Plot quoteNumberChart = new();

        List<string> names = [.. extInfo.QuoteCountPerUser.Where(kvp => kvp.Value >= 10).ToDictionary().Keys.Reverse()];
        Tick[] quotes = [.. names.Select(user => new Tick(names.IndexOf(user), user))];

        quoteNumberChart.Axes.Left.TickGenerator = new NumericManual(quotes);
        bars = quoteNumberChart.Add.Bars([..extInfo.QuoteCountPerUser.Where(kvp => kvp.Value >= 10).ToDictionary().Values.Reverse()]);
        bars.Horizontal = true;
        foreach (Bar bar in bars.Bars)
        {
            bar.Label = bar.Value.ToString(CultureInfo.InvariantCulture);
            bar.FillColor = Colors.DarkViolet;
        }
        bars.ValueLabelStyle.Bold = true;
        quoteNumberChart.Axes.Margins(left: 0, bottom: 0, top: 0);
        
        quoteNumberChart.YLabel("User");
        quoteNumberChart.XLabel("Number Of Quptes");
        quoteNumberChart.SavePng("Charts/userChat.png", 1000, 500);

    }
}