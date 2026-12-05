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

            int decimalVersionInEpoch = int.Parse(id.AsSpan(0, 8), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return DateTimeOffset.FromUnixTimeSeconds(decimalVersionInEpoch);
        }
    }
}