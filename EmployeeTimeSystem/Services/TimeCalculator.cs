using System;

namespace EmployeeTimeSystem.Services
{
    public abstract class TimeCalculator
    {
        // Input: TimeIn and TimeOut DateTime(local)
        // Output: total hours as double
        public abstract double CalculateTotalHours(DateTime timeIn, DateTime timeOut);

        // Generate note based on rules
        public abstract string GenerateNote(double totalHours);
    }
}
