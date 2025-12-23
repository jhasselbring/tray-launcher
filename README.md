# Runner - System Tray Process Manager

A lightweight Windows system tray application for managing long-running processes with JSON configuration.

## Quick Start

1. Download or build `Runner.exe`
2. Create `runner.json` in the same directory
3. Add `icon.ico` (optional, for custom tray icon)
4. Run `Runner.exe`

## Configuration

Create a `runner.json` file:

```json
{
    "name": "ComfyUI",
    "trayTitle": "ComfyUI - Click to start",
    "icon": {
        "path": "icon.ico"
    },
    "menu": {
        "items": [
            {
                "label": "ComfyUI",
                "command": "node start_comfyui.js",
                "workingDir": "D:/Applications/ComfyUI",
                "longRunning": true,
                "default": true
            },
            {
                "label": "separator"
            },
            {
                "label": "ComfyUI Dir",
                "command": "explorer D:/Applications/ComfyUI"
            },
            {
                "label": "Quit",
                "action": "quit"
            }
        ]
    }
}
```

## Menu Item Options

### Required Fields
- `label`: Text displayed in menu

### Optional Fields
- `command`: Command to execute
- `action`: Special action (`quit`)
- `longRunning`: Track process and show View/Exit submenu (default: `false`)
- `workingDir`: Working directory for command
- `default`: Execute on left-click of tray icon (default: `false`)
- `enabledWhen`: `"always"`, `"running"`, `"stopped"` (default: `"always"`)
- `showWhen`: `"always"`, `"running"`, `"stopped"` (default: `"always"`)

### Long-Running Process Behavior

**When stopped:**
```
▶ Start ComfyUI    ← Click to start
```

**When running:**
```
▶ ComfyUI          ← Becomes submenu
  ├─ View          ← Show logs
  └─ Exit          ← Stop process
```

**Regular commands** (not long-running) always stay as single items.

## Icon Configuration

**Recommended:** Use a `.ico` file for best color accuracy:
```json
"icon": {
    "path": "icon.ico"
}
```

**Alternative:** Generate from text (simple colored square with letter):
```json
"icon": {
    "text": "C",
    "color": [73, 109, 137],
    "textColor": [255, 255, 255]
}
```

**Note:** PNG files are supported but .ico files preserve colors better in the system tray.

## Building from Source

**Prerequisites:** .NET 8 SDK or later

**Debug build:**
```bash
dotnet build
```

**Release build (single-file, 69MB):**
```bash
dotnet publish -c Release
```

Output: `bin\Release\net8.0-windows\win-x64\publish\Runner.exe`

**Requirements:** Windows 10 or later (self-contained, no .NET runtime needed)

## Example: Development Server

```json
{
    "name": "Dev Server",
    "trayTitle": "Dev Server - Click to start",
    "icon": {
        "text": "DEV",
        "color": [40, 167, 69]
    },
    "menu": {
        "items": [
            {
                "label": "Dev Server",
                "command": "npm run dev",
                "workingDir": "C:/Projects/MyApp",
                "longRunning": true,
                "default": true
            },
            {
                "label": "separator"
            },
            {
                "label": "Open Browser",
                "command": "start http://localhost:3000",
                "enabledWhen": "running"
            },
            {
                "label": "Quit",
                "action": "quit"
            }
        ]
    }
}
```

## Files

**Distribution (3 files):**
- `Runner.exe` - The application (69MB, self-contained)
- `runner.json` - Configuration file
- `icon.ico` - Custom tray icon (optional)

**Source:**
- `Program.cs` - Entry point
- `TrayApplicationContext.cs` - Main tray logic
- `ProcessManager.cs` - Process lifecycle management
- `ConfigManager.cs` - Configuration loading
- `IconManager.cs` - Icon handling
- `LogViewer.cs` - Log viewer window
- `Models/AppConfig.cs` - Data models
