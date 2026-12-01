namespace WebApplication1.Models;

public record MissionLocation(string Id, string City, string Country, double Lat, double Lng, string FilmNote = "")
{
    public string Label => City == Country ? Country : $"{City}, {Country}";
}

// Fixed list of deployable locations with map coordinates.
public static class MissionLocations
{
    // Where agents without an active or planned mission are shown.
    public static readonly MissionLocation Headquarters =
        new("london", "London (SIS HQ)", "United Kingdom", 51.4872, -0.1243);

    public static readonly IReadOnlyList<MissionLocation> All =
    [
        Headquarters,
        new("monaco", "Monte Carlo", "Monaco", 43.7396, 7.4276, "GoldenEye"),
        new("montenegro", "Casino Royale", "Montenegro", 42.4304, 19.2594, "Casino Royale"),
        new("madagascar", "Nambutu Embassy", "Madagascar", -18.8792, 47.5079, "Casino Royale"),
        new("nassau", "Nassau", "Bahamas", 25.0443, -77.3504, "Casino Royale"),
        new("miami", "Miami", "United States", 25.7617, -80.1918, "Casino Royale"),
        new("venice", "Venice", "Italy", 45.4408, 12.3155, "Casino Royale"),
        new("siena", "Siena", "Italy", 43.3188, 11.3308, "Quantum of Solace"),
        new("haiti", "Port-au-Prince", "Haiti", 18.5944, -72.3074, "Quantum of Solace"),
        new("bregenz", "Bregenz", "Austria", 47.5031, 9.7471, "Quantum of Solace"),
        new("bolivia", "La Paz", "Bolivia", -16.4897, -68.1193, "Quantum of Solace"),
        new("istanbul", "Istanbul", "Turkey", 41.0082, 28.9784, "Skyfall"),
        new("shanghai", "Shanghai", "China", 31.2304, 121.4737, "Skyfall"),
        new("macau", "Macau", "China", 22.1987, 113.5439, "Skyfall"),
        new("scotland", "Skyfall Lodge", "United Kingdom", 56.6500, -4.9000, "Skyfall"),
        new("mexico-city", "Mexico City", "Mexico", 19.4326, -99.1332, "Spectre"),
        new("rome", "Rome", "Italy", 41.9028, 12.4964, "Spectre"),
        new("altaussee", "Altaussee", "Austria", 47.6386, 13.7614, "Spectre"),
        new("tangier", "Tangier", "Morocco", 35.7595, -5.8340, "Spectre"),
        new("matera", "Matera", "Italy", 40.6664, 16.6043, "No Time to Die"),
        new("jamaica", "Port Antonio", "Jamaica", 18.1763, -76.4501, "No Time to Die"),
        new("santiago", "Santiago de Cuba", "Cuba", 20.0247, -75.8219, "No Time to Die"),
        new("norway", "Nittedal", "Norway", 60.0729, 10.8722, "No Time to Die"),
        new("faroe", "Safin's Island", "Faroe Islands", 62.0079, -6.7900, "No Time to Die"),
        new("moscow", "Moscow", "Russia", 55.7558, 37.6173),
        new("washington", "Washington, D.C.", "United States", 38.9072, -77.0369),
        new("tokyo", "Tokyo", "Japan", 35.6762, 139.6503),
        new("hong-kong", "Hong Kong", "China", 22.3193, 114.1694),
    ];

    public static MissionLocation? Find(string? id) =>
        All.FirstOrDefault(l => l.Id == id);
}
