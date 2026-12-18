# SysDatIQ Energiemanager · 0.3.1 (Entwicklungsstand)

Entwicklungsstand für Windows 11 x64. **Nur synthetische Testdaten verwenden.** Keine Produktivfreigabe, Zertifizierung oder steuerliche Freigabe. Die [Auftragsfassung](docs/Auftrag.md) beschreibt das Ziel, die [Matrix](docs/Matrix.md) den bisherigen Umfang.

## Lokale Installation unter Windows

**Bekannte Startsperre unter Windows 11 Home.** Smart App Control hat das unsignierte Setup 0.3.1 vor der Installation blockiert. Der erfolgreiche Test unter Windows Server 2025 belegt keine Freigabe auf diesem System. Bei dieser Meldung die Schutzfunktionen eingeschaltet lassen. Derselbe Download behebt die Sperre nicht.

[Windows-Setup 0.3.1 x64 herunterladen](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/e2c51ae0255247870e472cb4dec6cfe5a46cb958/SysDatIQ-Lokaltest-0.3.1-x64-Setup-TEST-UNSIGNIERT.exe) · [SHA-256](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/e2c51ae0255247870e472cb4dec6cfe5a46cb958/SysDatIQ-Lokaltest-0.3.1-x64-Setup-TEST-UNSIGNIERT.exe.sha256)

Diesen unsignierten NSIS-Assistenten für den lokalen Test ohne Store verwenden. Im Startmenü **SysDatIQ Lokaltest** öffnen. Das Setup installiert unter `%LOCALAPPDATA%\Programs\SysDatIQ-Lokaltest`. Es ersetzt die frühere MSI-Fassung nicht. Ein neues Testkonto einrichten und für Diagramme die Beispielakte auswählen. Die Testdaten unter `%LOCALAPPDATA%\SysDatIQ-Lokaltest` bleiben beim Entfernen erhalten. Dieser Testkanal hat keine automatische Aktualisierung.

[Windows-Prüflauf](https://github.com/Petzi2712/Energiemanager-Desktop/actions/runs/50242837573) auf Windows Server 2025 mit 46 Prüfungen, automatischer Installation, Start des Hauptfensters, Verknüpfungen und Deinstallation. Die EXE und ihre Prüfsummendatei wurden nach dem Download byteweise mit dem Windows-Build verglichen. Reproduzierbarer Ablauf mit `python package.py --local-test --unsigned-test` und der Workflowdatei `.github/workflows/windows-test.yml`.

Microsoft bietet eine [Dateiprüfung für Smart App Control](https://www.microsoft.com/en-us/wdsi/filesubmission) an. Bei Bedarf genau die in der Meldung genannte Programmdatei wählen. Keine Kundendaten, Datenbanken oder Sicherungen hochladen. Eine Prüfung ist keine Signierung und garantiert keine Freigabe.

## Optionaler Test in einer Windows-Sandbox

[Offline-Testpaket 0.3.1 für Windows x64 herunterladen](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/358bb5789bcb573e9d1cecbffcaa5b412c425995/SysDatIQ-Test.zip) · [Anleitung](LocalTest/Anleitung.txt) · [Bildschirmfoto mit Testdaten](docs/Windows-Lokaltest.png)

Das unsignierte ZIP ist für eine isolierte Windows-Testumgebung vorgesehen. Für die mitgelieferte Sandbox-Konfiguration genau nach `C:\SysDatIQ-Test` entpacken und `SysDatIQ-Test.wsb` öffnen. Die Windows-Sandbox benötigt eine unterstützte Windows-Edition und Virtualisierung. Das Profil gibt nur den Programmordner schreibgeschützt frei und deaktiviert Netzwerk und Zwischenablage. Alle Eingaben in der Sandbox gehen beim Schließen verloren. Die Sicherheitsfunktionen des Hauptsystems bleiben eingeschaltet.

Die Testfassung verwendet einen eigenen Datenordner. Beim Einrichten lässt sich eine synthetische Kundenakte mit 29 Ablesungen erzeugen. Das reguläre MSI und der Store-Build enthalten diese Beispielroutine nicht. Die Anwendung wurde unter Wine mit den Testdaten gestartet. Die Ausführung der Sandbox-Konfiguration unter Windows steht aus.

Für einen eigenen Build nach der Cloud-Vorbereitung `python LocalTest/build.py` ausführen. Der Testlauf enthält keine Datenbank oder Zugangsdaten und verwendet keinen GitHub-Updateclient.

**Windows 11 mit Smart App Control**

Der [MSIX-Build für den Microsoft Store](Store/README.md) ist vorbereitet und mit einer Testidentität geprüft. Die Herausgeberprüfung und die Store-Zertifizierung stehen aus. Der folgende MSI-Download bleibt unsigniert.

[Windows-Installer 0.3 herunterladen (MSI, x64, 64,08 MiB)](https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/cd76439bf03d18c55c826a4ec89695100c83f2e0/SysDatIQ-Setup-0.3-TEST-UNSIGNIERT.msi)

**Bei aktiver Blockierung durch Smart App Control dieses Testpaket nicht erneut installieren.** Windows kann nach erfolgreicher Installation das Laden von SysDatIQ.dll verhindern. Die Versionen 0.2 und 0.3 enthalten sieben Dateien ohne eingebettete Authenticode-Signatur. Die Signatur des Installers allein reicht für diese Dateien nicht aus. Ein vertrauenswürdig signierter Download steht noch aus.

![Native WPF-Kundenakte mit synthetischen Testdaten unter Wine](docs/Windows-Desktop.png)

[Kostenansicht](docs/Windows-Kosten.png) · [Softwareupdates](docs/Windows-Updates.png)

## Energieanalyse

Die Kundenakte öffnet die Analyse der ausgewählten Messstelle. Die Filter umfassen 7, 30, 90 oder 365 Tage oder alle bisherigen Ablesungen. Nur vollständige Intervalle zählen. Die Kennzahlen und die Tabelle berücksichtigen den gesamten gewählten Zeitraum, das Diagramm zeigt bis zu 40 letzte Werte. Der theoretische Jahresbedarf aller Anlagen steht separat.

Unter Energiekosten einen Arbeitspreis je Zählereinheit mit Gültigkeitsbeginn erfassen. Bei Preiswechseln ist eine Ablesung zum Wechselzeitpunkt nötig. Bei fehlender Preisabdeckung bleibt die Gesamtsumme leer. Die Verbrauchskosten enthalten keinen Grundpreis.

## Updates über GitHub

Die Version 0.2 hat keine automatische Suche. Einmalig das neuere MSI installieren. Ab 0.3 sucht die App nach der ersten Anmeldung pro Start auf GitHub. Unter **Einstellungen → Softwareupdates** lässt sich die Suche abschalten oder manuell starten. Die Anfrage enthält keine Akten oder Zugangsdaten. GitHub sieht die IP-Adresse. Offline bleibt die Anwendung nutzbar.

Nach Bestätigung lädt die App das vollständige MSI aus einem festen Commit dieses Repositorys. Sie prüft Größe, SHA-256, Windows-Vertrauenskette, UpgradeCode und Produktversion. Windows Installer übernimmt das Upgrade ohne vorherige manuelle Deinstallation. Vor dem Update Daten sichern. Der Kanal enthält derzeit keine signierte Freigabe. Unsignierte Testpakete werden nicht als Updates angeboten.

Für Herausgeber mit SignTool, Zertifikat und wixl unter Windows das Paket mit `python package.py --msi --sign-cert <Fingerabdruck>` erstellen. Die MSI-Version wird aus Desktop.csproj übernommen. Bei einer neuen Version auch app.manifest aktualisieren. Das signierte MSI unter seinem unveränderten Dateinamen im Stamm eines separaten Download-Commits veröffentlichen. Mit `python updates/prepare.py <Commit-ID>` die Signatur und den GitHub-Download prüfen. Erst nach Windows-Abnahme die erzeugte Datei `updates/stable.json` auf main veröffentlichen. Schreibzugriff auf main schützen, da GitHub die verbindliche Paketprüfsumme liefert.

## Installation und erste Sitzung

1. In einem Windows-11-x64-Testprofil die laufende Anwendung schließen. Bestehende Testdaten vorher sichern. Das MSI per Doppelklick installieren, sofern die Sicherheitsrichtlinien es erlauben. Die Versionen 0.1, 0.2 und 0.3 verwenden denselben Datenordner.
2. Über „SysDatIQ Energiemanager 0.3“ auf dem Desktop oder im Startmenü starten. Installationsziel ist %LOCALAPPDATA%\Programs\SysDatIQ-WPF. Die .NET-Laufzeit ist enthalten. WPF benötigt weder WebView2 noch einen Webserver.
3. Persönlichen Administrator mit mindestens zwölf Zeichen im Kennwort einrichten. Es gibt keinen Standardzugang und keine Passwortzurücksetzung.
4. Über Kundenverwaltung eine Firma mit eindeutiger Nummer anlegen. Die Erstaufnahme beginnt automatisch. Schritte bestätigen, fehlende Angaben später ergänzen. Beim Wechsel der Akte gehen unbestätigte Felder verloren. Bei erneuter Auswahl startet die Aufnahme beim ersten Abschnitt ohne Datensatz. Das Zeitbudget läuft ab Kundenanlage einschließlich Unterbrechungen.
5. Unter Anlagenkataster nur elektrische Endverbraucher erfassen. Keine übergeordneten Summen als zusätzliche Verbraucher anlegen. Eine dokumentierte Jahresmenge ersetzt die Schätzung. Das Diagramm umfasst bekannte Werte der gesamten Akte. Fehlende Werte bleiben unbekannt.
6. Messstellen je Standort anlegen. Unterzähler erfordern übereinstimmendes Medium und Einheit. Für Dateneingang das Datum einschließlich UTC-Versatz verwenden. CSV benötigt UTF-8 und die Kopfzeile `Messstelle;Zeitpunkt;Stand`. Beispiel für die interne Messstellen-ID 7 ist `7;2026-01-01T10:00+01:00;30,5`. Bis zu 1000 Zeilen je Datei. Ein Fehler oder Duplikat verwirft den gesamten Import. Verbrauch gilt zwischen erster und letzter Ablesung eines unveränderten Geräts. Kein Jahreswert ohne entsprechende Zeitgrenzen.
7. Belege als PDF, PNG oder JPEG bis 20 MiB hinzufügen. Optional in KI-Assistent ein bereits installiertes lokales Ollama-Modell auswählen, indem man seinen Namen eingibt. Ollama muss lokal auf Port 11434 laufen. Cloudfunktionen im Dienst deaktivieren. Die App sendet Notizen, Abschluss, Messstellen und Anlagen an diesen Dienst. Modellantworten sind ungeprüfte Entwürfe. Keine automatische Übernahme.
8. Maßnahmen einzeln kalkulieren. Basis mal Prozentanteil ergibt die jährliche Einsparung. Deren Geldwert abzüglich Zusatzkosten ergibt den jährlichen Rückfluss. Nettoinvestition ist Investition abzüglich Förderung. Kapitalwert diskontiert konstante Rückflüsse zum Jahresende, ohne Restwert. Bei nicht positivem Rückfluss entfällt die Amortisationsangabe. Szenarien können sich überschneiden.
9. Unter Berichte eine Version aus dem aktuellen Ereignisstand anlegen. Über die Druckansicht ist unter Windows eine PDF-Ausgabe mit passendem Drucker vorgesehen. Kaufmännisch unterstützt ein Einpositionsangebot, eine daraus erzeugte Testrechnung und Teilzahlungen. Keine echten Rechnungen stellen.
10. Unter Einstellungen manuell auf einen neuen Dateinamen sichern. Kennwort separat verwahren. Abmelden und am Anmeldebildschirm die Sicherung in eine neue Datenbank wiederherstellen. Der aktive Bestand bleibt unverändert. Zur Aktivierung ausschließlich im isolierten Testprofil bei geschlossener Anwendung den gesamten Datenordner sichern, danach die geprüfte Kopie in einem neuen Datenordner als energie.db bereitstellen. Mit dem Zugang aus der Sicherung anmelden und Belege prüfen.

## Paketprüfung

In PowerShell im Downloadordner ausführen.

```powershell
Get-FileHash .\SysDatIQ-Setup-0.3-TEST-UNSIGNIERT.msi -Algorithm SHA256
Get-AuthenticodeSignature .\SysDatIQ-Setup-0.3-TEST-UNSIGNIERT.msi
```

Der SHA-256-Wert der veröffentlichten Datei ist `d4a0fc4ce77879880ba12194497eb6b8ddf6909ff31d998638b1cbabeae38241`. Die Prüfsumme bestätigt die Übereinstimmung mit dem getesteten Paket. Sie ersetzt keine Signatur. Bei abweichendem Hash oder Sicherheitsblockade die Datei nicht ausführen.

### Signierter Build für Herausgeber

Voraussetzungen sind ein öffentlich vertrauenswürdiges Code-Signing-Zertifikat mit zugreifbarem privatem Schlüssel im persönlichen Windows-Zertifikatsspeicher (z. B. über ein Hardwaretoken) und Microsoft SignTool aus dem Windows SDK im Suchpfad. Keine Schlüsseldateien in das Projekt kopieren. Das lokale HTTPS-Entwicklungszertifikat ist ungeeignet.

```powershell
Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Select-Object Subject, Thumbprint, NotAfter
python package.py --sign-cert <Fingerabdruck>
```

Den Platzhalter inklusive spitzer Klammern durch den angezeigten Fingerabdruck ersetzen. Der SHA-1-Fingerabdruck dient der Zertifikatauswahl. Signaturen und RFC-3161-Zeitstempel nutzen SHA-256. Der Signierlauf ab 0.3.1 prüft die vier mitgelieferten SQLite-Bibliotheken gegen festgelegte SHA-256-Werte aus den verifizierten SQLitePCLRaw-Paketen 2.1.14. Bei einem Abhängigkeitswechsel die NuGet-Signaturen und die Herkunft der neuen Dateien vor Änderung der Prüfsummen kontrollieren. SignTool prüft die Herstellersignaturen der übrigen Abhängigkeiten. Der Build signiert und prüft SysDatIQ.exe, SysDatIQ.dll, Core.dll, die vier SQLite-Bibliotheken, bei NSIS das Deinstallationsprogramm und zuletzt das fertige Setup. Fehler stoppen den Build. Bei einem Fehler keine alten Ausgaben verteilen. In einem separaten Windows-Testprofil den Herausgeber, die Zertifikatskette und den Programmstart prüfen. Auch signierte Programme können anfangs eine [SmartScreen-Reputationswarnung](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation) auslösen.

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
python Tests/installer.py SysDatIQ-Setup-0.3.1-TEST-UNSIGNIERT.msi
python Tests/signing.py SysDatIQ-Setup-0.3.1-TEST-UNSIGNIERT.msi
```

Der Signiertest untersucht die Zertifikatstabellen im extrahierten MSI und simuliert die SignTool-Aufrufe einschließlich zweier Fehlerfälle. Er erzeugt keine vertrauenswürdige Signatur und belegt keine Freigabe auf Windows.

Die Cloud-Vorbereitung ist für /workspace vorgesehen. Das MSI wird über wixl gebaut. Ohne --msi erzeugt das Skript einen separaten NSIS-Installer. Die Signaturanleitung oben beschreibt den Windows-Build mit NSIS.

Build und 46 Fach- und Datenbankprüfungen liefen erfolgreich. Die Prüfung des MSI umfasste 406 Dateien, die x64-Zielarchitektur, beide Verknüpfungen, die WPF-Laufzeit sowie SQLite. Die Anwendung enthält keine WebView und keine vorbefüllte Datenbank.

Unter Wine 10 erkannte das MSI 0.3 die Vorversion 0.2. Die Datenbank blieb beim Upgrade bis zum Programmstart bytegleich. Anschließend öffnete die installierte Anwendung die bestehende Testakte mit 29 Ablesungen und erreichte den GitHub-Kanal.

Für 0.2 wurde unter Wine 10 der native Ablauf mit synthetischen Daten geprüft. Konto, Kunde, Standort, Gebäude, Messstelle und Anlage wurden angelegt. Zwei Verbraucher mit je 3 kW, 1.000 Stunden und 50 % Last ergaben 3.000 kWh. Die installierte Fassung öffnete die bestehende Akte und legte eine verschlüsselte Tagessicherung an. Alle 17 Bereiche ließen sich aufrufen. Deinstallation und Neuinstallation ließen die Datenbank vor dem nächsten Programmstart bytegleich. Bei fehlender Unterstützung der direkten PBKDF2-Funktion verwendet die Windows-Fassung dieselben Parameter über die instanzbasierte .NET-API. Zwei Vergleichstests prüfen die Schlüsselgleichheit.

Abnahme auf Windows 11, Signatur, Smart App Control, Druck, vollständiger signierter Updateablauf und lokales Ollama bleiben offen. Die Wine-Prüfung ersetzt diese Tests nicht.

## Architektur und Lizenzen

Erster eigenständiger Stand nach funktionaler Sichtung von Petzi2712/Energiemanager 0.8. Native WPF-Steuerelemente rufen die lokale C#-Fachlogik direkt auf. Kein eingehender Netzwerkport. Core kapselt Berechnungen und parametrisierte SQLite-Befehle. Der direkte SQLite-Treiber erleichtert den transaktionalen Ereignisspeicher. Eine typisierte Persistenzschicht mit Migrationen über Schemaversion 1 hinaus bleibt offen. Berichtsversionen referenzieren einen Ereignisstand, das Layout ist nicht eingefroren.

Inter unter SIL Open Font License 1.1 (Desktop/Fonts/LICENSE.txt). .NET/WPF und Microsoft.Data.Sqlite unter MIT, SQLitePCLRaw unter Apache-2.0, SQLite gemeinfrei. NSIS mit eigener Lizenz für die Buildwerkzeuge. NuGet meldete bei der Prüfung einschließlich transitiver Pakete keine bekannten Schwachstellen. Vollständige Lizenz- und Sicherheitsprüfung vor Weitergabe ausstehend.

Der frühere Browserprototyp ist separat im Verzeichnis Browser archiviert. Er ist kein Bestandteil des MSI.
