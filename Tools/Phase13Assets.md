# Original Phase 13 assets

`GeneratePolishAssets.cs` draws the battlefield, castle, enemies, bronze turret, UI frames and spark sprite with antialiased shapes in Windows System.Drawing. It also synthesizes the music and effects from oscillators, envelopes and generated noise. The artwork, melody and effects were created for this project. The generator uses deterministic seeds for authored details.

Run the following in Windows PowerShell from the project root to regenerate the PNG and WAV source files. Unity keeps the existing `.meta` files and their asset references on reimport.

```powershell
Add-Type -AssemblyName System.Drawing
Add-Type -Path (Resolve-Path Tools/GeneratePolishAssets.cs) -ReferencedAssemblies System.Drawing
[GeneratePolishAssets]::Run((Get-Location).Path)
```

The sky uses layered evergreen silhouettes behind a slate-and-brass keep. Green, red and violet separate the three enemies by color as well as silhouette. UI textures use nine-slice borders. Unity imports sprites with bilinear filtering and mipmaps disabled.

The 24-second music loop uses plucked modal harmonies and wraps its note tails at the loop boundary. The eight effects cover countdown, start, defeat, nonlethal castle hits, castle destruction, buttons, victory and game over. The WAV sources are 24 kHz mono. Unity streams the music as Vorbis and imports the short effects as ADPCM.
