using System;
using System.Collections.Generic;
// using TimeZoneConverter; // removed to use built-in TimeZoneInfo on Windows
using EmployeeTimeSystem.Models;
using EmployeeTimeSystem.Services;

namespace EmployeeTimeSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Employee Time In - Time Out System\n");

            var EmployeeTimeinTimeOutRecord = new Dictionary<string, List<EmployeeRecord>>(StringComparer.OrdinalIgnoreCase);

            while (true)
            {
                Console.WriteLine("Enter Employee Number (or press Enter to exit): ");
                var empNo = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(empNo)) break;

                Console.WriteLine("Enter Employee Name: ");
                var name = Console.ReadLine() ?? string.Empty;

                string location = PromptOfficeLocation();

                var tz = OfficeTimeZone.GetTimeZoneId(location);
                TimeZoneInfo tzInfo;
                try
                {
                    tzInfo = TimeZoneInfo.FindSystemTimeZoneById(tz);
                }
                catch (TimeZoneNotFoundException)
                {
                    Console.WriteLine($"Warning: time zone '{tz}' not found on this machine. Falling back to UTC.");
                    tzInfo = TimeZoneInfo.Utc;
                }
                catch (InvalidTimeZoneException)
                {
                    Console.WriteLine($"Warning: time zone '{tz}' is invalid on this machine. Falling back to UTC.");
                    tzInfo = TimeZoneInfo.Utc;
                }

                var timeIn = TimeZoneInfo.ConvertTime(DateTime.UtcNow, tzInfo);

                Console.WriteLine($"Time In recorded: {timeIn.ToString("dddd, MMM dd yyyy, hh:mm tt")} ({location})");

                Console.WriteLine("Press any key to Time Out...");
                Console.ReadKey(true);

                var timeOut = TimeZoneInfo.ConvertTime(DateTime.UtcNow, tzInfo);
                Console.WriteLine($"Time Out recorded: {timeOut.ToString("dddd, MMM dd yyyy, hh:mm tt")} ({location})");

                var calculator = new ConcreteTimeCalculator();
                var totalHours = calculator.CalculateTotalHours(timeIn, timeOut);
                var note = calculator.GenerateNote(totalHours);

                var record = new EmployeeRecord
                {
                    EmployeeNumber = empNo,
                    EmployeeName = name,
                    OfficeLocation = location,
                    TimeIn = timeIn,
                    TimeOut = timeOut,
                    TotalHours = totalHours,
                    Note = note
                };

                if (!EmployeeTimeinTimeOutRecord.ContainsKey(empNo))
                    EmployeeTimeinTimeOutRecord[empNo] = new List<EmployeeRecord>();
                EmployeeTimeinTimeOutRecord[empNo].Add(record);

                Console.WriteLine("\n--- Time Log ---");
                Console.WriteLine(record.FormatLog());
                Console.WriteLine("----------------\n");
            }

            Console.WriteLine("Exiting. Final Records:\n");
            foreach (var kv in EmployeeTimeinTimeOutRecord)
            {
                foreach (var rec in kv.Value)
                {
                    Console.WriteLine(rec.FormatLog());
                    Console.WriteLine();
                }
            }

            // Persist logs to JSON
            try
            {
                var outPath = System.IO.Path.Combine(Environment.CurrentDirectory, "timelogs.json");
                var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                var json = System.Text.Json.JsonSerializer.Serialize(EmployeeTimeinTimeOutRecord, options);
                System.IO.File.WriteAllText(outPath, json);
                Console.WriteLine($"Logs saved to {outPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save logs: {ex.Message}");
            }
        }

        static string PromptOfficeLocation()
        {
            var allowed = OfficeTimeZone.AllowedLocations;
            while (true)
            {
                Console.WriteLine("Enter Office Location (Philippines, United States (Eastern Time), India): ");
                var input = Console.ReadLine() ?? string.Empty;
                foreach (var loc in allowed)
                {
                    if (string.Equals(input.Trim(), loc, StringComparison.OrdinalIgnoreCase))
                        return loc;
                }

                Console.WriteLine("Invalid office location. Please enter one of the allowed locations.");
            }
        }
    }
}
