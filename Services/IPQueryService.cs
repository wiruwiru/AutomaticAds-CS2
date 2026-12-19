using System.Net;
using MaxMind.Db;
using MaxMind.GeoIP2;

using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public class IPQueryService
{
    private const string LogCategory = "GeoIp";

    private readonly DatabaseReader? _reader;

    public IPQueryService(string moduleDirectory)
    {
        string dbPath = Path.Combine(moduleDirectory, "GeoLite2-Country.mmdb");

        if (!File.Exists(dbPath))
        {
            Logger.LogError(LogCategory, $"GeoLite2-Country.mmdb not found at: {dbPath}");
            return;
        }

        try
        {
            _reader = new DatabaseReader(dbPath, FileAccessMode.Memory);
            Logger.LogDebug(LogCategory, "GeoLite2 database loaded");
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"Failed to load GeoLite2 database: {ex.Message}");
        }
    }

    public Country? FindCountry(string ipAddress)
    {
        if (_reader == null || !IPAddress.TryParse(ipAddress, out var ip)) return null;

        try
        {
            if (!_reader.TryCountry(ip, out var response) || response?.Country.IsoCode == null) return null;

            return new Country(response.Country.IsoCode, response.Country.Name ?? response.Country.IsoCode);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Country lookup failed for {ipAddress}: {exception.Message}");
            return null;
        }
    }
}
