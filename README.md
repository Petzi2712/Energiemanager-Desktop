# SysDatIQ Energiemanager · 0.2.0

Entwicklungsstand für Windows 11 x64. **Nur synthetische Testdaten verwenden.** Keine Produktivfreigabe, Zertifizierung oder steuerliche Freigabe. Die [Auftragsfassung](docs/Auftrag.md) beschreibt das Ziel, die [Matrix](docs/Matrix.md) den bisherigen Umfang.

[Windows-Installer 0.2 herunterladen (MSI, x64, 63,46 MiB)](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/download-0.2/SysDatIQ-Setup-0.2-TEST-UNSIGNIERT.msi)

**Smart App Control kann dieses unsignierte Paket blockieren.** Das MSI hat keine bestätigte Herausgebersignatur. Windows-Schutz eingeschaltet lassen. Die Installation auf einem Gerät mit dieser Sperre ist weiterhin offen.

![Native WPF-Kundenakte mit synthetischen Testdaten unter Wine](docs/Windows-Desktop.png)

## Installation und erste Sitzung

1. In einem Windows-11-x64-Testprofil die laufende Anwendung schließen. Bestehende Testdaten vorher sichern. Das MSI per Doppelklick installieren, sofern die Sicherheitsrichtlinien es erlauben. Die Versionen 0.1 und 0.2 verwenden denselben Datenordner.
2. Über „SysDatIQ Energiemanager 0.2“ auf dem Desktop oder im Startmenü starten. Installationsziel ist %LOCALAPPDATA%\Programs\SysDatIQ-WPF. Die .NET-Laufzeit ist enthalten. WPF benötigt weder WebView2 noch einen Webserver.
3. Persönlichen Administrator mit mindestens zwölf Zeichen im Kennwort einrichten. Es gibt keinen Standardzugang und keine Passwortzurücksetzung.
4. Über Kundenverwaltung eine Firma mit eindeutiger Nummer anlegen. Die Erstaufnahme beginnt automatisch. Schritte bestätigen, fehlende Angaben später ergänzen. Beim Wechsel der Akte gehen unbestätigte Felder verloren. Bei erneuter Auswahl startet die Aufnahme beim ersten Abschnitt ohne Datensatz. Das Zeitbudget läuft ab Kundenanlage einschließlich Unterbrechungen.
5. Unter Anlagenkataster nur elektrische Endverbraucher erfassen. Keine übergeordneten Summen als zusätzliche Verbraucher anlegen. Eine dokumentierte Jahresmenge ersetzt die Schätzung. Das Diagramm umfasst bekannte Werte der gesamten Akte. Fehlende Werte bleiben unbekannt.
6. Messstellen je Standort anlegen. Unterzähler erfordern übereinstimmendes Medium und Einheit. Für Dateneingang das Datum einschließlich UTC-Versatz verwenden. CSV benötigt UTF-8 und die Kopfzeile `Messstelle;Zeitpunkt;Stand`. Beispiel für die interne Messstellen-ID 7 ist `7;2026-01-01T10:00+01:00;30,5`. Bis zu 1000 Zeilen je Datei. Ein Fehler oder Duplikat verwirft den gesamten Import. Verbrauch gilt zwischen erster und letzter Ablesung eines unveränderten Geräts. Kein Jahreswert ohne entsprechende Zeitgrenzen.
7. Belege als PDF, PNG oder JPEG bis 20 MiB hinzufügen. Optional in KI-Assistent ein bereits installiertes lokales Ollama-Modell auswählen, indem man seinen Namen eingibt. Ollama muss lokal auf Port 11434 laufen. Cloudfunktionen im Dienst deaktivieren. Die App sendet Notizen, Abschluss, Messstellen und Anlagen an diesen Dienst. Modellantworten sind ungeprüfte Entwürfe. Keine automatische Übernahme.
8. Maßnahmen einzeln kalkulieren. Basis mal Prozentanteil ergibt die jährliche Einsparung. Deren Geldwert abzüglich Zusatzkosten ergibt den jährlichen Rückfluss. Nettoinvestition ist Investition abzüglich Förderung. Kapitalwert diskontiert konstante Rückflüsse zum Jahresende, ohne Restwert. Bei nicht positivem Rückfluss entfällt die Amortisationsangabe. Szenarien können sich überschneiden.
9. Unter Berichte eine Version aus dem aktuellen Ereignisstand anlegen. Über die Druckansicht ist unter Windows eine PDF-Ausgabe mit passendem Drucker vorgesehen. Kaufmännisch unterstützt ein Einpositionsangebot, eine daraus erzeugte Testrechnung und Teilzahlungen. Keine echten Rechnungen stellen.
10. Unter Administration manuell auf einen neuen Dateinamen sichern. Kennwort separat verwahren. Abmelden und am Anmeldebildschirm die Sicherung in eine neue Datenbank wiederherstellen. Der aktive Bestand bleibt unverändert. Zur Aktivierung ausschließlich im isolierten Testprofil bei geschlossener Anwendung den gesamten Datenordner sichern, danach die geprüfte Kopie in einem neuen Datenordner als energie.db bereitstellen. Mit dem Zugang aus der Sicherung anmelden und Belege prüfen.

## Paketprüfung

In PowerShell im Downloadordner ausführen.

```powershell
Get-FileHash .\SysDatIQ-Setup-0.2-TEST-UNSIGNIERT.msi -Algorithm SHA256
Get-AuthenticodeSignature .\SysDatIQ-Setup-0.2-TEST-UNSIGNIERT.msi
```

Der SHA-256-Wert der veröffentlichten Datei ist `b3937c1745175339e3c18b997439995ed3008db34e8eaa2fe6a8583f65ed2ee0`. Die Prüfsumme bestätigt die Übereinstimmung mit dem getesteten Paket. Sie ersetzt keine Signatur. Bei abweichendem Hash oder Sicherheitsblockade die Datei nicht ausführen.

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

Lokale Datenbank und temporäre Daten sind nicht separat verschlüsselt. Windows-Zugriffsrechte sind wesentlich. PBKDF2-SHA256 mit 600000 Iterationen und zufälligem Salz für Kennwörter. Ein Administrator hat Zugriff auf alle Akten. Die Anwendungslogik prüft Kundenreferenzen, bietet aber noch keine Rollen oder manipulationssichere Historie. Dateisignaturen ersetzen keine Schadsoftwareprüfung. Datensätze sind weitgehend nur ergänzbar. Änderungen, Archivierung, Nutzerverwaltung, Übernahme von 0.8, Updates, Gerätewechsel, Überläufe, Zeitreihenanalyse, Excel, E-Mail, REST, Cloud-KI, E-Rechnung und erweiterte Berichte sind offen oder unvollständig. Fuhrpark, Verträge und Aufgaben haben einfache Erfassungsmasken. Die UI hat noch keine vollständigen Eingabehilfen oder dynamischen Branchenpfade.

## Entwicklung und Prüfnachweis

Im Repository unter Debian 13 x64 mit Python 3 und Bash ausführen.

```bash
bash cloud.sh
source cloud.sh
dotnet build
dotnet run --no-build --project Tests
python package.py --unsigned-test --msi
python Tests/installer.py SysDatIQ-Setup-0.2-TEST-UNSIGNIERT.msi
```

Die Cloud-Vorbereitung ist für /workspace vorgesehen. Das MSI wird über wixl gebaut. Ohne --msi erzeugt das Skript einen separaten NSIS-Installer. Die Signaturanleitung oben beschreibt den Windows-Build mit NSIS.

Build und 27 Fach- und Datenbankprüfungen liefen erfolgreich. Die Prüfung des MSI umfasste 405 Dateien, die x64-Zielarchitektur, beide Verknüpfungen, die WPF-Laufzeit sowie SQLite. Die Anwendung enthält keine WebView und keine vorbefüllte Datenbank.

Unter Wine 10 wurde der native Ablauf mit synthetischen Daten geprüft. Konto, Kunde, Standort, Gebäude, Messstelle und Anlage wurden angelegt. Zwei Verbraucher mit je 3 kW, 1.000 Stunden und 50 % Last ergaben 3.000 kWh. Die installierte Fassung öffnete die bestehende Akte und legte eine verschlüsselte Tagessicherung an. Alle 17 Bereiche ließen sich aufrufen. Deinstallation und Neuinstallation ließen die Datenbank vor dem nächsten Programmstart bytegleich. Bei fehlender Unterstützung der direkten PBKDF2-Funktion verwendet die Windows-Fassung dieselben Parameter über die instanzbasierte .NET-API. Zwei Vergleichstests prüfen die Schlüsselgleichheit.

Abnahme auf Windows 11, Signatur, Smart App Control, Druck, Update und lokales Ollama bleiben offen. Die Wine-Prüfung ersetzt diese Tests nicht.

## Architektur und Lizenzen

Erster eigenständiger Stand nach funktionaler Sichtung von Petzi2712/Energiemanager 0.8. Native WPF-Steuerelemente rufen die lokale C#-Fachlogik direkt auf. Kein eingehender Netzwerkport. Core kapselt Berechnungen und parametrisierte SQLite-Befehle. Der direkte SQLite-Treiber erleichtert den transaktionalen Ereignisspeicher. Eine typisierte Persistenzschicht mit Migrationen über Schemaversion 1 hinaus bleibt offen. Berichtsversionen referenzieren einen Ereignisstand, das Layout ist nicht eingefroren.

.NET/WPF und Microsoft.Data.Sqlite unter MIT, SQLitePCLRaw unter Apache-2.0, SQLite gemeinfrei. NSIS mit eigener Lizenz für die Buildwerkzeuge. NuGet meldete bei der Prüfung einschließlich transitiver Pakete keine bekannten Schwachstellen. Vollständige Lizenz- und Sicherheitsprüfung vor Weitergabe ausstehend.

Der frühere Browserprototyp ist separat im Verzeichnis Browser archiviert. Er ist kein Bestandteil des MSI.
