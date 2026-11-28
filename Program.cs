namespace YMH219.KeyEventLogger;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--capture-readme")
        {
            string directory = Path.GetFullPath(args[1]);
            Directory.CreateDirectory(directory);
            using var ready = new MainForm();
            ScreenshotSupport.Save(ready, Path.Combine(directory, "01-hazir.png"));
            using var active = new MainForm();
            active.PrepareDemoScreenshot();
            ScreenshotSupport.Save(active, Path.Combine(directory, "02-olaylar.png"));
            return;
        }
        Application.Run(new MainForm());
    }
}
