# PC-Plan · Vorprüfung am 30.12.2026

Geprüft wurde die lokale Grundlage für den [Windows-Entwicklungsplan](../../LUMEN_Technik_und_Entwicklungsplan.md). Ausgangspunkt ist der vorhandene Prototyp mit dem abgenommenen M6 und einem angehaltenen M7-Versuch.

## Reproduktion im Projektverzeichnis

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity -IncludeAndroid
git diff --check
```

| Prüfung | Ergebnis |
|---|---|
| Projektbasis | Git-Regeln, Projektdateien und lokale README-Verweise geprüft. |
| Pakete | URP 17.7.0 und Input System 6.7.0 in Manifest und Paketauflösung übereinstimmend. |
| Standalone-Profil | Index 1 wählt PC. Die Verweise auf PC_RPAsset und dessen Standardrenderer PC_Renderer stimmen mit den Asset-IDs überein. |
| Windows-Dateien | Unity 6000.7.1f1 entspricht der Projektversion. WindowsStandalone-Erweiterung, WindowsPlayer.exe und UnityPlayer.dll für x64 Mono vorhanden. |
| Bisheriges Android-Ziel | Die optionale Dateiprüfung für Mobilprofil, Erweiterung, SDK, NDK und JDK ist bestanden. |
| Dokumente | 79 lokale Verweise in neun Markdown-Dateien geprüft, Tabellenspalten einheitlich, D01 bis D19 jeweils genau einmal im Entscheidungsregister. |

Alle drei Varianten von `Check-M0.ps1` und `git diff --check` endeten mit Exitcode 0. Die erweiterte Prüfung der Dokumente lief separat in PowerShell. Der Standardlauf des Skripts prüft die 32 lokalen Verweise im README.

## Grenzen

Das laufende Spiel wurde in dieser Etappe nicht geändert. Die Prüfung wertet Dateien aus. Sie schaltet das aktive Editorziel nicht um. Kein Windows-Build, kein neuer Unity-Spieltest, keine Leistungsmessung, kein iOS-Test und kein Store-Zugriff. Das frühere lokale M7-Protokoll verzeichnet bestandene Domänen-, Regressions- und Kameratests für den damaligen Prototyp. Die PC-Abnahme steht aus.

Der erste vorgeschlagene Spieltest ist [PC-1](../Backlog.md). Er vergleicht eigene und delegierte Holzlieferungen unter denselben Bedingungen.
