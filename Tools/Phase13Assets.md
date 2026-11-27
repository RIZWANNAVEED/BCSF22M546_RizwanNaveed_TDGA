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

## Phase 13B cannon artwork and audio

The carriage, barrel, rotating armor, soldier layers, projectile and muzzle effects are original procedural artwork. The soldier uses separate planted legs, upper body, helmet and working arm layers. The fire and impact cues use decaying oscillators and filtered noise. Both are 24 kHz mono sources imported as ADPCM.

Run this in a fresh Windows PowerShell session from the project root to regenerate the cannon assets.

```powershell
Add-Type -AssemblyName System.Drawing
$sources = (Resolve-Path Tools/GeneratePolishAssets.cs), (Resolve-Path Tools/GenerateCannonAssets.cs)
Add-Type -Path $sources -ReferencedAssemblies System.Drawing
[GeneratePolishAssets]::RunCannon((Get-Location).Path)
```

### Attack resolution at session end

A tap reserves the enemy until impact. On Victory or Game Over, the session first disables input, spawning and castle damage. It then credits all remaining reserved enemies through the same defeat event used by projectile impacts, captures the final results and releases the projectile pool. Terminal credits skip impact effects and sounds. This gives accepted taps credit without extending the clock or interrupting the terminal presentation.

## Phase 13C fortress and face layers

Each fortress section is drawn on the same 448 × 548 reference grid and exported as a cropped transparent sprite. The upper keep falls separately from the reinforced platform that supports the cannon. At zero HP, Game Over fixes the session outcome immediately. The results UI waits for the destruction controller's completion event, after the rubble is visible.

Regenerate the fortress artwork, four original stone sounds and cartoon face layers in a fresh Windows PowerShell session.

```powershell
Add-Type -AssemblyName System.Drawing
$names = 'GeneratePolishAssets.cs', 'GenerateCannonAssets.cs', 'GenerateFortressAssets.cs', 'GenerateCharacterFaces.cs'
$sources = $names | ForEach-Object { (Resolve-Path "Tools/$_").Path }
Add-Type -Path $sources -ReferencedAssemblies System.Drawing
[GeneratePolishAssets]::RunFortress((Get-Location).Path)
[GeneratePolishAssets]::RunFaces((Get-Location).Path)
```

To replace a face, assign a transparent PNG imported as a Sprite to the corresponding face child’s Sprite Renderer in the prefab. Keep the aspect ratio and use the original face sprite's Pixels Per Unit or adjust the face child's local scale and position to fit. The soldier's helmet renders in front of the face. The enemy face layers move with their existing animated Visual children.
