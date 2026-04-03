using System.Collections.Generic;

namespace EmployeeTimeSystem.Services
{
    public static class OfficeTimeZone
    {
        public static readonly List<string> AllowedLocations = new List<string>
        {
            "Philippines",
            "United States (Eastern Time)",
            "India"
        };

        public static string GetTimeZoneId(string location)
        {
            // Windows time zone IDs
            return location switch
            {
                "Philippines" => "Singapore Standard Time", // covers Manila / Philippines
                "United States (Eastern Time)" => "Eastern Standard Time",
                "India" => "India Standard Time",
                _ => "UTC",
            };
        }
    }
}
