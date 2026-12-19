using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Models;
using AutomaticAds.Services;
using AutomaticAds.Utils;

namespace AutomaticAds.Managers;

public class PlayerInfoManager
{
    private const string LogCategory = "Players";

    private readonly BaseConfig _config;
    private readonly IPQueryService _geoIp;
    private readonly Dictionary<ulong, PlayerInfo> _cache = new();

    public PlayerInfoManager(BaseConfig config, IPQueryService geoIp)
    {
        _config = config;
        _geoIp = geoIp;
    }

    private bool ShouldQueryCountry => _config.EnableJoinLeaveMessages || _config.UseMultiLang;

    public PlayerInfo GetInfo(CCSPlayerController player)
    {
        if (_cache.TryGetValue(player.SteamID, out var cached) && !NeedsCountry(cached)) return cached;

        var info = CreateInfo(player);
        _cache[player.SteamID] = info;
        Logger.LogDebug(LogCategory, $"Created info for {player.SteamID}, country={info.CountryCode}");
        return info;
    }

    public MessageContext CreateContext(CCSPlayerController player)
    {
        var info = GetInfo(player);
        return new MessageContext(info, FindLanguage(info));
    }

    public string FindLanguage(CCSPlayerController player) => FindLanguage(GetInfo(player));

    public void Forget(CCSPlayerController player) => _cache.Remove(player.SteamID);

    public void ForgetAll() => _cache.Clear();

    private string FindLanguage(PlayerInfo info)
    {
        return _config.UseMultiLang ? LanguageResolver.Resolve(info.CountryCode, _config.DefaultLanguage) : _config.DefaultLanguage;
    }

    private bool NeedsCountry(PlayerInfo info)
    {
        return ShouldQueryCountry && (string.IsNullOrEmpty(info.CountryCode) || info.CountryCode == Utils.Constants.ErrorMessages.Unknown);
    }

    private PlayerInfo CreateInfo(CCSPlayerController player)
    {
        var info = new PlayerInfo
        {
            Name = player.PlayerName ?? string.Empty,
            SteamId = player.SteamID.ToString(),
            IpAddress = player.GetPlayerIpAddress(),
            CountryCode = _config.DefaultLanguage
        };

        if (ShouldQueryCountry && !string.IsNullOrEmpty(info.IpAddress)) FillCountry(info);
        return info;
    }

    private void FillCountry(PlayerInfo info)
    {
        string countryCode = _geoIp.GetCountryCode(info.IpAddress);
        bool isKnown = countryCode != Utils.Constants.ErrorMessages.CountryCodeError;
        info.CountryCode = isKnown ? countryCode : Utils.Constants.ErrorMessages.Unknown;
        info.CountryName = isKnown ? CountryMapping.GetCountryName(countryCode) : Utils.Constants.ErrorMessages.Unknown;
    }
}
