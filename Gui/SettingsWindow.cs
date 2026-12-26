using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace ZabbixMonitor.Gui;

public sealed class SettingsWindow : Window
{
    private readonly string path = Path.GetFullPath("appsettings.json");
    private readonly Dictionary<string, TextBox> fields = new();
    private readonly TextBlock status = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private JsonObject? original;
    private readonly Button save = new() { Content = "Save settings" };

    public SettingsWindow()
    {
        Title = "Settings — appsettings.json";
        Width = 620;
        Height = 720;
        var panel = new StackPanel { Spacing = 8, Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock { Text = path, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
        try
        {
            original = File.Exists(path)
                ? JsonNode.Parse(File.ReadAllText(path)) as JsonObject
                    ?? throw new InvalidDataException("Settings must be a JSON object.")
                : new JsonObject();
            AddSection(panel, "Zabbix");
            AddField(panel, "Zabbix", "Url", "https://zabbix.local/api_jsonrpc.php");
            AddField(panel, "Zabbix", "Username", "Admin");
            AddField(panel, "Zabbix", "Password", "", secret: true);
            AddSection(panel, "SMS");
            AddField(panel, "SMS", "ApiKey", "", secret: true);
            AddField(panel, "SMS", "ApiUrl", "https://api.sms.ir/v1/send/verify");
            AddField(panel, "SMS", "HighSeverityTemplateId", "");
            AddField(panel, "SMS", "AdminMobiles", "", multiline: true);
            AddField(panel, "SMS", "RepeatCount", "1");
            AddField(panel, "SMS", "ReminderIntervalMinutes", "60");
            AddSection(panel, "Monitoring");
            AddField(panel, "Monitoring", "LoopIntervalMinutes", "15");
            AddField(panel, "Monitoring", "ProblemHistoryDays", "3");
            AddField(panel, "Monitoring", "MaxProblemsToFetch", "100");
        }
        catch (Exception ex)
        {
            status.Text = "Cannot read settings: " + ex.Message;
            save.IsEnabled = false;
        }
        panel.Children.Add(status);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        var close = new Button { Content = "Close" };
        close.Click += (_, _) => Close();
        save.Click += (_, _) => Save();
        buttons.Children.Add(save);
        buttons.Children.Add(close);
        panel.Children.Add(buttons);
        Content = new ScrollViewer { Content = panel };
    }

    private static void AddSection(StackPanel panel, string title) =>
        panel.Children.Add(new TextBlock { Text = title, FontSize = 20, Margin = new Thickness(0, 12, 0, 2) });

    private void AddField(StackPanel panel, string section, string key, string fallback, bool secret = false, bool multiline = false)
    {
        var sectionNode = original?[section];
        if (sectionNode != null && sectionNode is not JsonObject)
            throw new InvalidDataException(section + " must be an object.");
        var node = (sectionNode as JsonObject)?[key];
        string value = node?.ToString() ?? fallback;
        if (multiline && node is JsonArray array)
            value = string.Join(Environment.NewLine, array.Select(n => n?.ToString() ?? ""));
        panel.Children.Add(new TextBlock { Text = key + (multiline ? " (one number per line)" : "") });
        var field = new TextBox { Text = value, PasswordChar = secret ? '*' : '\0', AcceptsReturn = multiline };
        if (multiline) field.MinHeight = 75;
        fields[section + ":" + key] = field;
        panel.Children.Add(field);
    }

    private void Save()
    {
        if (original == null) return;
        try
        {
            // Keep unknown settings and do not overwrite a file changed by another process.
            var current = File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path)) as JsonObject : new JsonObject();
            if (current == null || !JsonNode.DeepEquals(current, original))
                throw new IOException("Settings changed on disk. Close and reopen this window before saving.");
            var updated = (JsonObject)original.DeepClone();
            foreach (var pair in fields)
            {
                var parts = pair.Key.Split(':');
                string section = parts[0], key = parts[1];
                string value = pair.Value.Text ?? "";
                if (updated[section] == null) updated[section] = new JsonObject();
                var obj = updated[section] as JsonObject ?? throw new InvalidDataException(section + " must be an object.");
                if (key == "AdminMobiles")
                {
                    var numbers = value.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(n => n.Trim()).Where(n => n.Length > 0).ToArray();
                    var arr = new JsonArray();
                    foreach (var number in numbers) arr.Add(number);
                    obj[key] = arr;
                }
                else if (key is "RepeatCount" or "ReminderIntervalMinutes" or "LoopIntervalMinutes" or "ProblemHistoryDays" or "MaxProblemsToFetch")
                {
                    if (!int.TryParse(value, out int number) || number < 1)
                        throw new InvalidDataException(key + " must be a positive integer.");
                    obj[key] = number;
                }
                else obj[key] = value;
            }
            if (!Uri.TryCreate(updated["Zabbix"]?["Url"]?.ToString(), UriKind.Absolute, out var url) ||
                (url.Scheme != "https" && url.Scheme != "http"))
                throw new InvalidDataException("Enter a valid Zabbix URL.");
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temp, updated.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
                File.Move(temp, path, true);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
            original = updated;
            status.Text = "Saved to appsettings.json. Restart the monitor to apply changes.";
        }
        catch (Exception ex) { status.Text = "Could not save: " + ex.Message; }
    }
}
