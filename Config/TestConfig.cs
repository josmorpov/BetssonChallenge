using System;
using System.IO;
using System.Reflection;

namespace BetssonChallenge.Config
{
    public static class TestConfig
    {
        public static class Appium
        {
            public static readonly string Host = 
                Environment.GetEnvironmentVariable("APPIUM_HOST") ?? "127.0.0.1";
            public static readonly string Port = 
                Environment.GetEnvironmentVariable("APPIUM_PORT") ?? "4723";
            public static readonly string Url = $"http://{Host}:{Port}";
        }

        public static class Android
        {
            public static readonly string AppPackage = "com.swaglabsmobileapp";
            public static readonly string AppWaitActivity = "com.swaglabsmobileapp.*";
            public static readonly string DeviceName = "Android Emulator";
            public static readonly string AutomationName = "UiAutomator2";
        }

        public static class App
        {
            private static readonly Lazy<string> ProjectRoot = new(() =>
            {
                var assemblyLocation = Assembly.GetExecutingAssembly().Location;
                var binDirectory = Path.GetDirectoryName(assemblyLocation);
                return Path.GetFullPath(Path.Combine(binDirectory!, "..", "..", ".."));
            });

            public static readonly string ApkPath = 
                Environment.GetEnvironmentVariable("APK_PATH") ?? 
                Path.Combine(ProjectRoot.Value, "app", "Android.SauceLabs.Mobile.Sample.app.2.7.1.apk");
        }

        public static class Timeouts
        {
            public static readonly TimeSpan DefaultWait = TimeSpan.FromSeconds(10);
            public static readonly TimeSpan ConnectionWait = TimeSpan.FromSeconds(60);
            public static readonly TimeSpan ShortDelay = TimeSpan.FromMilliseconds(500);
            public static readonly TimeSpan MediumDelay = TimeSpan.FromSeconds(1);
            public static readonly TimeSpan LongDelay = TimeSpan.FromSeconds(2);
        }

        public static class Retry
        {
            public static readonly int MaxAttempts = 3;
            public static readonly TimeSpan Delay = Timeouts.MediumDelay;
            public static readonly bool EnableRetry = true;
        }
    }
}
