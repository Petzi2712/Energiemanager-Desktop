# SysDatIQ Energiemanager · 0.1.0

Entwicklungsstand für Windows 11 x64. **Nur synthetische Testdaten verwenden.** Keine Produktivfreigabe, Zertifizierung oder steuerliche Freigabe. Die [Auftragsfassung](docs/Auftrag.md) beschreibt das Ziel, die [Matrix](docs/Matrix.md) den bisherigen Umfang.

## Installation und erste Sitzung

1. Einen isolierten Windows-11-Testbenutzer mit Microsoft Edge WebView2 Evergreen Runtime verwenden. SysDatIQ-Setup-0.1.exe ist ein unsignierter NSIS-Installer. Hash vor dem Start mit der mitgelieferten Prüfsumme vergleichen. Windows-Sicherheitsrichtlinien beachten. Laufende Version vorher schließen. Keine Installation über produktive Daten.
2. Über die Desktop-Verknüpfung starten. Der Installer verwendet das Benutzerverzeichnis unter %LOCALAPPDATA%\Programs\SysDatIQ. Die .NET-Laufzeit ist enthalten. Docker und ein eigener Webserver entfallen.
3. Persönlichen Administrator mit mindestens zwölf Zeichen im Kennwort einrichten. Es gibt keinen Standardzugang und keine Passwortzurücksetzung.
4. Über Kundenverwaltung eine Firma mit eindeutiger Nummer anlegen. Die Erstaufnahme beginnt automatisch. Schritte bestätigen, fehlende Angaben später ergänzen. Beim Wechsel der Akte gehen unbestätigte Felder verloren. Bei erneuter Auswahl startet die Aufnahme beim ersten Abschnitt ohne Datensatz. Das Zeitbudget läuft ab Kundenanlage einschließlich Unterbrechungen.
5. Unter Anlagenkataster nur elektrische Endverbraucher erfassen. Keine übergeordneten Summen als zusätzliche Verbraucher anlegen. Eine dokumentierte Jahresmenge ersetzt die Schätzung. Das Diagramm umfasst bekannte Werte der gesamten Akte. Fehlende Werte bleiben unbekannt.
6. Messstellen je Standort anlegen. Unterzähler erfordern übereinstimmendes Medium und Einheit. Für Dateneingang das Datum einschließlich UTC-Versatz verwenden. CSV benötigt UTF-8 und die Kopfzeile `Messstelle;Zeitpunkt;Stand`. Beispiel für die interne Messstellen-ID 7 ist `7;2026-01-01T10:00+01:00;30,5`. Bis zu 1000 Zeilen je Datei. Ein Fehler oder Duplikat verwirft den gesamten Import. Verbrauch gilt zwischen erster und letzter Ablesung eines unveränderten Geräts. Kein Jahreswert ohne entsprechende Zeitgrenzen.
7. Belege als PDF, PNG oder JPEG bis 20 MiB hinzufügen. Optional in KI-Assistent ein bereits installiertes lokales Ollama-Modell auswählen, indem man seinen Namen eingibt. Ollama muss lokal auf Port 11434 laufen. Cloudfunktionen im Dienst deaktivieren. Die App sendet Notizen, Abschluss, Messstellen und Anlagen an diesen Dienst. Modellantworten sind ungeprüfte Entwürfe. Keine automatische Übernahme.
8. Maßnahmen einzeln kalkulieren. Basis mal Prozentanteil ergibt die jährliche Einsparung. Deren Geldwert abzüglich Zusatzkosten ergibt den jährlichen Rückfluss. Nettoinvestition ist Investition abzüglich Förderung. Kapitalwert diskontiert konstante Rückflüsse zum Jahresende, ohne Restwert. Bei nicht positivem Rückfluss entfällt die Amortisationsangabe. Szenarien können sich überschneiden.
9. Unter Berichte eine Version aus dem aktuellen Ereignisstand anlegen. Über die Druckansicht ist unter Windows eine PDF-Ausgabe mit passendem Drucker vorgesehen. Kaufmännisch unterstützt ein Einpositionsangebot, eine daraus erzeugte Testrechnung und Teilzahlungen. Keine echten Rechnungen stellen.
10. Unter Administration manuell auf einen neuen Dateinamen sichern. Kennwort separat verwahren. Abmelden und am Anmeldebildschirm die Sicherung in eine neue Datenbank wiederherstellen. Der aktive Bestand bleibt unverändert. Zur Aktivierung ausschließlich im isolierten Testprofil bei geschlossener Anwendung den gesamten Datenordner sichern, danach die geprüfte Kopie in einem neuen Datenordner als energie.db bereitstellen. Mit dem Zugang aus der Sicherung anmelden und Belege prüfen.

## SmartScreen und digitale Signaturen

Beim bisherigen [Download 0.1](https://github.com/Petzi2712/Energiemanager-Desktop/tree/download-0.1) ist der Herausgeber mangels Authenticode-Signatur nicht verifiziert. Die Meldung „Der Computer wurde durch Windows geschützt“ kann bereits vor dem Start des Setups erscheinen. Die Datei ist damit noch nicht auf diesem Rechner installiert. Windows-Sicherheit aktiviert lassen. Bei einer Bedrohungsmeldung, einer abweichenden Prüfsumme oder einer Richtliniensperre die Datei nicht ausführen.

Für die ursprüngliche entpackte Datei im jeweiligen Verzeichnis in PowerShell prüfen:

```powershell
Get-FileHash .\SysDatIQ-Setup-0.1.exe -Algorithm SHA256
Get-AuthenticodeSignature .\SysDatIQ-Setup-0.1.exe
```

Ursprünglicher SHA-256-Wert: `61af511daf33c3ec335aa161b7b1fffd346d070f20c36633d5840a1a455b90fb`. Die Prüfsumme bestätigt die Übereinstimmung mit dem Build. Sie belegt weder Herausgeber noch Sicherheit.

### Signierter Build für Herausgeber

Voraussetzungen sind ein öffentlich vertrauenswürdiges Code-Signing-Zertifikat mit zugreifbarem privatem Schlüssel im persönlichen Windows-Zertifikatsspeicher (z. B. über ein Hardwaretoken) und Microsoft SignTool aus dem Windows SDK im Suchpfad. Keine Schlüsseldateien in das Projekt kopieren. Das lokale HTTPS-Entwicklungszertifikat ist ungeeignet.

```powershell
Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Select-Object Subject, Thumbprint, NotAfter
python package.py --sign-cert <Fingerabdruck>
```

Den Platzhalter inklusive spitzer Klammern durch den angezeigten Fingerabdruck ersetzen. Der SHA-1-Fingerabdruck dient der Zertifikatauswahl. Signaturen und RFC-3161-Zeitstempel nutzen SHA-256. Der Build signiert die eigenen Anwendungsdateien, das Deinstallationsprogramm und zuletzt das fertige Setup. Jede Signatur wird per SignTool geprüft. Bei einem Fehler keine alten Ausgaben verteilen. In einem separaten Windows-Testprofil den Herausgeber, die Zertifikatskette und den Programmstart prüfen. Auch signierte Programme können anfangs eine [SmartScreen-Reputationswarnung](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation) auslösen.

## Betrieb und Grenzen

SQLite liegt in %LOCALAPPDATA%\SysDatIQ\energie.db und enthält auch Dokumente. Die erste reguläre Anmeldung eines Tages erzeugt eine AES-256-GCM-Kopie unter Sicherungen mit dem Anmeldekennwort. Das ist keine externe Sicherung. Einmalige Einrichtung, durchgehender Betrieb und Zeiten ohne Anmeldung lösen keine Sicherung aus. Keine automatische Löschung. Sicherung und Wiederherstellung benötigen Speicher für den gesamten Bestand. Die Deinstallation über Windows lässt den Datenordner bestehen.

Lokale Datenbank, temporäre Daten und WebView-Profil sind nicht separat verschlüsselt. Windows-Zugriffsrechte sind wesentlich. PBKDF2-SHA256 mit 600000 Iterationen und zufälligem Salz für Kennwörter. Ein Administrator hat Zugriff auf alle Akten. Die Anwendungslogik prüft Kundenreferenzen, bietet aber noch keine Rollen oder manipulationssichere Historie. Dateisignaturen ersetzen keine Schadsoftwareprüfung. Datensätze sind weitgehend nur ergänzbar. Änderungen, Archivierung, Nutzerverwaltung, Übernahme von 0.8, Updates, Gerätewechsel, Überläufe, Zeitreihenanalyse, Excel, E-Mail, REST, Cloud-KI, E-Rechnung und erweiterte Berichte sind offen oder unvollständig. Fuhrpark, Verträge und Aufgaben haben einfache Erfassungsmasken. Die UI hat noch keine vollständigen Eingabehilfen oder dynamischen Branchenpfade.

## Entwicklung und Prüfnachweis

Im Repository unter Debian 13 x64 mit Python 3, Chromium und Playwright ausführen.

```bash
bash cloud.sh
source cloud.sh
dotnet build
dotnet run --no-build --project Tests
python Tests/ui.py
python package.py --unsigned-test
/workspace/scratch/installer/usr/lib/7zip/7z t SysDatIQ-Setup-0.1-TEST-UNSIGNIERT.exe
```

Der Installer entsteht in einem neuen temporären Verzeichnis. Auf Windows reichen für die Paketierung .NET 10 SDK, Python und NSIS 3 im Suchpfad. Die Cloud-Vorbereitung ist für /workspace vorgesehen.

In dieser Instanz erfolgreich durchgeführt wurden Build, 25 Fach- und Integrationstests, Chromium-Test mit C#-Testbrücke und temporärer SQLite-Datenbank sowie Paketbau. Der UI-Test durchläuft die Erfassung bis zum Zahlungsausgleich und prüft die Seitenbreite aller Bereiche bei 1366 × 768, 1920 × 1080 und 2560 × 1440. Der Installer wurde als NSIS-Archiv geprüft. SysDatIQ.exe, SysDatIQ.dll, Core.dll, WebView2Loader.dll und e_sqlite3.dll stimmten nach Extraktion bytegenau überein.

Ausstehend bleiben insbesondere Windows-Neuinstallation, tatsächlicher WPF-Start, native Dateidialoge, Druck, Update, Deinstallation und die Prüfung mit lokalem Ollama. Auf einem sauberen Windows-System vor und nach dem Update Anmeldung, Offlineerfassung, Wiederanlauf, Druckbild, Kennwörter, Zahlungen und wiederhergestellte Anlagen mit der Ausgangsakte vergleichen. Keine Freigabe vor Abschluss von Abschnitt 31.

## Architektur und Lizenzen

Erster eigenständiger Stand nach funktionaler Sichtung von Petzi2712/Energiemanager 0.8. Die eingebettete deutsche HTML-Oberfläche spricht über WebView2 mit WPF. Kein eingehender Netzwerkport. Core kapselt Berechnungen und parametrisierte SQLite-Befehle. Der direkte SQLite-Treiber erleichtert den transaktionalen Ereignisspeicher. Eine typisierte Persistenzschicht mit Migrationen über Schemaversion 1 hinaus bleibt offen. Berichtsversionen referenzieren einen Ereignisstand, das Layout ist nicht eingefroren.

.NET/WPF und Microsoft.Data.Sqlite unter MIT, SQLitePCLRaw unter Apache-2.0, SQLite gemeinfrei. WebView2 SDK mit Microsoft-Lizenz und Hinweisen im Paket. NSIS mit eigener Lizenz für die Buildwerkzeuge. NuGet meldete bei der Prüfung einschließlich transitiver Pakete keine bekannten Schwachstellen. Vollständige Lizenz- und Sicherheitsprüfung vor Weitergabe ausstehend.

## Testen im Browser bei blockiertem Windows-Setup

[Offline-Browsertest herunterladen](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/main/Browser/SysDatIQ-Browsertest.zip). Das ZIP enthält eine HTML-Datei und Hinweise. Entpacken und SysDatIQ-Test.html im normalen Edge- oder Chrome-Profil öffnen. Die HTML-Datei enthält keine EXE und benötigt keinen Server. Nur Testdaten verwenden.

Der gemeldete Dialog stammt von Smart App Control. Dieser Windows-Schutz kann eine Anwendung mit unbekanntem Herausgeber vollständig sperren. Die vorherige Einordnung als SmartScreen-Warnung war für diesen Fall falsch. Windows-Schutz aktiviert lassen. Die Browserfassung ist ein eigenständiger Test der Eingabeabläufe und hebt die Sperre des Desktop-Installers nicht auf.

Die Browserfassung nutzt die Desktopansichten mit einem getrennten JavaScript-Datenmodell. Sie speichert im Browserprofil unter dem jeweiligen Dateipfad mit AES-GCM und PBKDF2. Änderungen aus gleichzeitig geöffneten Tabs vermeiden. Vor dem Verschieben oder Löschen von Browserdaten unter Administration sichern. Wiederhergestellte Daten sind temporär. Abweichungen zur Desktopfassung sind insbesondere JavaScript-Zahlen statt Dezimalarithmetik, ein begrenzter Browserspeicher und fehlende KI- und Dokumentenanbindung. Keine Übernahme in die Desktopdatenbank.

Bauen und testen mit Python, Playwright und Chromium im Repository:

```bash
python Browser/build.py
python Tests/ui.py --browser
```

Der Test liest das ZIP und beantwortet die lokale Testadresse direkt aus dem Archiv. Mit zusätzlichem Parameter --file lässt sich auch der Direktaufruf in Browserumgebungen testen, die lokale Dateien zulassen.
