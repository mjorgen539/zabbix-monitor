
# 🚨 Zabbix Monitor

<div align="center">

[![C#](https://img.shields.io/badge/C%23-.NET%2010.0-purple?logo=dotnet)](https://dotnet.microsoft.com/)
[![Zabbix](https://img.shields.io/badge/Zabbix-7.4+-green?logo=zabbix)](https://www.zabbix.com/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**Smart Zabbix Monitoring with Automated SMS Notifications & Logging**  
A lightweight and powerful service to monitor Zabbix problems, notify the IT team, and maintain detailed logs

</div>

---

## 📋 Table of Contents

- [Features](#-features)
- [How It Works](#-how-it-works)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Graphical Interface](#-graphical-interface)
- [Usage](#-usage)
- [Logging System](#-logging-system)
- [Project Structure](#-project-structure)
- [Advanced Settings](#-advanced-settings)
- [Troubleshooting](#-troubleshooting)
- [Security](#-security)
- [License](#-license)
- [Contributing](#-contributing)

---

## ✨ Features

### 🎯 Core Capabilities

- ✅ **Automated monitoring** every N minutes (configurable)
- 📱 **Smart SMS notifications** to multiple admins
- 🔔 **Periodic reminders** (configurable interval)
- 📊 **Problem filtering** by Severity (Warning / High / Disaster)
- 🗂️ **Spam prevention** (only new problems trigger SMS)
- 🔐 **Secure authentication** with Bearer Token
- 📝 **Full console logging** with emoji support
- ⚡ **Lightweight and fast** - no database required

### 🧠 Smart Features

- 🚫 Auto-exclusion of Acknowledged problems
- 🛠️ Auto-exclusion of problems in Maintenance Mode
- 📅 Time-based problem filtering (default: last 3 days)
- 🔄 Automatic Session and Token management
- 📤 Aggregated SMS (multiple hosts in a single message)
- 🎨 Smart color coding based on severity level
- 🆕 **Auto-creation of `appsettings.json` on first run**

### 🖥️ Cross-platform GUI

- Avalonia desktop interface for Windows and Linux.
- View active alarms with severity colors and per-alarm SMS controls.
- Enable or disable SMS for individual HIGH and DISASTER triggers without stopping monitoring.
- Edit Zabbix, SMS and monitoring settings in the graphical Settings window.
- Per-trigger SMS preferences persist in `alarm-preferences.json`.

### 📊 Advanced Logging System

- 📁 **Separate log files** for each severity level
- 🔒 **Duplicate prevention** using EventID tracking
- 🧵 **Thread-safe** file operations
- 📅 **Timestamp tracking** with full date and time
- 🎯 **Organized structure** for easy analysis
- 🔄 **Automatic cleanup** of resolved problems

---

## 🔄 How It Works

```mermaid
graph TD
    A[Service Start] --> B{appsettings.json exists?}
    B -->|No| C[Interactive Setup Wizard]
    C --> D[Create appsettings.json]
    D --> E[Initialize Logger]
    B -->|Yes| E
    E --> F[Authenticate with Zabbix]
    F --> G[Fetch Active Problems]
    G --> H[Log Each Problem to Severity File]
    H --> I{HIGH/Disaster found?}
    I -->|No| J[Wait N minutes]
    I -->|Yes| K{Already notified within reminder interval?}
    K -->|Yes| J
    K -->|No| L[Send Aggregated SMS]
    L --> M[Save Notification Time]
    M --> J
    J --> F
```

---

## 📦 Prerequisites

### Required Software

- **.NET 10.0 SDK** or higher
  - Download: https://dotnet.microsoft.com/download
- **Access to Zabbix API**
  - Version 7.0 or higher (tested with 7.4)
  - User account with API access

### Network Access

- Connection to Zabbix server (HTTPS)
- Connection to SMS panel (SMS.ir or similar)

---

## 🚀 Installation

### 1. Clone the Repository

```bash
git clone https://github.com/mjorgen539/zabbix-monitor.git
cd zabbix-monitor
```

### 2. Install NuGet Packages

```bash
dotnet restore
```

Or install manually:

```bash
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Configuration.Binder
```

### 3. Build the Project

```bash
dotnet build --configuration Release
```

### 4. First Run (Auto-Setup)

```bash
dotnet run
```

On the first run, the program will automatically:
- Detect that `appsettings.json` does not exist
- Launch an **interactive setup wizard** to create it
- Create the `logs` directory for logging

### 5. Deploy to Production Server

```bash
dotnet publish -c Release -o ./publish
```

Copy the `./publish` folder to your Windows server and run:

```powershell
.\ZabbixApiTest.exe
```

---

## ⚙️ Configuration

### Automatic Setup (First Run)

When you run the program for the first time, it will ask you for all required settings interactively:

```
⚠️ Configuration file 'appsettings.json' not found.
📝 Let's create it now...

═══════════════════════════════════════
📡 ZABBIX CONFIGURATION
═══════════════════════════════════════
Zabbix API URL (e.g., https://zabbix.local/api_jsonrpc.php): https://zabbix.irancapsule.local/api_jsonrpc.php
Zabbix Username (default: Admin): Admin
Zabbix Password: ********

═══════════════════════════════════════
📱 SMS CONFIGURATION
═══════════════════════════════════════
SMS API Key: your_api_key_here
SMS API URL (default: https://api.sms.ir/v1/send/verify): 
SMS Template ID for High Severity: 12345
How many admin mobile numbers do you want to add? (default: 1): 2
Admin 1 mobile number (e.g., 09123456789): 09123456789
Admin 2 mobile number (e.g., 09123456789): 09129876543
SMS Repeat Count per admin (default: 1): 
SMS Reminder Interval in minutes (default: 60): 

═══════════════════════════════════════
🔍 MONITORING CONFIGURATION
═══════════════════════════════════════
Check interval in minutes (default: 15): 
Problem history days (default: 3): 
Max problems to fetch (default: 100): 

✅ Configuration file created successfully!
📁 Logs directory created: C:\path\to\logs
```

### Manual Configuration (`appsettings.json`)

You can also create the file manually:

```json
{
  "Zabbix": {
    "Url": "https://zabbix.yourdomain.local/api_jsonrpc.php",
    "Username": "Admin",
    "Password": "YourPassword"
  },
  "SMS": {
    "ApiKey": "YOUR_SMS_API_KEY",
    "ApiUrl": "https://api.sms.ir/v1/send/verify",
    "HighSeverityTemplateId": "YOUR_TEMPLATE_ID",
    "AdminMobiles": [
      "09123456789",
      "09129876543",
      "09351112233"
    ],
    "RepeatCount": 1,
    "ReminderIntervalMinutes": 60
  },
  "Monitoring": {
    "LoopIntervalMinutes": 15,
    "ProblemHistoryDays": 3,
    "MaxProblemsToFetch": 100
  }
}
```

### 🔑 Parameter Reference

#### Zabbix Section

| Parameter | Description | Example |
|-----------|-------------|---------|
| `Url` | Full Zabbix API URL | `https://zabbix.local/api_jsonrpc.php` |
| `Username` | Zabbix username | `Admin` |
| `Password` | Zabbix password | `zabbix` |

#### SMS Section

| Parameter | Description | Default |
|-----------|-------------|---------|
| `ApiKey` | SMS panel API key | - |
| `ApiUrl` | SMS API endpoint | `https://api.sms.ir/v1/send/verify` |
| `HighSeverityTemplateId` | SMS template ID | - |
| `AdminMobiles` | List of admin mobile numbers | - |
| `RepeatCount` | Number of SMS per admin per alert | `1` |
| `ReminderIntervalMinutes` | Reminder interval (minutes) | `60` |

#### Monitoring Section

| Parameter | Description | Default |
|-----------|-------------|---------|
| `LoopIntervalMinutes` | Check interval (minutes) | `15` |
| `ProblemHistoryDays` | Problem time range (days) | `3` |
| `MaxProblemsToFetch` | Maximum problems to fetch | `100` |

### 📊 Severity Levels

| Code | Level | Console Color | SMS Sent | Log File |
|------|-------|---------------|----------|----------|
| `2` | Warning | 🟡 Yellow | ❌ No | `warning.log` |
| `4` | High | 🔴 Red | ✅ Yes | `high.log` |
| `5` | Disaster | 🔴 Dark Red Background | ✅ Yes | `disaster.log` |

---

## 🖥️ Graphical Interface

### Build and run

From the repository root with the .NET 10 SDK installed:

```bash
dotnet restore Gui/ZabbixMonitor.Gui.csproj
dotnet run --project Gui/ZabbixMonitor.Gui.csproj
```

Alternatively, download the `ZabbixMonitor-GUI-win-x64` or `ZabbixMonitor-GUI-linux-x64` artifact from the **Build cross-platform GUI** GitHub Actions workflow. Extract it and run the GUI executable from the directory containing `appsettings.json`. On Linux the executable may need execute permission.

### Settings and files

- Click **Settings** to view and edit the Zabbix, SMS and Monitoring sections. The editor reads and saves `appsettings.json` in the current working directory. Unknown JSON settings are retained.
- Password and API key fields are masked in the editor. The settings file still contains the configured values; keep it private.
- **Save settings** writes the file. Restart the monitor to apply changes.
- If the file does not exist, the Settings window can create it. The GUI may show a startup error until settings are saved; restart afterward.
- `alarm-preferences.json` stores per-trigger SMS choices separately. Keep it alongside `appsettings.json` when moving the installation.
- Back up both files before replacing a build; do not overwrite existing settings with files from a new build.

### Alarm display

| Severity | GUI color | SMS |
| --- | --- | --- |
| WARNING (2) | Yellow | No |
| HIGH (4) | Orange | Per-trigger toggle |
| DISASTER (5) | Red | Per-trigger toggle |
| Level 1 | Blue | No |
| Level 0 | Gray | No |

The current monitoring query requests severities 2, 4 and 5. The GUI starts monitoring automatically after loading valid settings and may send real SMS. Do not run the console and GUI monitors simultaneously unless duplicate notifications are acceptable. **Refresh now** requests an immediate monitoring cycle.

---

## 📖 Usage

### Normal Execution

```bash
dotnet run
```

**Sample Output:**

```
✅ Settings loaded from appsettings.json.
📁 Logs directory: C:\zabbix-monitor\logs

🚀 Zabbix Monitor Service started.
⏱️ Check interval: every 15 minutes
🔔 SMS reminder interval: every 60 minutes
📅 Time range: last 3 days
🛑 Press Ctrl+C to stop the service.

[14:00:00] ▶️ Starting monitoring cycle...
🔍 Fetching active problems...

Time         Severity   Host                 Problem
--------------------------------------------------------------------------------
14:33:16     DISASTER   HP-G9-DL380          System status is in critical state
   📝 Logged to disaster.log
14:20:00     HIGH       Srv-01               Database connection failed
   📝 Logged to high.log
12:55:57     WARNING    PC-32                High CPU utilization (over 90% for 5m)
   📝 Logged to warning.log

   📩 Sending SMS reminder for 2 host(s)...
   📊 Final result: 4 sent | 0 failed
   📋 Hosts notified (HIGH/Disaster): HP-G9-DL380, Srv-01

--------------------------------------------------------------------------------
📊 Total problems found: 3
🚨 HIGH/Disaster alerts: 2 | SMS sent hosts: 2

⏳ Waiting for 15 minutes... (Press Ctrl+C to exit)
```

### Stop the Service

Press `Ctrl + C` for graceful shutdown.

### Run as Background Service (Windows)

```powershell
# Using Windows Service (recommended)
sc create ZabbixMonitor binPath= "C:\path\to\ZabbixApiTest.exe" start= auto
sc start ZabbixMonitor

# Or using Task Scheduler
# Create a task that runs at system startup
```

---

## 📊 Logging System

### Overview

The application maintains a comprehensive logging system that:
- Creates separate log files for each severity level
- Prevents duplicate entries using EventID tracking
- Uses thread-safe file operations
- Provides organized and readable log entries

### Log File Structure

```
logs/
├── warning.log      # All Warning level problems
├── high.log         # All High level problems
└── disaster.log     # All Disaster level problems
```

### Log Entry Format

Each log entry follows this format:

```
YYYY-MM-DD HH:MM:SS | SEVERITY   | HOST_NAME            | Problem Description
```

### Logging Features

| Feature | Description |
|---------|-------------|
| **Separate Files** | Each severity has its own log file |
| **Duplicate Prevention** | EventIDs are tracked to prevent duplicate entries |
| **Thread-Safe** | Uses `lock` to prevent race conditions |
| **Readable Format** | Clear timestamp, severity, host, and problem |
| **Error Handling** | Gracefully handles file write errors |
| **Console Feedback** | Shows when logs are written |
| **Automatic Cleanup** | Resolved problems are removed from tracking |

### Analyzing Logs

You can easily analyze logs using standard tools:

```bash
# Count problems by severity
wc -l logs/*.log

# Search for specific host
grep "HOST-01" logs/*.log

# Find problems in time range
grep "2026-07-14 14:" logs/*.log

# Sort by timestamp
sort logs/high.log
```

---

## 📁 Project Structure

```
zabbix-monitor/
├── Gui/                          # Avalonia desktop GUI and settings editor
├── AlarmPreferences.cs           # Persistent per-trigger SMS preferences
├── alarm-preferences.json        # Runtime preferences (generated locally)
├── .github/workflows/build-gui.yml # Windows/Linux GUI build
├── Program.cs                    # Main entry point and logic
├── SMSHelper.cs                  # SMS sending class
├── Logger.cs                     # Logging system
├── appsettings.json              # Configuration file (auto-created)
├── ZabbixApiTest.csproj          # Project file
├── README.md                     # This file
├── LICENSE                       # License file
├── .gitignore                    # Git ignore rules
├── logs/                         # Log files directory (auto-created)
│   ├── warning.log
│   ├── high.log
│   └── disaster.log
└── bin/
    └── Release/net10.0/           # Compiled binaries
```

### File Descriptions

| File | Description |
|------|-------------|
| `Program.cs` | Main logic, monitoring loop, Zabbix API communication |
| `SMSHelper.cs` | SMS sending methods via SMS.ir panel |
| `Logger.cs` | Logging system with severity-based files |
| `appsettings.json` | Settings (auto-created on first run) |
| `logs/` | Directory containing log files |
| `.gitignore` | Excludes sensitive files from Git |

---

## 🔧 Advanced Settings

### 1. Change Check Interval

Check every 1 minute:

```json
"Monitoring": {
  "LoopIntervalMinutes": 1
}
```

### 2. Change Reminder Interval

Remind every 2 hours:

```json
"SMS": {
  "ReminderIntervalMinutes": 120
}
```

### 3. Add New Admin

```json
"AdminMobiles": [
  "09123456789",
  "09129876543",
  "09351112233",
  "09198887766"
]
```

### 4. Change Time Range

Show problems from last 7 days:

```json
"Monitoring": {
  "ProblemHistoryDays": 7
}
```

### 5. Send Multiple SMS per Admin

```json
"SMS": {
  "RepeatCount": 3
}
```

### 6. Optimal Configuration for Critical Environments

```json
{
  "SMS": {
    "ReminderIntervalMinutes": 60
  },
  "Monitoring": {
    "LoopIntervalMinutes": 1
  }
}
```

**Result:**
- ✅ Checks every 1 minute
- ✅ Sends SMS immediately when HIGH/Disaster appears
- ✅ Reminds every 1 hour if problem persists
- ✅ Prevents SMS spam
- ✅ Maintains detailed logs for analysis

---

## 🐛 Troubleshooting

### "Session terminated" Error

**Cause:** Token expired  
**Solution:** The program automatically gets a new token each cycle. If the error persists, check Zabbix connectivity.

### "Invalid parameter auth" Error

**Cause:** Using an old Zabbix version  
**Solution:** Ensure Zabbix is version 6.0 or higher.

### SMS Not Being Sent

**Check:**

1. ✅ `ApiKey` is correct in `appsettings.json`
2. ✅ SMS panel is active
3. ✅ `HighSeverityTemplateId` is correct
4. ✅ Mobile numbers are in correct format (start with 09)

### SSL Certificate Error

**Cause:** Self-signed certificate in Zabbix  
**Solution:** The code already ignores SSL errors:

```csharp
handler.ServerCertificateCustomValidationCallback = 
    (message, cert, chain, errors) => true;
```

### Emojis Not Displaying

**Cause:** Console encoding issue  
**Solution:** The program sets UTF-8 encoding automatically. For best results, use **Windows Terminal**.

### Too Many Problems Not Shown

**Cause:** `MaxProblemsToFetch` limit  
**Solution:** Increase the value:

```json
"Monitoring": {
  "MaxProblemsToFetch": 500
}
```

### Configuration File Not Auto-Created

**Cause:** Permission issue  
**Solution:** Run the program as Administrator or ensure write access to the directory.

### Logs Not Being Written

**Cause:** Permission issue or disk full  
**Solution:** 
1. Check write permissions on the `logs` directory
2. Ensure sufficient disk space
3. Check console for error messages

### Duplicate Log Entries

**Cause:** EventID tracking issue  
**Solution:** This should not happen. If it does, restart the application.

---

## 📱 SMS Template Sample

For SMS.ir panel, suggested template:

```
🚨 Zabbix Alert

Hosts with issues:
{PROBLEM}

Time: {TIME}
Please investigate
```

**Parameters:**

- `{PROBLEM}`: List of hosts (auto-filled)
- `{TIME}`: Send time (auto-filled)

---

## 🔄 Updating

### Get Latest Changes

```bash
git pull origin main
dotnet restore
dotnet build
```

### Check Version

```bash
dotnet --version
```

---

## 🔐 Security

### ⚠️ Important Notes

1. **Never** commit `appsettings.json` or `alarm-preferences.json` to Git
2. **Never** commit log files to Git
3. Use `.gitignore`:

```gitignore
# Ignore appsettings with credentials
appsettings.json

# Ignore log files
logs/
*.log

# But keep sample file
!appsettings.example.json
```

4. Create a sample file:

```bash
cp appsettings.json appsettings.example.json
# Then remove sensitive values from appsettings.example.json
```

### Best Practices

- ✅ Use a dedicated Zabbix user with minimal permissions
- ✅ Rotate SMS API keys periodically
- ✅ Restrict file permissions on production server
- ✅ Use Windows Service instead of running in console
- ✅ Monitor the service health
- ✅ Regularly review log files
- ✅ Archive old logs periodically

---

## 📝 License

This project is licensed under the **MIT License**.  
See the [LICENSE](LICENSE) file for details.

---

## 🤝 Contributing

Contributions are welcome!

### How to Contribute

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📞 Support

### Report Issues

For bug reports or feature requests, use [Issues](https://github.com/yourusername/zabbix-monitor/issues).

### Contact

- 📧 Email: m.nazari31@gmail.com
- 💬 Telegram: @mahmoud_mn

---

## 🙏 Acknowledgments

- **Zabbix** team for the excellent monitoring platform
- **SMS.ir** for the SMS API
- **.NET** community for powerful tools
