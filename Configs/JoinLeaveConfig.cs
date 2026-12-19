using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class JoinLeaveConfig
{
    [JsonPropertyName("Enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("JoinMessage")]
    public LocalizedText JoinMessage { get; set; } = LocalizedText.FromText("{Blue}{playername} ({id64}) joined the server from {country} ({country_code})! {Red}Online: {players}/{maxplayers}.");

    [JsonPropertyName("LeaveMessage")]
    public LocalizedText LeaveMessage { get; set; } = LocalizedText.FromText("{Blue}{playername} ({id64}) left the server!");
}
