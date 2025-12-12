using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;

namespace McpAddServer.Tools;

[McpServerToolType]
public static class CustomTools
{
    [McpServerTool, Description("Gets monkey details by name from the public monkey dataset and returns the entry as JSON")]
    public static async Task<string> GetMonkeyDetails(HttpClient httpClient, [Description("The name of the monkey to retrieve")] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return JsonSerializer.Serialize(new { error = "name is required" });

        const string url = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/MonkeysApp/monkeydata.json";

        try
        {
            using var resp = await httpClient.GetAsync(url);
            resp.EnsureSuccessStatusCode();

            var content = await resp.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return JsonSerializer.Serialize(new { error = "unexpected data format" });
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.TryGetProperty("Name", out var nameEl))
                {
                    var itemName = nameEl.GetString();
                    if (!string.IsNullOrEmpty(itemName) && string.Equals(itemName, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return JsonSerializer.Serialize(el, new JsonSerializerOptions { WriteIndented = true });
                    }
                }
            }

            return JsonSerializer.Serialize(new { error = "monkey not found", name });
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { error = ex.Message });
        }
    }
}
