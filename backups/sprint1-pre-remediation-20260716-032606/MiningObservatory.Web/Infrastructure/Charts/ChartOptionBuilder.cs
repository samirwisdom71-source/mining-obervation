using System.Text.Json;

namespace MiningObservatory.Web.Infrastructure.Charts;

public static class ChartOptionBuilder
{
    public static object BuildBarLine(string chartType, string rawJson, IReadOnlyList<string> labels, IReadOnlyList<double> values)
    {
        if (TryParseRawSeries(rawJson, out var parsedLabels, out var parsedValues))
        {
            labels = parsedLabels;
            values = parsedValues;
        }

        var seriesType = chartType.Equals("line", StringComparison.OrdinalIgnoreCase) ? "line" : "bar";
        return new
        {
            tooltip = new { trigger = "axis" },
            xAxis = new { type = "category", data = labels },
            yAxis = new { type = "value" },
            series = new[] { new { type = seriesType, data = values } }
        };
    }

    public static object BuildPie(string rawJson, IReadOnlyList<string> labels, IReadOnlyList<double> values)
    {
        if (TryParseRawSeries(rawJson, out var parsedLabels, out var parsedValues))
        {
            labels = parsedLabels;
            values = parsedValues;
        }

        var data = labels.Select((l, i) => new { name = l, value = values.ElementAtOrDefault(i) }).ToArray();
        return new
        {
            tooltip = new { trigger = "item" },
            series = new[] { new { type = "pie", radius = "60%", data } }
        };
    }

    private static bool TryParseRawSeries(string rawJson, out List<string> labels, out List<double> values)
    {
        labels = [];
        values = [];
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(rawJson) ? "[]" : rawJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                return false;

            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("label", out var l))
                    labels.Add(l.GetString() ?? "");
                else if (item.TryGetProperty("name", out var n))
                    labels.Add(n.GetString() ?? "");

                if (item.TryGetProperty("value", out var v))
                    values.Add(v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0);
            }

            return labels.Count > 0;
        }
        catch
        {
            return false;
        }
    }
}
