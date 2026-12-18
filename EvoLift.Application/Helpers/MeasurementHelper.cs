namespace EvoLift.Application.Helpers;

internal static class MeasurementHelper
{
    // Distances
    internal static double MetersToKilometersDouble(double distanceInMeters)
    {
        return Math.Round(distanceInMeters / 1000, 2);
    }
    internal static string MetersToKilometersString(double distanceInMeters)
    {
        return (distanceInMeters / 1000).ToString("0.##");
    }

    internal static double MetersToFootsDouble(double distanceInMeters)
    {
        return Math.Round(distanceInMeters * 3.28084, 2);
    }
    internal static string MetersToFootsString(double distanceInMeters)
    {
        return (distanceInMeters * 3.28084).ToString("0.##");
    }


    internal static double FootsToMetersDouble(double distanceInFoots)
    {
        return distanceInFoots / 3.28084;
    }

    internal static string FootsToMetersString(double distanceInFoots)
    {
        return (distanceInFoots / 3.28084).ToString("0.##");
    }

    internal static double FootsToMiles(double distanceInFoots)
    {
        return Math.Round(distanceInFoots / 5280, 2);
    }
    internal static string FootsToMilesString(double distanceInFoots)
    {
        return (distanceInFoots / 5280).ToString("0.##");
    }

    internal static double MetersToMiles(double distanceInMeters)
    {
        return Math.Round(distanceInMeters / 1609.34, 2);
    }
    internal static string MetersToMilesString(double distanceInMeters)
    {
        return (distanceInMeters / 1609.34).ToString("0.##");
    }

    // Weights
    internal static double KgToLbs(double weightInKg)
    {
        return Math.Round(weightInKg * 2.20462, 2);
    }
    internal static string KgToLbsString(double weightInKg)
    {
        return (weightInKg * 2.20462).ToString("0.##");
    }

    internal static double LbsToKg(double weightInLbs)
    {
        return weightInLbs / 2.20462;
    }
    internal static string LbsToKgString(double weightInLbs)
    {
        return (weightInLbs / 2.20462).ToString("0.##");
    }
}
