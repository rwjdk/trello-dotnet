using System;
using System.Globalization;

namespace TrelloDotNet.Control
{
    internal static class IdToCreatedHelper
    {
        internal static DateTimeOffset? GetCreatedFromId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

#if NET8_0_OR_GREATER
            int decimalVersionInEpoch = int.Parse(id.AsSpan(0, 8), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
#else
            string hexDecimalTimestampThatIsPartOfId = id.Substring(0, 8);
            int decimalVersionInEpoch = int.Parse(hexDecimalTimestampThatIsPartOfId, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
#endif
            return DateTimeOffset.FromUnixTimeSeconds(decimalVersionInEpoch);
        }
    }
}