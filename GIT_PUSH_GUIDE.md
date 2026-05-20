# Git Push Anleitung

## ? Lokales Repository wurde erfolgreich erstellt!

**Commit:** `2b5b522` - "Initial commit: DashbODK v1.0 BETA - 3D Asset Viewer with Biome Generator"  
**Dateien:** 12 files, 785 insertions

---

## ?? Nächste Schritte zum Pushen auf GitHub:

### Option 1: Neues GitHub Repository erstellen (empfohlen)

1. **Gehe zu GitHub**: https://github.com/new
2. **Repository Name**: `DashbODK`
3. **Description**: "3D Asset Viewer Tool für Biome Management - WPF .NET 8"
4. **Visibility**: Public oder Private (deine Wahl)
5. **WICHTIG**: ? NICHT "Initialize with README" anhaken (wir haben bereits eine README)
6. **Klicke auf "Create repository"**

### Option 2: Remote hinzufügen und pushen

Nach dem Erstellen des GitHub Repositories, führe diese Befehle aus:

```powershell
cd C:\Users\andis\source\repos\DashbODK

# Ersetze <YOUR_USERNAME> mit deinem GitHub Username
git remote add origin https://github.com/<YOUR_USERNAME>/DashbODK.git

# Branch umbenennen (falls nötig)
git branch -M main

# Push zum Remote Repository
git push -u origin main
```

### Option 3: Mit GitHub Desktop (GUI)

1. Öffne GitHub Desktop
2. Klicke auf "Add" ? "Add existing repository"
3. Wähle: `C:\Users\andis\source\repos\DashbODK`
4. Klicke auf "Publish repository"
5. Wähle Name und Visibility
6. Klicke auf "Publish repository"

---

## ?? Was wurde committed?

```
? .gitignore              (Build-Artefakte ausgeschlossen)
? README.md               (Projekt-Dokumentation)
? DashbODK.sln            (Solution-Datei)
? DashbODK/               (Haupt-Projekt)
    ??? App.xaml           (WPF Application)
    ??? MainWindow.xaml    (UI Layout)
    ??? Models/            (Datenmodelle)
    ?   ??? Asset.cs
    ?   ??? Biome.cs
    ??? ViewModels/        (MVVM Logic)
        ??? MainViewModel.cs
```

---

## ?? Alternative: GitLab oder andere Git-Services

Für GitLab, Bitbucket oder andere Services:

```powershell
git remote add origin <YOUR_REPO_URL>
git push -u origin master
```

---

**Hinweis**: Wenn du Hilfe beim Erstellen des GitHub Repositories benötigst, sag mir Bescheid!
