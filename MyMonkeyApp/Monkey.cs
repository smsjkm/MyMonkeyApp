namespace MonkeyApp;

/// <summary>
/// Represents a monkey species with relevant data fields.
/// </summary>
public class Monkey
{
    /// <summary>
    /// The monkey species name (e.g., "Proboscis Monkey").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Geographic habitat (e.g., "Borneo").
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Descriptive information about the species.
    /// </summary>
    public string Details { get; set; } = string.Empty;

    /// <summary>
    /// URL or path to monkey image.
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Estimated population count.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// Geographic latitude coordinate for mapping.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Geographic longitude coordinate for mapping.
    /// </summary>
    public double Longitude { get; set; }
}
