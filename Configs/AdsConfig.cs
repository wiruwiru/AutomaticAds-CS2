using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class AdsConfig
{
    [JsonPropertyName("Interval")]
    public float Interval { get; set; } = 30.0f;

    [JsonPropertyName("SendInOrder")]
    public bool SendInOrder { get; set; } = true;

    [JsonPropertyName("Sound")]
    public string Sound { get; set; } = "ui/panorama/popup_reveal_01";

    [JsonPropertyName("List")]
    public List<AdConfig> List { get; set; } =
    [
        new AdConfig
        {
            Message = LocalizedText.FromText("{prefix} {Red}AutomaticAds is the best plugin!"),
            Interval = 600
        },
        new AdConfig
        {
            Message = LocalizedText.FromText("{prefix} {Blue}Welcome to {hostname}! {Red}The time is {time} of {date}, playing in {map} with {players}/{maxplayers}. Connect {ip}"),
            Interval = 800
        },
        new AdConfig
        {
            Message = LocalizedText.FromText("{prefix} {Blue}Thank you for supporting the server! {Gold}Your contribution is greatly appreciated."),
            Interval = 1000,
            PlaySound = false,
            IgnoreOrder = true,
            ViewFlag = "@css/vip"
        },
        new AdConfig
        {
            Message = LocalizedText.FromText("{prefix} {Gold}Congratulations {playername}, you are playing on Mirage."),
            ExcludeFlag = "@css/vip",
            Map = "de_mirage",
            Interval = 1400,
            Commands = ["map", "currentmap"],
            Sound = "sound/ui/beep22.wav"
        },
        new AdConfig
        {
            Message = LocalizedText.FromText("<font class='fontSize-m' color='orange'>This server uses</font><br><font class='fontSize-l' style='color:red;'>AutomaticAds</font></font>"),
            ViewFlag = "@css/generic",
            DisplayType = DisplayType.CenterHtml,
            OnDeath = true
        }
    ];
}
