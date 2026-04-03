using System;

namespace EmployeeTimeSystem.Models
{
    public class EmployeeRecord
    {
        public string EmployeeNumber { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string OfficeLocation { get; set; } = string.Empty;
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double TotalHours { get; set; }
        public string Note { get; set; } = string.Empty;

        public string FormatLog()
        {
            string timeInDate = TimeIn.ToString("dddd, MMM dd yyyy");
            string timeInTime = TimeIn.ToString("hh:mm tt");
            string timeOutDate = TimeOut.ToString("dddd, MMM dd yyyy");
            string timeOutTime = TimeOut.ToString("hh:mm tt");

            return $"Employee Number: {EmployeeNumber}\n" +
                   $"Employee Name: {EmployeeName}\n" +
                   $"Office Location: {OfficeLocation}\n" +
                   $"Time In: {timeInDate}, {timeInTime}\n" +
                   $"Time Out: {timeOutDate}, {timeOutTime}\n" +
                   $"Total Hours: {Math.Round(TotalHours,2)}\n" +
                   $"Note: {Note}";
        }
    }
}
