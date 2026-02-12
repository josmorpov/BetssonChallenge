using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;
using System.IO;
using System.Threading;
using BetssonChallenge.Config;

namespace BetssonChallenge.Drivers
{
    public class AppiumDriverManager
    {
        public static AndroidDriver? Driver { get; private set; }
        
        public static bool IsRunning => Driver != null;

        public static void Start()
        {
            if (IsRunning)
            {
                ResetApp();
                return;
            }

            ValidateApkExists();
            Driver = CreateDriver();
            ConfigureDriver();
        }

        public static void Stop()
        {
            if (!IsRunning) return;
            
            try
            {
                Driver?.Quit();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Failed to quit driver: {ex.Message}");
            }
            finally
            {
                Driver = null;
            }
        }

        public static void ResetApp()
        {
            if (!IsRunning) return;
            
            try
            {
                Console.WriteLine("[INFO] Resetting app to clean state...");
                Driver!.TerminateApp(TestConfig.Android.AppPackage);
                Thread.Sleep(TestConfig.Timeouts.MediumDelay);
                Driver.ActivateApp(TestConfig.Android.AppPackage);
                Thread.Sleep(TestConfig.Timeouts.LongDelay);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Failed to reset app: {ex.Message}");
            }
        }

        private static void ValidateApkExists()
        {
            if (!File.Exists(TestConfig.App.ApkPath))
            {
                throw new FileNotFoundException(
                    $"APK not found: {TestConfig.App.ApkPath}",
                    TestConfig.App.ApkPath);
            }
        }

        private static AndroidDriver CreateDriver()
        {
            var options = BuildAppiumOptions();
            
            return new AndroidDriver(
                new Uri(TestConfig.Appium.Url),
                options,
                TestConfig.Timeouts.ConnectionWait);
        }

        private static AppiumOptions BuildAppiumOptions()
        {
            var options = new AppiumOptions
            {
                PlatformName = "Android",
                AutomationName = TestConfig.Android.AutomationName,
                DeviceName = TestConfig.Android.DeviceName,
                App = TestConfig.App.ApkPath
            };

            options.AddAdditionalAppiumOption("autoGrantPermissions", true);
            options.AddAdditionalAppiumOption("noReset", false);
            options.AddAdditionalAppiumOption("fullReset", false);
            options.AddAdditionalAppiumOption("appPackage", TestConfig.Android.AppPackage);
            options.AddAdditionalAppiumOption("appWaitActivity", TestConfig.Android.AppWaitActivity);

            return options;
        }

        private static void ConfigureDriver()
        {
            Driver!.Manage().Timeouts().ImplicitWait = TestConfig.Timeouts.DefaultWait;
        }
    }
}
