using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace Model;

public class ReportEntry
{
    public string Name { get; set; } = string.Empty;
    public double Quality { get; set; }
}

public class ReportService
{
    private readonly QualityAnalysisService _analysisService = new();
    private readonly string _reportsDirectory;

    public ReportService(string reportsDirectory)
    {
        Directory.CreateDirectory(reportsDirectory);
        _reportsDirectory = reportsDirectory;
    }

    public string SaveReport(IEnumerable<FoodProduct> products)
    {
        try
        {
            var entries = _analysisService.BuildReportEntries(products);
            var number = GetNextReportNumber();
            var date = DateTime.Now.ToString("yyyy-MM-dd");
            var fileName = $"Отчет_№{number}_от_{date}.json";
            var path = Path.Combine(_reportsDirectory, fileName);

            var json = JsonConvert.SerializeObject(entries, Formatting.Indented);
            File.WriteAllText(path, json);
            return path;
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Не удалось сохранить отчёт.", ex);
        }
    }

    private int GetNextReportNumber()
    {
        var files = Directory.GetFiles(_reportsDirectory, "Отчет_№*_от_*.json");
        if (files.Length == 0)
            return 1;

        var maxNumber = 0;
        foreach (var file in files)
        {
            var name = Path.GetFileNameWithoutExtension(file);
            var match = Regex.Match(name, @"Отчет_№(\d+)_от_");
            if (match.Success && int.TryParse(match.Groups[1].Value, out var number))
                maxNumber = Math.Max(maxNumber, number);
        }

        return maxNumber + 1;
    }
}
