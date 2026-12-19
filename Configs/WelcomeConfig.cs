using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class WelcomeConfig
{
    [JsonPropertyName("Enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("Delay")]
    public float Delay { get; set; } = 3.0f;

    [JsonPropertyName("Messages")]
    public List<WelcomeMessageConfig> Messages { get; set; } =
    [
        new WelcomeMessageConfig
        {
            Message = LocalizedText.FromText("{prefix} {Blue}Welcome to the server {playername}! {Red}Playing on {map} with {players}/{maxplayers} players.")
        }
    ];
}
