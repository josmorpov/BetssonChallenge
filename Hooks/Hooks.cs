using BetssonChallenge.Drivers;
using System;
using TechTalk.SpecFlow;

namespace BetssonChallenge.Hooks
{
    [Binding]
    public class Hooks
    {
        private const int SEPARATOR_LENGTH = 60;
        private const string PLATFORM_INFO = "Platform: Android | Framework: Appium | Tool: SpecFlow";

        private static DateTime _scenarioStartTime;
        private static int _stepNumber;

        [BeforeScenario(Order = 1)]
        public void BeforeScenario(ScenarioContext scenarioContext)
        {
            _scenarioStartTime = DateTime.Now;
            _stepNumber = 0;
            PrintScenarioHeader(scenarioContext);
            AppiumDriverManager.Start();
        }

        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            _stepNumber++;
            
            if (scenarioContext.TestError != null)
            {
                PrintStepStatus($"Step {_stepNumber}", "FAIL");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"    Error: {scenarioContext.TestError.Message}");
                Console.ResetColor();
            }
            else
            {
                PrintStepStatus($"Step {_stepNumber}", "PASS");
            }
        }

        [AfterScenario(Order = 100)]
        public void AfterScenario(ScenarioContext scenarioContext)
        {
            var duration = DateTime.Now - _scenarioStartTime;

            if (scenarioContext.TestError != null)
            {
                HandleScenarioFailure(scenarioContext, duration);
            }
            else
            {
                HandleScenarioSuccess(scenarioContext, duration);
            }
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            PrintHeader("Test Run Completed");
            AppiumDriverManager.Stop();
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            PrintHeader("Test Run Started", PLATFORM_INFO);
        }

        private static void PrintHeader(string message, string? extraInfo = null)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{new string('=', SEPARATOR_LENGTH)}");
            Console.WriteLine(message);
            if (extraInfo != null)
            {
                Console.WriteLine(extraInfo);
            }
            Console.WriteLine($"{new string('=', SEPARATOR_LENGTH)}\n");
            Console.ResetColor();
        }

        private static void PrintScenarioHeader(ScenarioContext scenarioContext)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{new string('-', SEPARATOR_LENGTH)}");
            Console.WriteLine($"Scenario: {scenarioContext.ScenarioInfo.Title}");
            
            if (scenarioContext.ScenarioInfo.Tags.Length > 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"Tags: {string.Join(", ", scenarioContext.ScenarioInfo.Tags)}");
            }
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{new string('-', SEPARATOR_LENGTH)}");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void PrintStepStatus(string stepLabel, string status)
        {
            var color = status == "PASS" ? ConsoleColor.Green : ConsoleColor.Red;
            Console.ForegroundColor = color;
            Console.WriteLine($"    [{status}] {stepLabel}");
            Console.ResetColor();
        }

        private void HandleScenarioFailure(ScenarioContext scenarioContext, TimeSpan duration)
        {
            var title = scenarioContext.ScenarioInfo.Title;
            var error = scenarioContext.TestError;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[X] FAILED: {title}");
            Console.WriteLine($"Duration: {duration.TotalSeconds:F2}s");
            Console.WriteLine();
            Console.WriteLine("Stack Trace:");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(error?.StackTrace);
            Console.ResetColor();
            Console.WriteLine();

            TakeScreenshotOnFailure(scenarioContext);
        }

        private static void HandleScenarioSuccess(ScenarioContext scenarioContext, TimeSpan duration)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] PASSED: {scenarioContext.ScenarioInfo.Title}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"Duration: {duration.TotalSeconds:F2}s");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void TakeScreenshotOnFailure(ScenarioContext scenarioContext)
        {
            try
            {
                if (AppiumDriverManager.Driver != null)
                {
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    var scenarioName = scenarioContext.ScenarioInfo.Title.Replace(" ", "_");
                    var screenshotName = $"FAILED_{scenarioName}_{timestamp}.png";
                    
                    var screenshot = AppiumDriverManager.Driver.GetScreenshot();
                    var screenshotPath = System.IO.Path.Combine("TestResults", screenshotName);
                    System.IO.Directory.CreateDirectory("TestResults");
                    screenshot.SaveAsFile(screenshotPath);
                    
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[SCREENSHOT] Screenshot saved: {screenshotPath}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"[WARNING] Failed to capture screenshot: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
