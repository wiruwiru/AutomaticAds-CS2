using System.Net;
using MaxMind.Db;
using MaxMind.GeoIP2;

using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public interface IIPQueryService
{
    string GetCountryCode(string ipAddress);
    string GetCountryName(string ipAddress);
}

public class IPQueryService : IIPQueryService
{
    private const string LogCategory = "GeoIp";

    private readonly DatabaseReader? _reader;

    public IPQueryService(string moduleDirectory)
    {
        string dbPath = Path.Combine(moduleDirectory, "GeoLite2-Country.mmdb");
        Logger.LogInfo(LogCategory, $"Looking for GeoLite2-Country.mmdb at: {dbPath}");

        if (!File.Exists(dbPath))
        {
            Logger.LogError(LogCategory, $"GeoLite2-Country.mmdb not found at: {dbPath}");
            return;
        }

        Logger.LogInfo(LogCategory, $"Found mmdb file, size: {new FileInfo(dbPath).Length} bytes");

        try
        {
            _reader = new DatabaseReader(dbPath, FileAccessMode.Memory);
            Logger.LogInfo(LogCategory, $"GeoLite2 database loaded successfully");
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"Failed to load GeoLite2 database: {ex.Message}");
        }
    }

    public string GetCountryCode(string ipAddress)
    {
        if (_reader == null || string.IsNullOrWhiteSpace(ipAddress))
        {
            Logger.LogInfo(LogCategory, $"GetCountryCode: reader={_reader != null}, ip='{ipAddress}'");
            return Constants.ErrorMessages.CountryCodeError;
        }

        try
        {
            if (!IPAddress.TryParse(ipAddress, out var ip))
            {
                Logger.LogInfo(LogCategory, $"GetCountryCode: Invalid IP format '{ipAddress}'");
                return Constants.ErrorMessages.CountryCodeError;
            }

            if (_reader.TryCountry(ip, out var response) && response != null)
            {
                var isoCode = response.Country.IsoCode;
                Logger.LogInfo(LogCategory, $"GetCountryCode: IP={ipAddress}, IsoCode={isoCode}");
                return isoCode ?? Constants.ErrorMessages.CountryCodeError;
            }

            Logger.LogInfo(LogCategory, $"GetCountryCode: TryCountry returned false for IP={ipAddress}");
            return Constants.ErrorMessages.CountryCodeError;
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"GetCountryCode exception for IP={ipAddress}: {ex.Message}");
            return Constants.ErrorMessages.CountryCodeError;
        }
    }

    public string GetCountryName(string ipAddress)
    {
        string countryCode = GetCountryCode(ipAddress);

        if (countryCode == Constants.ErrorMessages.CountryCodeError)
            return Constants.ErrorMessages.Unknown;

        return CountryMapping.GetCountryName(countryCode);
    }
}