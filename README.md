# RecycleGoblin 🗑️💀

An animated Windows Recycle Bin icon replacer that plays a skull "eating" animation when you delete files.

## Features

- 🎬 **Animated Icon**: Plays a 36-frame skull animation when items are added to the recycle bin
- 👻 **Background Operation**: Runs silently in the system tray
- 🔄 **Automatic Monitoring**: Checks the recycle bin state every 500ms
- 🎨 **Dynamic Icons**: Shows different skull states for empty/full recycle bin
- 💻 **System Integration**: Replaces the Windows system recycle bin icon

## How It Works

1. **Background Monitoring**: The app runs in the background and monitors your recycle bin continuously
2. **State Detection**: It detects when items are added (transition from empty to non-empty)
3. **Animation Trigger**: When deletion is detected, it plays the skull "eating" animation
4. **Icon Update**: After the animation, it sets the appropriate icon (empty or full skull)

## Installation & Usage

### Prerequisites
- Windows 10/11
- .NET 8.0 Runtime
- Administrator privileges (required to modify system icons)

### Running the App

1. **Build the project**:
   ```bash
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```
   Or run the executable from `bin/Debug/net8.0-windows/RecycleGoblin.exe`

3. **The app will**:
   - Start automatically in the system tray
   - Replace your recycle bin icon with the skull icon
   - Play the animation whenever you delete files

4. **System Tray Controls**:
   - **Double-click** the tray icon to show the main window
   - **Right-click** for options:
     - Show Window
     - Exit

### Important Notes

⚠️ **Administrator Rights**: The app needs to run with administrator privileges to modify the Windows registry and change the recycle bin icon.

⚠️ **Icon Persistence**: The custom icons will persist until you exit the app. When you close RecycleGoblin, Windows will revert to the default recycle bin icons.

## File Structure

```
RecycleGoblin/
├── Assets/
│   └── SkullFrames/          # 36 PNG animation frames (frame_000.png to frame_035.png)
├── RecycleWatcher.cs         # Core monitoring and icon-changing logic
├── MainWindow.xaml           # Main window UI (hidden by default)
├── MainWindow.xaml.cs        # Main window code-behind
├── App.xaml                  # Application definition
└── App.xaml.cs              # Startup logic and system tray setup
```

## Technical Details

### Animation Frames
- **Format**: PNG images
- **Count**: 36 frames
- **Location**: `Assets/SkullFrames/frame_000.png` to `frame_035.png`
- **Frame Rate**: ~20 FPS (50ms delay between frames)

### Monitoring
- **Check Interval**: 500ms
- **Method**: File system check of `C:\$Recycle.Bin`
- **Trigger**: Empty → Non-empty state transition

### System Integration
- **Registry Path**: `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}\DefaultIcon`
- **Shell Notification**: Uses `SHChangeNotify` to refresh the desktop icon

## Customization

### Change Animation Speed
Edit `RecycleWatcher.cs`, line 64:
```csharp
private async Task PlayEatAnimation(int delayMs = 50)  // Change 50 to desired milliseconds
```

### Change Monitoring Interval
Edit `App.xaml.cs`, line 41:
```csharp
timer.Interval = TimeSpan.FromMilliseconds(500);  // Change 500 to desired milliseconds
```

### Use Different Icons
Replace the PNG files in `Assets/SkullFrames/` with your own animation frames. Make sure to:
- Use the same naming convention (`frame_000.png` to `frame_035.png`)
- Maintain 36 frames for the animation
- Use PNG format

## Troubleshooting

### Icon doesn't change
- Make sure to run the app as Administrator
- Check that the `Assets/SkullFrames` folder exists with all animation frames
- Verify the paths in `App.xaml.cs` point to valid icon files

### Animation doesn't play
- Ensure all 36 PNG frames are present in `Assets/SkullFrames`
- Check the application isn't throwing exceptions (run from command line to see errors)

### App doesn't start
- Verify .NET 8.0 Runtime is installed
- Check that all dependencies are built correctly (`dotnet build`)

## License

This project is provided as-is for educational and personal use.

## Credits

Created with WPF and .NET 8.0
