# KeeAnywhere logo

The KeeAnywhere logo: a white padlock with an orange cloud on a blue circle (#514).

| File | Content |
|---|---|
| `KeeAnywhere.svg` | Master, used for all sizes from 24x24 pixels |
| `KeeAnywhere_16x16.svg` | Simplified version for 16x16 pixels (no rim, padlock aligned to the pixel grid) |
| `social-preview.svg` | Link preview of the website (Open Graph image, 1280x640 pixels) |
| `build-icons.ps1` | Creates the PNG and ICO files for the plugin (`KeeAnywhere/Resources`) and the website (`docs`), including the link preview |

Colors: blue `#3E9EF8`, rim `#64B1F9`, orange `#FB8C00`, white `#FFFFFF`.

## Creating the icons

After changing an SVG file, run in Windows PowerShell (needs Microsoft Edge):

```
powershell -ExecutionPolicy Bypass -File branding\build-icons.ps1
```

## License

The logo (the files in this folder and the images created from them) is licensed under [Creative Commons Attribution 4.0 International (CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/) - © Daniel Bölts. The source code of KeeAnywhere is licensed under the [MIT license](../LICENSE).

You may use the logo to refer to KeeAnywhere, e.g. in articles, package repositories or distribution packages. Please don't use it for forks or other products in a way that could make them look like KeeAnywhere or as endorsed by KeeAnywhere.
