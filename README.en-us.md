# ImageViewer

English | [简体中文](README.md)

ImageViewer is a cross-platform image viewer built with Avalonia and targeting .NET 10. It is designed for desktop image viewing, zooming, rotation, and directory browsing.

## Features

- Open a single image and automatically discover other images in the same directory.
- Support JPEG, PNG, BMP, GIF, WebP, and TIFF image formats.
- Navigate to the previous, next, first, or last image.
- Fit images to the window, display them at 1:1 actual size, zoom with the mouse wheel, and pan by dragging.
- Rotate images 90 degrees to the left or right.
- View images in full-screen mode, with the toolbar and status bar hidden automatically.
- Display the current image name, index, dimensions, file size, format, and zoom status in the status bar.

## Technology Stack

- .NET 10
- Avalonia 12
- Avalonia Fluent Theme
- Packaging.DebUOS

## Project Structure

```text
ImageViewer
├── Code                  # Application source code
│   ├── Models            # Image information models
│   ├── Services          # Image directory, zoom, and status services
│   ├── Icons             # Application icon resources
│   ├── App.axaml         # Avalonia application definition
│   ├── MainWindow.axaml  # Main window UI
│   └── Program.cs        # Application entry point
├── Docs                  # Requirements, design, and test documentation
├── README.md             # Chinese documentation
└── README.en-us.md       # English documentation
```

## Running Locally

Enter the application source directory:

```bash
cd Code
```

Restore dependencies and run the application:

```bash
dotnet restore
dotnet run
```

You can also pass an image path at startup:

```bash
dotnet run -- "D:\Pictures\sample.png"
```

## Common Operations

### Toolbar

- `Open`: Select and open an image file.
- `←` / `→`: Switch to the previous or next image.
- `Fit to Window`: Display the entire image within the current window.
- `1:1`: Display the image at its actual pixel size.
- `↺` / `↻`: Rotate the image left or right.
- `Full Screen`: Enter or exit full-screen mode.

### Mouse Operations

- Mouse wheel: Switch to the previous or next image.
- `Ctrl` + mouse wheel: Zoom around the mouse pointer.
- Left-button drag: Pan an image when it is larger than the viewport.
- Double-click the image area: Toggle between fit-to-window and 1:1 actual size.

### Keyboard Shortcuts

| Shortcut | Action |
| --- | --- |
| `Ctrl` + `O` | Open an image |
| `←` / `→` | Previous / next image |
| `Home` / `End` | First / last image |
| `Ctrl` + `0` | Fit to window |
| `Ctrl` + `1` or `Ctrl` + `9` | 1:1 actual size |
| `Ctrl` + `+` / `Ctrl` + `-` | Zoom in / out |
| `Ctrl` + `,` / `Ctrl` + `.` | Rotate left / right |
| `F11` or `F` | Toggle full screen |
| `Esc` | Exit full screen |
| `Ctrl` + `Q` | Close the application |

## Build

Run the following command in the `Code` directory:

```bash
dotnet build -c Release
```

## Publishing

To publish a Linux deb package, add the `-t:CreateDebUOS` parameter to the publish command. For more information, see [Packaging.DebUOS 专门为 dotnet 应用制作 UOS 安装包 - lindexi - 博客园](https://www.cnblogs.com/lindexi/p/17995729).

To publish for LoongArch, add the New World package source:

```bash
dotnet nuget add source -n lnuget.loongnix.cn --protocol-version 3 https://lnuget.loongnix.cn/v3/index.json
```

If the following error occurs after adding the source:

```text
error NU1302: You are running the 'restore' operation with an 'HTTP' source, 'http://lnuget.loongnix.cn/v3/package/microsoft.netcore.app.runtime.linux-loongarch64/index.json'. Non-HTTPS access will be removed in a future version. Consider migrating to an 'HTTPS' source.
```

Follow [dotnet 解决使用本地不安全 http 的 NuGet 源 NU1803 警告或构建失败问题 - lindexi - 博客园](https://www.cnblogs.com/lindexi/p/18312649) to configure the insecure HTTP NuGet source explicitly.

Example publish command:

```bash
dotnet publish -r linux-loongarch64 -c release --self-contained true -t:CreateDebUOS
```

After publishing, the output and deb package can be found under `artifacts\publish\ImageViewer`.

## Acknowledgements

- [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) for providing multimedia decoding capabilities.

## References

- [Avalonia Documentation](https://docs.avaloniaui.net/)
- [Packaging.DebUOS 专门为 dotnet 应用制作 UOS 安装包 - lindexi - 博客园](https://www.cnblogs.com/lindexi/p/17995729)
- [使用 PublishAotClang 轻松交叉编译 Linux Native AOT - jiulang - 博客园](https://www.cnblogs.com/kewei/p/20887495)
