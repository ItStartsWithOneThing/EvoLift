namespace EvoLift.Application.Helpers;

internal static class FormatHelper
{
    internal static string FormatDuration(int durationInSeconds)
    {
        var hours = durationInSeconds / 3600;
        var minutes = (durationInSeconds % 3600) / 60;
        var seconds = durationInSeconds % 60;
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}
