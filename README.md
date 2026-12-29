# LUMEN

M0 läuft. Die Unity-Projektdateien fehlen noch. Der erste spielbare Prototyp gehört zu M1.

- [Spielregeln](LUMEN_Game_Design_Document.md) · [Technik](LUMEN_Technik_und_Entwicklungsplan.md) · [Projektregeln](AGENTS.md)
- [Backlog und Abnahme](docs/Backlog.md) · [Prüfbericht](docs/test-reports/M0.md)
- Entscheidungen zu [Simulation](docs/decisions/001-Simulation.md), [Speicherung](docs/decisions/002-Persistence.md), [Netzwerk](docs/decisions/003-Network.md) und [Spieldaten](docs/decisions/004-Content.md)

## Prüfung unter Windows

Im Projektverzeichnis in PowerShell ausführen.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1
```

Der Standardlauf prüft Dokumente, README-Links und Git-Regeln. Mit zusätzlichem Parameter `-RequireUnity` müssen auch Editor, mobile Module und Projektdateien vorhanden sein. Bei abweichendem Installationsort `-EditorPath 'D:\Unity\Editor\Unity.exe'` ergänzen. Der Test startet keinen Editor. Exitcode 1 bedeutet fehlende Voraussetzungen oder fehlerhafte Dateien.

## Unity einrichten

1. [Unity Hub](https://unity.com/download) installieren und die lokale Lizenz aktivieren. Als Basis ist [Unity 6.3 LTS](https://unity.com/releases/unity-6/support) vorgesehen. Im Hub unter Installs die neueste stabile Korrekturversion der Reihe 6000.3 auswählen.
2. [Android Build Support mit SDK & NDK Tools und OpenJDK](https://docs.unity3d.com/6000.3/Documentation/Manual/android-sdksetup.html) sowie [iOS Build Support](https://docs.unity3d.com/6000.3/Documentation/Manual/ios-environment-setup.html) hinzufügen. Für einen lokalen iOS-Gerätebuild später Mac, Xcode und Signierung einplanen.
3. Im Hub unter Projects → New project die leere Vorlage [Universal 3D](https://docs.unity3d.com/6000.3/Documentation/Manual/urp/creating-a-new-project-with-urp.html) wählen. Als temporären Projektordner einen neuen Ordner LumenSeed neben Lumen verwenden. Keine Cloud-Verknüpfung einrichten.
4. Nach erfolgreichem Import Editor schließen. Nur Assets, Packages und ProjectSettings ins Repository kopieren, sofern alle drei Ziele noch fehlen. Bei bestehenden Zielen zuerst Unterschiede prüfen. Im Hub den Repository-Ordner als lokales Projekt hinzufügen und mit demselben Editor öffnen.
5. Sichtbare Meta-Dateien, Textserialisierung, URP-Zuordnung und Querformat für beide mobilen Ziele prüfen. [URP ist an den Editor gekoppelt](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.render-pipelines.universal.html). Tatsächliche Versionen aus ProjectVersion.txt, manifest.json und packages-lock.json dokumentieren. Alle drei Dateien und Asset-Metadaten gehören in Git.
6. Prüfung mit -RequireUnity wiederholen. Editor-Konsole, Paketauflösung und Plattformauswahl separat prüfen und im Bericht ergänzen. Vor M1 Freigabe einholen.
