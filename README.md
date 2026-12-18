# MyHexxagon

MyHexxagon game plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/Hexxagon.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild Source/MyHexxagon/MyHexxagon.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Skins

The package ships skin files for `Blue3`, `Blue3wide`, `Titan` and `DefaultWideHD`.
`Titan` and `DefaultWideHD` are 1920x1080 layouts for MediaPortal 1.39; the header
uses `#header.label` mapped to the plugin's `#header_label` property. Each skin
directory includes the required `Media\Hexxagon` textures and `Sounds` files.

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* window 1234711 opens with the hexagonal board and controls in the MediaPortal 1.39
  Titan skin, and the New Game button receives focus
* package passes release preflight and portable client smoke test (x86 and x64)

Origin and licence: see `NOTICE.md`.
