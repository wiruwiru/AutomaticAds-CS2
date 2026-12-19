using AutomaticAds.Models.Panorama;

namespace AutomaticAds.Services.Panorama;

public sealed record PanoramaStep(int Slot, PanoramaPosition Position, int Generation);
