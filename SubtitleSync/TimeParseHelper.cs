using System;
using System.Globalization;

namespace SubtitleSync
{
    public static class TimeParseHelper
    {
        public static double ToSeconds(string time)
        {
            if (string.IsNullOrWhiteSpace(time))
                throw new FormatException("Time string is null or empty.");

            // Replace comma with dot for decimal separator
            var t = time.Trim().Replace(',', '.');

            var parts = t.Split(':');
            if (parts.Length != 3)
                throw new FormatException("Invalid time format.");

            // hours
            if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int hours))
                throw new FormatException("Invalid hours.");

            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minutes))
                throw new FormatException("Invalid minutes.");

            // seconds.milliseconds
            double seconds;
            if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds))
                throw new FormatException("Invalid seconds.");

            if (hours < 0 || minutes < 0 || minutes >= 60 || seconds < 0)
                throw new FormatException("Invalid time values.");

            var total = hours * 3600 + minutes * 60 + seconds;
            return total;
        }
    }
}
