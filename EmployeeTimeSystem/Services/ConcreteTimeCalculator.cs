using System;

namespace EmployeeTimeSystem.Services
{
    public class ConcreteTimeCalculator : TimeCalculator
    {
        public override double CalculateTotalHours(DateTime timeIn, DateTime timeOut)
        {
            if (timeOut < timeIn)
            {
                // If time out is earlier than time in, assume next day
                timeOut = timeOut.AddDays(1);
            }

            var span = timeOut - timeIn;
            return span.TotalHours;
        }

        public override string GenerateNote(double totalHours)
        {
            var rounded = Math.Round(totalHours, 2);
            if (Math.Abs(rounded - 9.0) < 0.0001)
                return string.Empty;
            if (rounded < 9.0)
            {
                var left = Math.Round(9.0 - rounded, 2);
                return $"Early Out. Hours left: {left} hours";
            }

            var extra = Math.Round(rounded - 9.0, 2);
            return $"Overtime. Hours extended: {extra} hours";
        }
    }
}
