using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using ZabbixMonitor;
using Monitor = ZabbixMonitor.Program;

namespace ZabbixMonitor.Gui;

public class App : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MonitorWindow();
        base.OnFrameworkInitializationCompleted();
    }
}

public static class Entry
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
}

public class MonitorWindow : Window
{
    private readonly StackPanel rows = new() { Spacing = 8 };
    private readonly TextBlock status = new() { Text = "Starting monitor..." };
    private readonly CancellationTokenSource stop = new();
    private readonly Button refresh = new() { Content = "Refresh now" };
    private readonly SemaphoreSlim cycle = new(1, 1);
    private bool ready;
    private bool closed;
    private int interval = 15;

    public MonitorWindow()
    {
        Title = "Zabbix Monitor";
        Width = 1000;
        Height = 680;
        var panel = new DockPanel { Margin = new Thickness(18) };
        var header = new StackPanel { Spacing = 10, Margin = new Thickness(0,0,0,12) };
        header.Children.Add(new TextBlock { Text = "Zabbix Monitor", FontSize = 26 });
        header.Children.Add(status);
        header.Children.Add(refresh);
        var settings = new Button { Content = "Settings" };
        settings.Click += async (_, _) => await new SettingsWindow().ShowDialog(this);
        header.Children.Add(settings);
        DockPanel.SetDock(header, Dock.Top);
        panel.Children.Add(header);
        panel.Children.Add(new ScrollViewer { Content = rows });
        Content = panel;
        refresh.Click += async (_, _) => { if (ready) await RunCycle(); };
        Opened += async (_, _) => await Start();
        Closed += (_, _) => { closed = true; stop.Cancel(); Monitor.AlarmsUpdated -= OnAlarms; };
    }

    private async Task Start()
    {
        try
        {
            if (!File.Exists("appsettings.json"))
                throw new FileNotFoundException("Create appsettings.json using the console app or copy the example into the working directory.");
            Monitor.InitializeForGui();
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText("appsettings.json"));
            if (doc.RootElement.TryGetProperty("Monitoring", out var m) &&
                m.TryGetProperty("LoopIntervalMinutes", out var v)) interval = v.GetInt32();
            if (interval < 1) throw new InvalidDataException("Loop interval must be positive.");
            Monitor.AlarmsUpdated += OnAlarms;
            ready = true;
            while (!stop.IsCancellationRequested)
            {
                await RunCycle();
                await Task.Delay(TimeSpan.FromMinutes(interval), stop.Token);
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (Exception ex) { if (!closed) status.Text = "Startup error: " + ex.Message; }
    }

    private async Task RunCycle()
    {
        if (!await cycle.WaitAsync(0)) return;
        try
        {
            status.Text = "Updating...";
            await Task.Run(() => Monitor.RunMonitoringCycleAsync());
            if (!closed) status.Text = "Last update: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        catch (Exception ex) { if (!closed) status.Text = "Monitor error: " + ex.Message; }
        finally { cycle.Release(); }
    }

    private void OnAlarms(IReadOnlyList<Monitor.Alarm> alarms)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (closed) return;
            rows.Children.Clear();
            if (alarms.Count == 0) rows.Children.Add(new TextBlock { Text = "No active problems." });
            foreach (var a in alarms)
            {
                var item = new StackPanel { Spacing = 4, Margin = new Thickness(0,6) };
                var severityColor = a.Severity switch
                {
                    "WARNING" => "#D6A000",
                    "HIGH" => "#F07824",
                    "DISASTER" => "#D93636",
                    "Level 0" => "#82909E",
                    "Level 1" => "#5799D8",
                    "Level 3" => "#D6A000",
                    _ => "#82909E"
                };
                item.Children.Add(new TextBlock
                {
                    Text = $"{a.Severity} | {a.Host} | {a.Name}",
                    Foreground = Avalonia.Media.Brush.Parse(severityColor),
                    FontWeight = Avalonia.Media.FontWeight.SemiBold,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                });
                item.Children.Add(new TextBlock { Text = $"{a.Time}  •  Trigger {a.TriggerId}" });
                if (a.Severity == "HIGH" || a.Severity == "DISASTER")
                {
                    var toggle = new CheckBox { Content = "Enable SMS for this alarm", IsChecked = AlarmPreferences.IsEnabled(a.TriggerId) };
                    toggle.IsCheckedChanged += (_, _) =>
                    {
                        try { AlarmPreferences.SetEnabled(a.TriggerId, toggle.IsChecked == true); }
                        catch (Exception ex) { status.Text = "Could not save preference: " + ex.Message; }
                    };
                    item.Children.Add(toggle);
                }
                rows.Children.Add(item);
                rows.Children.Add(new Separator());
            }
        });
    }
}
