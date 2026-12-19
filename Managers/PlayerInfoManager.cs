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

    private bool ShouldQueryCountry => _config.JoinLeave.Enabled || _config.Language.Enabled;

    public PlayerInfo GetInfo(CCSPlayerController player)
    {
        if (_cache.TryGetValue(player.SteamID, out var cached)) return cached;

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
        return _config.Language.Enabled ? LanguageResolver.Resolve(info.CountryCode, _config.Language.Default) : _config.Language.Default;
    }

    private PlayerInfo CreateInfo(CCSPlayerController player)
    {
        var info = new PlayerInfo
        {
            Name = player.PlayerName ?? string.Empty,
            SteamId = player.SteamID.ToString(),
            IpAddress = player.GetPlayerIpAddress(),
            CountryCode = _config.Language.Default
        };

        if (ShouldQueryCountry && !string.IsNullOrEmpty(info.IpAddress)) FillCountry(info);
        return info;
    }

    private void FillCountry(PlayerInfo info)
    {
        var country = _geoIp.FindCountry(info.IpAddress);
        info.CountryCode = country?.Code ?? Utils.Constants.ErrorMessages.Unknown;
        info.CountryName = country?.Name ?? Utils.Constants.ErrorMessages.Unknown;
    }
}
