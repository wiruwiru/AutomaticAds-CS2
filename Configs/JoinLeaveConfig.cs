using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class JoinLeaveConfig
{
    [JsonPropertyName("JoinMessage")]
    public LocalizedText JoinMessage { get; set; } = LocalizedText.FromText(string.Empty);

    [JsonPropertyName("LeaveMessage")]
    public LocalizedText LeaveMessage { get; set; } = LocalizedText.FromText(string.Empty);
}
