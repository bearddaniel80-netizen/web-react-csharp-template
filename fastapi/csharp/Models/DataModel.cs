using System.Text.Json.Serialization;

namespace WebApp.Models;

public record FileList(string Name)
{
    public Dictionary<string, string> ToDict() => new() { ["name"] = Name };
}

public record UploadUrlRequest(
    [property: JsonPropertyName("content_type")] string ContentType,
    [property: JsonPropertyName("filename")] string Filename);

public record UploadUrlResponse(
    [property: JsonPropertyName("object_name")] string ObjectName,
    string Url);