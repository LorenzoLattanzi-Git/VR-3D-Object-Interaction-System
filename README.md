# VR 3D Object Interaction System

**Author:** Lorenzo Lattanzi  
**Developed at:** Scuola Normale Superiore, SMART Lab (internship)

A prototype Unity VR application for Oculus Quest 2 that lets the user load a local 3D model (.obj) at runtime, then grab and rotate it with virtual hands.

## Tools

- **Headset:** Oculus Quest 2, with Touch controllers
- **Engine:** Unity 3D
- **Language:** C# (Visual Studio 2019)
- **Plugins (included in the repository):**
  - **Oculus Integration**: virtual hands and grabbing (OVRGrabber, OVRGrabbable)
  - **Runtime OBJ Importer** (Dummiesman): loads `.obj` models at runtime
  - **Simple File Browser**: lets the user pick a local file inside VR

## Features

- Load a `.obj` model at runtime through an in-app file browser
- Only one object in the scene at a time
- Grab and rotate the object with virtual hands driven by the Touch controllers; the object stays in place while rotating
- The collider is sized automatically from the model's bounds, so models of any size can be grabbed
- UI buttons:
  - **Spawn**: opens the file browser and loads the selected model
  - **Delete**: removes the current object
  - **Reset**: reloads the scene
- (Optional) **Toggle Panel**: opens/closes a custom UI panel with `PanelManager.cs`

## Project structure

```
Assets/
├─ Scenes/
│  └─ SampleScene.unity        # Main scene
├─ Scripts/
│  └─ Locale/
│     ├─ ButtonSpawnLocale.cs  # Spawn, delete and reset
│     └─ PanelManager.cs       # Optional UI panel (not used in the default scene)
├─ OBJImport/                  # Runtime OBJ Importer plugin
├─ Oculus/                     # Oculus Integration plugin
├─ Plugins/
│  └─ SimpleFileBrowser/       # Simple File Browser plugin
├─ Resources/
└─ XR/
3dmodel/                       # Sample .obj files
Packages/                      # Unity packages
ProjectSettings/               # Unity project settings
```

## Setup

1. Open the project with the Unity version listed in `ProjectSettings/ProjectVersion.txt`.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Connect an Oculus Quest 2 to build and test on the device.

**Note:** do not update the plugins, to keep them compatible with the scripts.

## How the UI buttons are connected

- **Spawn:** OnClick() → GameObject with `ButtonSpawnLocale.cs` → `Click()`
- **Delete:** OnClick() → GameObject with `ButtonSpawnLocale.cs` → `DeleteObj()`
- **Reset:** OnClick() → GameObject with `ButtonSpawnLocale.cs` → `ResetScene()`
- (Optional) **Toggle Panel:** OnClick() → panel with `PanelManager.cs` → `TogglePanel()`

## Components added to each loaded object

- **SphereCollider** (trigger), sized from the model's bounds, to detect the hands
- **Rigidbody** (`isKinematic = true`, no gravity, position frozen, rotation free)
- **OVRGrabbable**, so the object can be grabbed and rotated

## Sample models

The `3dmodel` folder contains sample `.obj` files to load at runtime. You can add your own models for testing.

## Credits

- Oculus Integration (Meta)
- Runtime OBJ Importer by Dummiesman
- Simple File Browser by yasirkula
