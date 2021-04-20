# VR Architectural Showroom

An interactive stereoscopic Virtual Reality tile showroom built with **Unity (HDRP)**, **C#**, and **SteamVR / OpenVR** for the ENG 4000 engineering capstone at York University's Lassonde School of Engineering.

The application lets users walk through a photorealistic interior living space in VR and dynamically swap floor tile materials in real time using motion controllers.

---

## Live Floor-Tile Swapping in VR

| Light Plank Tiles | Marble Square Tiles | Charcoal Slate Tiles |
| :---: | :---: | :---: |
| ![VR Showroom — Light Plank Tiles](docs/vr-tile-plank.jpg) | ![VR Showroom — Marble Square Tiles](docs/vr-tile-square.jpg) | ![VR Showroom — Charcoal Slate Tiles](docs/vr-tile-slate.jpg) |

---

## Key Features

- **Real-Time Tile Swapping & Material Generation:** Dynamically loads tile metadata and textures, constructs runtime materials (`GenerateMaterial.cs`, `TileMaterial.cs`, `TileFamily.cs`), and applies them across showroom floor planes (`AddTilesToPlane.cs`, `ChangeMaterial.cs`).
- **SteamVR / OpenVR Controller Interaction:** Raycast laser pointers (`Pointer.cs`, `PointerCollision.cs`) and extensible interaction handlers (`BaseInteract.cs`, `TileInteract.cs`, `GameObjectInteract.cs`, `MenuButton.cs`) for selecting tiles, toggling menus, and navigating scenes in VR.
- **High-Fidelity Interior Rendering:** Configured with Unity's **High Definition Render Pipeline (HDRP 7.3.1)** and **Bakery** GPU lightmapping for realistic architectural lighting and reflections at VR framerates.
- **Companion Tile Manager (`TileManager` branch):** A separate Unity utility on the [`TileManager`](https://github.com/OmarYM/Virtual-Showroom/tree/TileManager) branch for importing scanned tile textures, editing series/finish/size metadata, and exporting tile packs consumed by the VR showroom.

---

## Project Structure

```text
Virtual_Showroom/
├── Assets/
│   ├── Scripts/
│   │   ├── Interaction/        # BaseInteract, TileInteract, GameObjectInteract, MenuButton, ButtonMaterial
│   │   ├── Material/           # TileMaterial, TileFamily, AddTilesToPlane, ChangeMaterial
│   │   ├── UI/                 # MainMenu, MenuController, MenuUp, MenuDown
│   │   ├── GenerateMaterial.cs # Runtime material construction from tile assets
│   │   ├── Pointer.cs          # VR controller laser pointer & hit detection
│   │   ├── PointerCollision.cs # Raycast collision handling
│   │   ├── SceneHandler.cs     # Scene transitions and showroom state
│   │   └── TileData.cs         # Tile metadata representation
│   ├── Bakery/                 # Baked lightmap storage and runtime lightmap components
│   └── ...                     # Scenes, HDRP settings, SteamVR input bindings, materials
├── Packages/manifest.json      # Unity 2019.4.17f1, HDRP 7.3.1, OpenVR & Oculus Standalone XR
└── ProjectSettings/
```

---

## Team & Attribution

Built as a two-person engineering capstone (ENG 4000, York University):
- **Omar Mohamud:** Core VR prototype, Unity/HDRP project setup, SteamVR/OpenVR integration, controller pointer & tile-placement / material-swapping interaction systems.
- **Daniel Kozlovsky:** In-VR UI menus, button controls, and tutorial flow.

---

## Running Locally

1. Install **Unity `2019.4.17f1`** (LTS) with Windows build support.
2. Clone this repository and open the `Virtual_Showroom/` folder in Unity Hub.
3. Connect a SteamVR-compatible headset (OpenVR or Oculus PCVR) and press **Play** in the main showroom scene.
4. *(Optional)* To import custom tile textures, check out the [`TileManager`](https://github.com/OmarYM/Virtual-Showroom/tree/TileManager) branch and build the companion utility into the same output directory.
