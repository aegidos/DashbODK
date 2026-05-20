# DashbODK

![DashbODK](https://img.shields.io/badge/DashbODK-BETA-orange?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![WPF](https://img.shields.io/badge/WPF-Windows-0078D4?style=for-the-badge&logo=windows)

**DashbODK** ist ein 3D Asset Viewer Tool für Biome-Management, entwickelt mit WPF und .NET 8.

## ?? Features

- **Biome Generator**: Verwaltung verschiedener Biome (Molten, Sulfuric, Swamp, Thornwood, Veldom, Wastes)
- **3D Viewport**: GLB Asset Viewer (in Entwicklung)
- **AI Scene Architect**: Intelligenter Scene Builder
- **Transform Controls**: Move, Rotate, Scale Tools
- **Dark Theme UI**: Professionelles Gaming-Tool Design

## ?? Technologie Stack

- .NET 8 (Windows)
- WPF (Windows Presentation Foundation)
- MVVM Architecture
- C# 12

## ?? Projekt Struktur

```
DashbODK/
??? Models/          # Datenmodelle (Biome, Asset)
??? ViewModels/      # MVVM ViewModels
??? MainWindow.xaml  # Haupt-UI
??? App.xaml         # Application Entry Point
```

## ?? UI Komponenten

### Left Panel - Biome Generator
- Scrollbare Biome-Karten mit Thumbnails
- Biome-Beschreibungen
- Asset-Verwaltung

### Center - 3D Viewport
- Toolbar (Move/Rotate/Scale)
- Grid Background
- SUN Control Panel
- Transform Gizmo

### Right Panel - Inspector/Agent
- AI Scene Architect
- Scene Description Input
- Blueprint Generator

## ??? Installation

1. Clone das Repository
2. Öffne `DashbODK.sln` in Visual Studio 2022
3. Build & Run (F5)

## ?? Roadmap

- [ ] GLB/GLTF 3D Model Loader Integration
- [ ] Asset Import/Export
- [ ] Real-time 3D Rendering
- [ ] AI Scene Generation
- [ ] Biome Templates Export

## ?? License

Dieses Projekt ist im Entwicklungsstadium (BETA).

---

**Entwickelt mit ?? und .NET 8**
