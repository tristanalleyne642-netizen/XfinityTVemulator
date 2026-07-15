# Xfinity TV Emulator

A Windows desktop application that emulates an Xfinity TV box interface with Bluesky authentication.

## Features

- 🔐 **Bluesky Authentication**: Sign in using your Bluesky credentials
- 📺 **TV Guide**: Browse channels and current programs
- 🎯 **Xfinity Integration**: Connects to Xfinity TV APIs for listings
- 💻 **Windows Desktop App**: Runs as a standalone .exe

## Tech Stack

- **Language**: C# .NET 8
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Authentication**: Bluesky AT Protocol
- **APIs**: Xfinity TV REST APIs

## Requirements

- Windows 10 or later
- .NET 8.0 Runtime

## Build & Run

```bash
dotnet build
dotnet run
```

## Publish as .exe

```bash
dotnet publish -c Release -o .\publish
```

The .exe will be in the `publish` folder.

## Project Structure

```
├── Views/              # XAML UI screens
├── Models/             # Data models
├── Services/           # Auth & API services
├── MainWindow.xaml     # Main app container
└── App.xaml            # Application configuration
```

## To-Do

- [ ] Integrate real Xfinity TV APIs
- [ ] Add video streaming capability
- [ ] Implement favorites/bookmarks
- [ ] Add DVR functionality
- [ ] Program guide search
- [ ] Settings/preferences panel

## License

MIT