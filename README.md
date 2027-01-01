# MyHexxagon

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MyHexxagon/
- Original author(s): Mark Koenig (kroko)
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MyHexxagon game plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/MyHexxagon-0.4.4.0.mpe1` - install it from
MediaPortal Configuration via *Extensions -> File -> Install package*. The
package installs only `Plugins\Windows\Hexxagon.dll` and the three language
files; the `MyHexxagon.xml` layout is maintained by the MediaPortal 1.39 skins
(Titan, DefaultWideHD and the other maintained skins).

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild Source/MyHexxagon/MyHexxagon.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Skins

The `MyHexxagon.xml` layouts and their `Media\Hexxagon` textures are owned by
the maintained MediaPortal 1.39 skins (Titan, DefaultWideHD and the other
maintained skins). The header uses `#header.label` mapped to the plugin's
`#header_label` property. The package no longer ships `%Skin%` files.

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* 0.4.4.0: package cleanup - all `%Skin%` files removed; the package ships only
  the plugin DLL and language files
* window 1234711 opens with the hexagonal board and controls in the MediaPortal 1.39
  Titan skin, and the New Game button receives focus
* package passes release preflight and portable client smoke test (x86 and x64)

Origin and licence: see `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MyHexxagon, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MyHexxagon - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MyHexxagon - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MyHexxagon - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MyHexxagon - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
