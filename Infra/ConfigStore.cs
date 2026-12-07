using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TrayClockApp.Core;

namespace TrayClockApp.Infra;

public static class ConfigStore
{
    public static JsonObject? Load()
    {
        if (!File.Exists(Constants.ConfigFile)) return null;
        try
        {
            var json = File.ReadAllText(Constants.ConfigFile);
            return JsonNode.Parse(json) as JsonObject;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"加载配置失败: {ex.Message}");
            return null;
        }
    }

    public static void Save(JsonObject config)
    {
        try
        {
            Directory.CreateDirectory(Constants.ConfigDir);
            File.WriteAllText(Constants.ConfigFile, Serialize(config));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"保存配置失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 用 Utf8JsonWriter 直接输出节点树。
    /// 不能用 JsonNode.ToJsonString(JsonSerializerOptions)：net8 上遇到 JsonArray 元素会向未配置
    /// TypeInfoResolver 的 options 索取类型元数据，抛 InvalidOperationException 导致保存失败。
    /// </summary>
    private static string Serialize(JsonObject config)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            config.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
