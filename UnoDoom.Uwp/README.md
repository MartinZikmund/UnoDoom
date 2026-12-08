# UnoDoom on Xbox (Uno's UWP CoreWindow host)

`UnoDoom.Uwp` packages a framework-dependent publish of the `net10.0-desktop` head (the "payload") into a UWP
app that runs on Uno's UWP CoreWindow host, so it installs on an Xbox in Developer Mode. Uno itself comes from a
checkout of the host branch (`dev/mazi/pending/skia-uwp-host-demo`), passed as `-UnoHostSrcDir`.

```powershell
# Test-signed .msix (CN=UnoUwpHostSampleTest), with the shareware IWAD next to the bundled Freedoom
.\build-local.ps1 -Msix -Wad D:\path\to\doom1.wad

# Install through Device Portal and start straight in the game
.\deploy-xbox.ps1 -XboxIp 192.0.2.10 -LaunchArgs iwad=doom1.wad
```

`iwad=<file>` skips the WAD picker and starts that file from `Assets`. Without it the app opens the picker, which
works with the controller too.

## Controls

| Gamepad | Playing | In a menu |
| :------ | :------ | :-------- |
| D-pad / left stick | move, turn | navigate |
| A / right trigger | fire | select |
| B | use | back |
| X | use | |
| Y | | "yes" in prompts |
| Left trigger | run | |
| Bumpers | strafe | |
| Right stick | turn | |
| Menu | menu | close |
| View | automap | |

No sound or music yet: the Uno heads don't implement them.
