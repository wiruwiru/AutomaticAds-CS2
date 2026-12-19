using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core;

namespace AutomaticAds.Configs;

public class BaseConfig : BasePluginConfig
{
    [JsonPropertyName("Language")]
    public LanguageConfig Language { get; set; } = new();

    [JsonPropertyName("Ads")]
    public AdsConfig Ads { get; set; } = new();

    [JsonPropertyName("Welcome")]
    public WelcomeConfig Welcome { get; set; } = new();

    [JsonPropertyName("JoinLeave")]
    public JoinLeaveConfig JoinLeave { get; set; } = new();

    [JsonPropertyName("CenterHtml")]
    public CenterHtmlConfig CenterHtml { get; set; } = new();

    [JsonPropertyName("Panorama")]
    public PanoramaConfig Panorama { get; set; } = new();

    [JsonPropertyName("Prefix")]
    public string Prefix { get; set; } = "[{Green}AutomaticAds{White}]{White}";

    [JsonPropertyName("AdminFlag")]
    public string AdminFlag { get; set; } = "@css/generic";

    [JsonPropertyName("EnableDebug")]
    public bool EnableDebug { get; set; } = false;

    [JsonPropertyName("ConfigVersion")]
    public override int Version { get; set; } = 2;
}
