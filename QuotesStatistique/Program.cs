using JetBrains.Annotations;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using QuotesStatistique.Statistics;
using System.ComponentModel.DataAnnotations;

namespace QuotesStatistique;

[UsedImplicitly]
internal class Program
{
    
    internal static void Main()
    {
        QuoteInfo.ReadPotpulateQuotes("quotes.json");

        Analysis.Analyse();
    }
}