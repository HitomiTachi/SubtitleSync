using System;
using System.Globalization;

namespace SubtitleSync
{
    public static class TimeDiffService
    {
        public static string ComputeDiff(string start, string end)
        {
            double startSeconds = TimeParseHelper.ToSeconds(start);
            double endSeconds = TimeParseHelper.ToSeconds(end);

            double diff = endSeconds - startSeconds;
            if (diff < 0)
                throw new InvalidOperationException("Th?i gian k?t thúc nh? h?n th?i gian b?t ??u");

            // Now format into hh:mm:ss.xxx
            int hours = (int)(diff / 3600);
            diff -= hours * 3600;
            int minutes = (int)(diff / 60);
            diff -= minutes * 60;
            // seconds with milliseconds
            double seconds = diff; // seconds can have fractional part

            // Ensure milliseconds 3 digits and seconds 2 digits
            // hours and minutes always two digits
            string result = string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1:D2}:{2:00.000}", hours, minutes, seconds);
            return result;
        }
    }
}
