namespace LoanApi.Tests.Integration;

using System.Text.Json;

internal static class JsonDefaults
{
    /// <summary>camelCase + case-insensitive, matching ASP.NET Core's default JSON output.</summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
