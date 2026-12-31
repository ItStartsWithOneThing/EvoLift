namespace EvoLift.Application.Helpers;

internal static class MeasurementHelper
{
    internal const double ToleranceKg = 0.5;
    private const double MetersPerYard = 0.9144;
    private const double YardsPerMile = 1760.0;

    // Distances
    internal static double MetersToYards(double meters)
    {
        if (meters <= 0) 
        {
            return 0;
        }
        return meters / MetersPerYard;
    }

    internal static double YardsToMeters(double yards)
    {
        if (yards <= 0)
        {
            return 0;
        }
        return yards * MetersPerYard;
    }

    internal static double YardsToMiles(double yards)
    {
        if (yards <= 0)
        {
            return 0;
        }
        return yards / YardsPerMile;
    }

    internal static string YardsToMilesString(double yards)
    {
        if (yards <= 0)
        {
            return "0";
        }
        return (yards / YardsPerMile).ToString("0.##");
    }

    internal static double MilesToYards(double miles)
    {
        if (miles <= 0)
        {
            return 0;
        }
        return miles * YardsPerMile;
    }

    internal static double MetersToKilometersDouble(double meters)
    {
        if (meters <= 0)
        {
            return 0;
        }
        return Math.Round(meters / 1000, 2);
    }
    internal static string MetersToKilometersString(double meters)
    {
        if (meters <= 0)
        {
            return "0";
        }
        return (meters / 1000).ToString("0.##");
    }

    internal static double MetersToFootsDouble(double meters)
    {
        if (meters <= 0)
        {
            return 0;
        }
        return Math.Round(meters * 3.28084, 2);
    }
    internal static string MetersToFootsString(double meters)
    {
        if (meters <= 0)
        {
            return "0";
        }
        return (meters * 3.28084).ToString("0.##");
    }

    internal static double FootsToMetersDouble(double foots)
    {
        if (foots <= 0)
        {
            return 0;
        }
        return foots / 3.28084;
    }
    internal static string FootsToMetersString(double foots)
    {
        if (foots <= 0)
        {
            return "0";
        }
        return (foots / 3.28084).ToString("0.##");
    }

    internal static double FootsToMiles(double foots)
    {
        if (foots <= 0)
        {
            return 0;
        }
        return Math.Round(foots / 5280, 2);
    }
    internal static string FootsToMilesString(double foots)
    {
        if (foots <= 0)
        {
            return "0";
        }
        return (foots / 5280).ToString("0.##");
    }

    internal static double MetersToMiles(double meters)
    {
        if (meters <= 0)
        {
            return 0;
        }
        return Math.Round(meters / 1609.34, 2);
    }
    internal static string MetersToMilesString(double meters)
    {
        if (meters <= 0)
        {
            return "0";
        }
        return (meters / 1609.34).ToString("0.##");
    }

    // Weights
    internal static double KgToLbs(double kg)
    {
        if (kg <= 0)
        {
            return 0;
        }
        return Math.Round(kg * 2.20462, 2);
    }
    internal static string KgToLbsString(double kg)
    {
        if (kg <= 0)
        {
            return "0";
        }
        return (kg * 2.20462).ToString("0.##");
    }

    internal static double LbsToKg(double lbs)
    {
        if (lbs <= 0)
        {
            return 0;
        }
        return lbs / 2.20462;
    }
    internal static string LbsToKgString(double lbs)
    {
        if (lbs <= 0)
        {
            return "0";
        }
        return (lbs / 2.20462).ToString("0.##");
    }

    internal static double CalculateOneTimeMax(double weight, int repetitions)
    {
        if (repetitions <= 0)
        {
            return 0;
        }

        if (repetitions == 1)
        {
            return weight;
        }

        return weight * (1 + repetitions / 40.0);
    }

    // Pace
    public static TimeSpan CalculatePacePerKm(double meters, int seconds)
    {
        if (meters <= 0 || seconds <= 0)
        {
            return TimeSpan.Zero;
        }
        double paceInSecondsPerKm = (seconds / (meters / 1000));
        return TimeSpan.FromSeconds(paceInSecondsPerKm);
    }

    public static TimeSpan CalculatePacePerMile(double meters, int seconds)
    {
        if (meters <= 0 || seconds <= 0)
        {
            return TimeSpan.Zero;
        }
        double paceInSecondsPerMile = (seconds / (meters / 1609.34));
        return TimeSpan.FromSeconds(paceInSecondsPerMile);
    }
}
