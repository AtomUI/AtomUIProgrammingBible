using System.Text.Json;
using System.Text.Json.Serialization;

namespace Workbench.Migration;

internal sealed record DraftV1(int SchemaVersion, string OrderNumber, string DraftName, string[] Algorithms);

internal sealed record ThemePreference(string Appearance, string Density);

internal sealed record DraftV2(int SchemaVersion, string OrderNumber, string DraftName, ThemePreference Theme);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(DraftV1))]
[JsonSerializable(typeof(DraftV2))]
internal sealed partial class DraftJsonContext : JsonSerializerContext;

internal static class DraftStore
{
    public static DraftV1 ReadLegacy(string path)
    {
        var draft = JsonSerializer.Deserialize(File.ReadAllText(path), DraftJsonContext.Default.DraftV1);
        if (draft is not { SchemaVersion: 1, Algorithms: { Length: > 0 } } ||
            string.IsNullOrWhiteSpace(draft.OrderNumber) || string.IsNullOrWhiteSpace(draft.DraftName) ||
            draft.Algorithms.Any(value => value is not ("Default" or "Dark" or "Compact")))
        {
            throw new InvalidDataException("需要版本 1 的订单草稿和已知的主题算法。");
        }
        return draft;
    }

    public static DraftV2 ReadCurrent(string path)
    {
        var draft = JsonSerializer.Deserialize(File.ReadAllText(path), DraftJsonContext.Default.DraftV2);
        if (draft is not { SchemaVersion: 2, Theme: { Appearance: "Light" or "Dark", Density: "Default" or "Compact" } } ||
            string.IsNullOrWhiteSpace(draft.OrderNumber) || string.IsNullOrWhiteSpace(draft.DraftName))
        {
            throw new InvalidDataException("需要版本 2 的订单草稿和明确的明暗、密度设置。");
        }
        return draft;
    }

    public static void SaveLegacy(string path, DraftV1 draft) =>
        Write(path, JsonSerializer.Serialize(draft, DraftJsonContext.Default.DraftV1), overwrite: true);

    public static void SaveCurrent(string path, DraftV2 draft) =>
        Write(path, JsonSerializer.Serialize(draft, DraftJsonContext.Default.DraftV2), overwrite: true);

    public static void Migrate(string oldFile, string newFile)
    {
        var original = ReadLegacy(oldFile);
        var theme = new ThemePreference(
            original.Algorithms.Contains("Dark") ? "Dark" : "Light",
            original.Algorithms.Contains("Compact") ? "Compact" : "Default");
        var converted = new DraftV2(2, original.OrderNumber, original.DraftName, theme);
        Write(newFile, JsonSerializer.Serialize(converted, DraftJsonContext.Default.DraftV2), overwrite: false);
    }

    private static void Write(string path, string json, bool overwrite)
    {
        var temporary = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporary, json);
            File.Move(temporary, path, overwrite);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
