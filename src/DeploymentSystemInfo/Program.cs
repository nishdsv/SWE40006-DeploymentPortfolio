using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using CsvHelper;
using Humanizer;
using Newtonsoft.Json;

namespace DeploymentSystemInfo
{
    public class SystemReport
    {
        public string ComputerName { get; set; } = string.Empty;
        public string OperatingSystem { get; set; } = string.Empty;
        public string OSArchitecture { get; set; } = string.Empty;
        public string ProcessArchitecture { get; set; } = string.Empty;
        public bool Is64BitOperatingSystem { get; set; }
        public bool Is64BitProcess { get; set; }
        public int ProcessorCount { get; set; }
        public string DependencySummary { get; set; } = string.Empty;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Deployment System Information";

            var report = new SystemReport
            {
                ComputerName = Environment.MachineName,
                OperatingSystem = RuntimeInformation.OSDescription,
                OSArchitecture = RuntimeInformation.OSArchitecture.ToString(),
                ProcessArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
                Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
                Is64BitProcess = Environment.Is64BitProcess,
                ProcessorCount = Environment.ProcessorCount,

                // Humanizer is being used here to format the dependency information.
                DependencySummary =
    3.ToWords() + " external dependencies"
            };

            
            Console.WriteLine("       SWE40006 SOFTWARE DEPLOYMENT AND EVOLUTION");
            Console.WriteLine("          TASK 1.3 - DISTINCTION");
            
            Console.WriteLine();

            Console.WriteLine($"Computer Name        : {report.ComputerName}");
            Console.WriteLine($"Operating System     : {report.OperatingSystem}");
            Console.WriteLine($"OS Architecture      : {report.OSArchitecture}");
            Console.WriteLine($"Process Architecture : {report.ProcessArchitecture}");
            Console.WriteLine($"64-bit Operating Sys : {report.Is64BitOperatingSystem}");
            Console.WriteLine($"64-bit Process       : {report.Is64BitProcess}");
            Console.WriteLine($"Processor Count      : {report.ProcessorCount}");
            Console.WriteLine();

            // Humanizer
            Console.WriteLine($"Humanizer Result     : {report.DependencySummary}");
            Console.WriteLine();

            // Newtonsoft.Json
            string reportsDirectory = Path.Combine(
     Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
     "DeploymentSystemInfo",
     "Reports");

            Directory.CreateDirectory(reportsDirectory);

            string jsonReport = JsonConvert.SerializeObject(
                report,
                Formatting.Indented);

            string jsonFile = Path.Combine(
                reportsDirectory,
                "deployment-report.json");

            File.WriteAllText(jsonFile, jsonReport);

            Console.WriteLine($"JSON Report           : {jsonFile}");
            Console.WriteLine("JSON Library          : Newtonsoft.Json");
            Console.WriteLine();

            // CsvHelper
            string csvFile = Path.Combine(reportsDirectory, "deployment-report.csv");

            using (var writer = new StreamWriter(csvFile))
            using (var csv = new CsvWriter(writer, System.Globalization.CultureInfo.InvariantCulture))
            {
                csv.WriteHeader<SystemReport>();
                csv.NextRecord();
                csv.WriteRecord(report);
                csv.NextRecord();
            }

            Console.WriteLine($"CSV Report            : {csvFile}");
            Console.WriteLine("CSV Library           : CsvHelper");
            Console.WriteLine();

            Console.WriteLine("External Dependencies");
            Console.WriteLine("---------------------");
            Console.WriteLine("1. Humanizer");
            Console.WriteLine("2. Newtonsoft.Json");
            Console.WriteLine("3. CsvHelper");
            Console.WriteLine();

            Console.WriteLine("Application Status    : Running Successfully");
            Console.WriteLine("Deployment Level      : Task 1.3 - Distinction");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");

            Console.ReadKey();
        }
    }
}