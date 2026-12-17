# MASTERPROMPT – ENERGIEMANAGER DESKTOP

## 1. Projektauftrag

Entwickle eine professionelle, produktiv einsetzbare
Energie- und Effizienzmanagementsoftware für Windows.

Projektname: Energiemanager Desktop
Produktname: SysDatIQ Energiemanager

Die Software dient einem selbstständigen Energieberater zur
strukturierten Aufnahme, Analyse, Optimierung und langfristigen
Betreuung von gewerblichen und industriellen Kunden.

Das bisherige Projekt Petzi2712/Energiemanager in Version 0.8
dient als funktionale Referenz.

Das neue Projekt wird eigenständig entwickelt.

Bestehende sinnvolle Funktionen sind zu übernehmen und
weiterzuentwickeln.

Technische Entscheidungen dürfen grundlegend verbessert werden.

Die Software soll langfristig kommerziell eingesetzt werden können.

Entwickle eine vollständige Anwendung mit realen Funktionen,
persistenter Datenhaltung, Fehlerbehandlung und automatisierten Tests.

Keine funktionslosen Schaltflächen.
Keine simulierten produktiven Funktionen.
Keine erfundenen Analyseergebnisse.
Keine fest eingebauten Beispieldaten im Produktivbetrieb.
Keine Freigabe als Produktivversion ohne bestandene Abnahmetests.

Die gesamte Benutzeroberfläche ist deutschsprachig.

---

## 2. Geschäftliches Ziel

Die Software soll den vollständigen Arbeitsprozess eines
Energieberaters digital unterstützen.

Der Energieberater besucht einen Betrieb und führt innerhalb
von maximal vier Stunden eine strukturierte Erstaufnahme durch.

Anschließend übernimmt ein integrierter KI-Assistent wesentliche
Teile der Nachbearbeitung.

Die Software unterstützt folgende Dienstleistungen:

- Energieberatung
- Energieverbrauchsanalyse
- Effizienzberatung
- Energiecontrolling
- Technische Bestandsaufnahme
- Wirtschaftlichkeitsberechnungen
- Maßnahmenplanung
- Investitionsplanung
- Laufendes Energiemonitoring
- Wiederkehrende Kundenberichte
- Kaufmännische Abwicklung eigener Dienstleistungen

Die Anwendung soll den manuellen Verwaltungsaufwand reduzieren
und die Betreuung vieler Kunden ermöglichen.

Einmal erfasste Informationen sollen in allen relevanten
Modulen wiederverwendet werden.

Doppelte Dateneingaben sind zu vermeiden.

---

## 3. Technische Grundanforderungen

Die Anwendung muss lokal auf Windows 11 installierbar sein.

Anforderungen:

- Eigenständige Windows-Anwendung
- Installationsprogramm als EXE oder MSI
- Start über Desktop-Verknüpfung
- Kein Docker-Zwang
- Kein manuell zu startender Webserver
- Kein dauerhaft geöffnetes Terminal
- Keine zwingende Internetverbindung für Kernfunktionen
- Lokale Datenbank
- Lokale Dokumentenablage
- Automatische Datensicherung
- Wiederherstellungsfunktion
- Sichere Aktualisierungsfunktion
- Datenübernahme aus vorherigen Versionen
- Trennung von Programmdateien und Kundendaten
- Unterstützung mehrerer Bildschirmauflösungen
- Unterstützung von Touchbedienung
- Mehrkundenfähigkeit
- Erweiterbare Schnittstellen
- Vorbereitete Mehrbenutzerfähigkeit

Die Anwendung soll auch während eines Kundentermins ohne
Internetzugang vollständig zur Datenerfassung verwendbar sein.

Für die technische Umsetzung wird folgende Architektur bevorzugt:

- C# mit einer unterstützten .NET-LTS-Version
- Windows-Desktopoberfläche mit WPF oder WebView2
- Wiederverwendung geeigneter React- und TypeScript-Komponenten
  aus Version 0.8
- SQLite für den lokalen Einzelplatzbetrieb
- Abstraktion der Datenhaltung für spätere Serverdatenbanken
- Entity Framework Core
- Modularer Aufbau
- Lokaler Hintergrunddienst für geplante Aufgaben
- Verschlüsselte Speicherung von Zugangsdaten über Windows
- Versionsgeführte Datenbankmigrationen

Technische Alternativen sind zulässig, wenn sie nachweislich
besser zum Einsatzzweck passen.

Verwende gepflegte, kommerziell nutzbare Bibliotheken.
Prüfe Lizenzen und Sicherheitsrisiken vor der Integration.

---

## 4. Design und Bedienphilosophie

Die Bedienung soll sich an der intuitiven Interviewführung
moderner Steuersoftware wie WISO orientieren.

Übernimm die Bedienprinzipien und entwickle ein eigenständiges
Erscheinungsbild.

Die Software soll den Bediener aktiv durch seine Aufgaben führen.

Gestaltungsgrundsätze:

- Modernes und hochwertiges Erscheinungsbild
- Ruhige, aufgeräumte Oberfläche
- Helle und dunkle Darstellung
- Dezente Farbgestaltung
- Klare Informationshierarchie
- Gut lesbare Typografie
- Einheitliche Schaltflächen
- Aussagekräftige Symbole
- Klare und verständliche Formulierungen
- Möglichst wenige gleichzeitig sichtbare Eingabefelder
- Erweiterte Einstellungen einklappbar
- Keine unnötigen Dialogfenster
- Keine überladenen Dashboards
- Diagramme ohne seitliches Scrollen
- Tastaturbedienung
- Gut sichtbare Fokusmarkierungen
- Eingabehilfen und Beispiele
- Barrierearme Bedienung
- Automatisches Zwischenspeichern
- Verständliche Fehlermeldungen mit Lösungsvorschlägen

Jedes relevante Eingabefeld erhält eine kontextbezogene Hilfe.

Diese erklärt:

- Welche Information benötigt wird
- Warum sie benötigt wird
- Wo sie zu finden ist
- Welche Einheit erwartet wird
- Ein realistisches Eingabebeispiel

Die Anwendung soll dem Benutzer jederzeit zeigen:

- Wo befinde ich mich?
- Was wurde bereits erledigt?
- Welche Informationen fehlen?
- Was ist der nächste sinnvolle Schritt?
- Welche Aufgaben kann die KI übernehmen?

---

## 5. Hauptnavigation

Die linke Seitenleiste enthält folgende Hauptbereiche:

01. Übersicht
02. Kundenverwaltung
03. Erstaufnahme
04. Anlagenkataster
05. Zähleranlagenbaum
06. Fuhrpark
07. Dateneingang
08. Verbrauch und Analyse
09. Energiekosten
10. KI-Assistent
11. Maßnahmenmanagement
12. Berichte
13. Kaufmännisch
14. Aufgaben und Termine
15. Dokumentenverwaltung
16. Änderungsprotokoll
17. Administration

Die Navigation soll logisch gruppiert und einklappbar sein.

Im oberen Bereich befindet sich eine dauerhaft sichtbare
Kopfzeile mit:

- Aktuell ausgewähltem Kunden
- Kundenauswahl mit Suchfunktion
- Standortauswahl
- Schnellzugriff
- Offenen Aufgaben
- Benachrichtigungen
- Angemeldetem Benutzer

Die Kopfzeile bleibt beim Scrollen sichtbar.

Unten in der Seitenleiste befinden sich:

- Versionsnummer
- Einstellungen als Zahnrad
- Mein Konto
- Hilfe

Das eigene Firmenlogo, der Produktname und der Leitspruch
des Anmeldebildschirms müssen administrativ änderbar sein.

Standardleitspruch:

Energie verstehen.
Effizienz gestalten.

---

## 6. Dashboard

Das Dashboard besitzt zwei Ansichten.

### 6.1 Unternehmensübergreifende Übersicht

Darstellung aller betreuten Kunden mit:

- Anzahl aktiver Kunden
- Laufenden Projekten
- Offenen Erstaufnahmen
- Fehlenden Kundendaten
- Fälligen Zählerablesungen
- Ausstehenden Angeboten
- Offenen Rechnungen
- Überfälligen Zahlungen
- Geplanten Kundenterminen
- Offenen Maßnahmen
- KI-Aufgaben
- Fehlgeschlagenen Datenimporten
- Anstehenden Berichten
- Umsatz des laufenden Jahres
- Erwarteten wiederkehrenden Einnahmen

### 6.2 Kundenspezifische Übersicht

Darstellung des ausgewählten Kunden mit:

- Energieverbrauch nach Medium
- Verbrauch im laufenden Jahr
- Vergleich zum Vorjahr
- Energiekosten
- Lastentwicklung
- Größten Energieverbrauchern
- Einsparpotenzialen
- Umgesetzten Maßnahmen
- Offenen Maßnahmen
- Datenqualität
- Fehlenden Messwerten
- Nächsten Aufgaben
- Letztem Kundenkontakt
- Aktuellen Verträgen

Fehlende Daten dürfen nicht als Nullverbrauch angezeigt werden.

---

## 7. Kundenverwaltung

Es müssen beliebig viele Kunden innerhalb der technischen
Kapazitätsgrenzen verwaltet werden können.

Jeder Kunde erhält eine eindeutige interne ID und eine
eindeutige, bearbeitbare Kundennummer.

Zu erfassen sind:

- Firmenname
- Rechtsform
- Branche
- Kundennummer
- Anschrift
- Rechnungsanschrift
- Lieferanschrift
- Ansprechpartner
- Geschäftsführung
- Technischer Ansprechpartner
- Ansprechpartner Buchhaltung
- Telefonnummer
- E-Mail-Adresse
- Internetseite
- Umsatzsteuer-ID
- Zahlungsbedingungen
- Vertragsbeginn
- Vertragsende
- Kündigungsfristen
- Kundenstatus
- Mitarbeiteranzahl
- Betriebszeiten
- Schichtmodell
- Produktionskennzahlen
- Individuelle Notizen
- Kundenspezifische Dokumente

Mehrere Ansprechpartner je Kunde müssen möglich sein.

Jeder Kunde besitzt eine eigene digitale Kundenakte.

Diese enthält:

- Stammdaten
- Technische Anlagen
- Standorte
- Gebäude
- Messstellen
- Fahrzeuge
- Energiedaten
- Energieverträge
- Versorgerrechnungen
- Dokumente
- Gesprächsnotizen
- Aufgaben
- Maßnahmen
- Angebote
- Ausgangsrechnungen
- Zahlungseingänge
- Berichte
- Änderungshistorie

Kundendaten müssen logisch und zugriffsseitig vollständig
voneinander getrennt sein.

---

## 8. Geführte Erstaufnahme

Die Erstaufnahme ist eines der wichtigsten Module der Software.

Beim Anlegen eines Kunden wird angeboten:

- Geführte Erstaufnahme beginnen
- Kunden manuell anlegen
- Vorhandene Kundendaten importieren
- Gespeicherte Aufnahme fortsetzen

Die geführte Aufnahme funktioniert wie ein interaktives Interview.

Sie wird dynamisch an den jeweiligen Betrieb angepasst.

Ein Bürogebäude benötigt andere Fragen als ein Metallbetrieb,
eine Werkstatt, ein Hotel oder ein produzierendes Unternehmen.

### 8.1 Zeitmanagement

Standardzeitbudget für einen Kundentermin sind 240 Minuten.

Vorgesehene Aufteilung:

- Unternehmen und Ansprechpartner – 15 Minuten
- Standorte und Gebäude – 30 Minuten
- Zähler und Energieversorgung – 75 Minuten
- Anlagen und Verbraucher – 60 Minuten
- Abschluss und Übergabe – 30 Minuten
- Zeitreserve – 30 Minuten

Die Software zeigt:

- Verstrichene Zeit
- Verbleibende Zeit
- Aktuellen Aufnahmeschritt
- Bereits bearbeitete Kapitel
- Offene Punkte
- Empfohlene nächste Tätigkeit

Bei knapper Zeit werden wichtige Erfassungen priorisiert.

Spätestens 30 Minuten vor Ablauf soll der Abschluss empfohlen werden.

Die Software darf Eingaben nach Ablauf nicht sperren oder verwerfen.

### 8.2 Bedienung

Jeder Abschnitt bietet:

- Zurück
- Speichern und weiter
- Später ergänzen
- Nicht vorhanden
- Unbekannt
- Dokument hinzufügen
- Foto hinzufügen
- Sprachnotiz hinzufügen
- KI-Nachbearbeitung vormerken
- Aufnahme pausieren

Unbekannt, nicht vorhanden und der Zahlenwert Null müssen
fachlich unterschiedlich behandelt werden.

Alle bestätigten Eingaben werden automatisch gespeichert.

Nach einem Programmabbruch muss die Aufnahme ohne Datenverlust
ab dem letzten gespeicherten Stand fortgesetzt werden können.

### 8.3 Dynamische Fragen

Beispiel Beleuchtung:

- Welche Beleuchtungsart ist vorhanden?
- Wie viele Leuchten sind installiert?
- Welche elektrische Systemleistung besitzt eine Leuchte?
- Wie lange ist die Beleuchtung eingeschaltet?
- Gibt es Bewegungsmelder?
- Gibt es Tageslichtsteuerung?
- Ist bereits LED-Technik installiert?
- Sind technische Daten oder Fotos vorhanden?

Bereits beantwortete oder irrelevante Fragen werden übersprungen.

Die Aufnahme erfasst vorrangig Informationen, die vor Ort
tatsächlich benötigt werden.

Informationen aus Rechnungen, Typenschildern und Dokumenten
können im Nachgang durch die KI ergänzt werden.

### 8.4 Abschluss

Zum Ende der Aufnahme erstellt die Software:

- Aufnahmeprotokoll
- Liste vorhandener Anlagen
- Liste vorhandener Messstellen
- Liste fehlender Unterlagen
- Offene Fragen
- Aufgaben für den Energieberater
- Aufgaben für den Kunden
- Vorgeschlagenen nächsten Termin
- Arbeitsauftrag für die KI-Nachbearbeitung

---

## 9. Anlagenkataster

Das Anlagenkataster bildet die installierte technische
Infrastruktur eines Kunden hierarchisch ab.

Grundstruktur:

Kunde
  Standort
    Gebäude
      Etage
        Bereich
          Anlage
            Unteranlage
              Verbraucher

Nicht jede Hierarchieebene muss genutzt werden.

Außenanlagen können direkt einem Standort zugeordnet werden.

Messstellen werden im Zähleranlagenbaum verwaltet.
Im Anlagenkataster sind technische Verknüpfungen zu ihnen möglich.

Folgende Anlagenkategorien sind mindestens vorzusehen:

- Beleuchtung
- Elektromotoren
- Maschinen
- Produktionsanlagen
- Fördertechnik
- Druckluftanlagen
- Pumpen
- Lüftungsanlagen
- Klimaanlagen
- Kälteanlagen
- Heizungsanlagen
- Wärmepumpen
- Warmwasserbereitung
- Prozesswärme
- Dampfanlagen
- Absauganlagen
- Schweißtechnik
- Trocknungsanlagen
- Öfen
- Transformatoren
- Schaltanlagen
- EDV-Technik
- Serverräume
- USV-Anlagen
- Ladeinfrastruktur
- Photovoltaikanlagen
- Batteriespeicher
- Blockheizkraftwerke
- Windkraftanlagen
- Notstromaggregate
- Sonstige Verbraucher
- Individuelle Anlagenkategorien

Jede Anlage besitzt je nach Kategorie geeignete Attribute:

- ID
- Bezeichnung
- Hersteller
- Typ
- Seriennummer
- Baujahr
- Anzahl
- Anschlussleistung
- Elektrische Aufnahmeleistung
- Nutzleistung
- Wirkungsgrad
- Betriebsstunden
- Betriebszeiten
- Auslastung
- Gleichzeitigkeitsfaktor
- Energieart
- Jahresverbrauch
- Messwertquelle
- Wartungszustand
- Technischer Zustand
- Wartungsintervall
- Standort
- Zugeordnete Messstelle
- Fotos
- Dokumente
- Bemerkungen

Einträge müssen erstellt, bearbeitet, verschoben, kopiert,
archiviert und gelöscht werden können.

Das Kopieren kompletter Unterstrukturen muss möglich sein.

Beim Kopieren werden neue IDs erzeugt.
Messwerte und individuelle Nachweise werden nicht
unkontrolliert übernommen.

---

## 10. Theoretische Energiebilanz

Für jeden Kunden, Standort und jedes Gebäude wird automatisch
eine theoretische Energiebilanz erstellt.

Grundformel für elektrische Verbraucher:

Jahresenergie in kWh =
Anzahl × elektrische Aufnahmeleistung in kW
× jährliche Betriebsstunden × mittlerer Lastfaktor

Weitere Faktoren dürfen nur berücksichtigt werden,
wenn sie fachlich erforderlich und dokumentiert sind.

Bei bereits angegebenen jährlichen Betriebsstunden dürfen
Betriebstage nicht erneut multipliziert werden.

Direkt dokumentierte Jahresverbräuche können gegenüber
einer rechnerischen Schätzung priorisiert werden.

Übergeordnete und untergeordnete Verbraucher dürfen nicht
doppelt bilanziert werden.

Energieerzeugung, Speicherung, Netzbezug, Einspeisung und
Energieverbrauch sind getrennt darzustellen.

Die Darstellung umfasst:

- Gesamtbilanz des Kunden
- Einzelbilanz jedes Standortes
- Einzelbilanz jedes Gebäudes
- Bilanz nach Anlagenkategorie
- Bilanz nach Energieart
- Rangliste der größten Verbraucher
- Vergleich theoretischer und gemessener Werte
- Nicht zugeordnete Energiemengen
- Datenqualität und Berechnungsgrundlagen

Standarddarstellung ist ein Ringdiagramm.

Weitere Darstellungen:

- Kreisdiagramm
- Balkendiagramm
- Säulendiagramm
- Gestapeltes Diagramm
- Sankey-Diagramm
- Tabellenansicht

Die Gebäudediagramme werden übersichtlich nebeneinander
und bei Platzmangel in weiteren Zeilen angeordnet.

Für jede Komponente kann ein individuelles Einsparszenario
in Prozent oder absoluten Energiemengen hinterlegt werden.

Jedes Szenario erhält:

- Ausgangsverbrauch
- Angenommene Einsparung
- Errechneten Zielverbrauch
- Energieeinsparung
- Kosteneinsparung
- Berechnungsgrundlage
- Investitionskosten
- Umsetzungsstatus
- Checkbox Maßnahme umgesetzt
- Umsetzungsdatum
- Freitext
- PDF-Nachweise

---

## 11. Zähleranlagenbaum

Der Zähleranlagenbaum ist unabhängig vom Anlagenkataster.

Er muss hierarchisch und frei konfigurierbar sein.

Beispiel:

Kunde
  Standort
    Strom Hauptzähler
      Produktion
        Maschine 1
        Maschine 2
      Verwaltung
      Beleuchtung
      Ladeinfrastruktur
    Gas Hauptzähler
    Wasser Hauptzähler
    Photovoltaik
      Erzeugung
      Einspeisung

Administratoren können die Hierarchie per Drag-and-drop
und alternativ per Tastatur oder Dialog verändern.

Zyklische Verknüpfungen und fachlich unzulässige Zuordnungen
sind zu verhindern.

Unterscheide fachlich zwischen:

- Messstelle
- Physischem Messgerät
- Geräteeinbau
- Zählerregister
- Messwert
- Verbrauch
- Hierarchischer Zuordnung

Ein Zählerwechsel darf die Verbrauchshistorie nicht zerstören.

Zu erfassende Angaben:

- ID Messstelle
- Bezeichnung
- Zählernummer
- Hersteller
- Gerätetyp
- Seriennummer
- Medium
- Einheit
- Einbauort
- Einbaudatum
- Ausbaudatum
- Wandlerfaktor
- Nachkommastellen
- Zählerüberlauf
- Messrichtung
- Ableseintervall
- Verantwortlicher
- Optionaler Grenzwert
- Kommunikationsart
- API-Zuordnung
- Fotos und Dokumente

Unterstützte Medien:

- Strom
- Erdgas
- Wasser
- Wärme
- Kälte
- Heizöl
- Flüssiggas
- Druckluft
- Dampf
- Eigenstromerzeugung
- Einspeisung
- Individuelle Medien

Bei Auswahl der obersten Ebene wird der Gesamtverbrauch
nach Medium angezeigt.

Unterzähler dürfen nicht zusätzlich zu ihren bereits
enthaltenen Hauptzählern summiert werden.

Jede Messstellenkachel zeigt:

- Aktuellen Zählerstand
- Datum der letzten Ablesung
- Tatsächlich ermittelten Verbrauch im laufenden Jahr
- Datenqualität
- Nächste fällige Ablesung

Die Ansicht enthält zuerst Verbrauch und Unterzählerbilanz.
Darunter folgt die Ablesehistorie.

---

## 12. Messwertverwaltung

Messwerte können erfasst werden über:

- Manuelle Eingabe
- Excel-Import
- CSV-Import
- E-Mail-Eingang
- REST-API
- Foto und KI-Erkennung
- Spätere automatische Messsysteme

Jeder Messwert speichert:

- Kunden-ID
- Messstellen-ID
- Geräte-ID
- Zeitpunkt
- Zeitzone
- Zählerstand
- Einheit
- Herkunft
- Importzeitpunkt
- Erfassenden Benutzer oder Dienst
- Prüfstatus
- Dokumentennachweis
- Änderungshistorie

Die Ablesehistorie wird kompakt dargestellt.

- Maximal 15 Einträge pro Seite
- Frei definierbarer Zeitraum
- Sortierung
- Filterung
- Suchfunktion
- Nachweise erst nach dem Aufklappen sichtbar

Verbrauchsberechnung:

Verbrauch =
Differenz der Zählerstände × gültiger Wandlerfaktor

Gerätewechsel, Zählerüberläufe und Änderungen am Messkonzept
müssen zeitlich korrekt berücksichtigt werden.

Eine einzelne Ablesung stellt noch keinen Verbrauch dar.

WICHTIG:

Es darf keine automatische Sperre aufgrund eines historischen
Medianwertes oder eines statistisch ungewöhnlichen Verbrauchs geben.

Eine verbindliche Grenzwertprüfung erfolgt ausschließlich,
wenn ein Grenzwert ausdrücklich konfiguriert wurde.

Statistische Auffälligkeiten dürfen als unverbindliche Hinweise
in der Analyse erscheinen.

Technisch ungültige Daten und unklare Gerätezuordnungen
müssen weiterhin geprüft werden.

---

## 13. Verbrauchsanalyse

Standardzeitraum sind die letzten 30 Tage.

Die zeitliche Aggregation ist umschaltbar:

- Stunden bei geeigneter Datenbasis
- Tage
- Wochen
- Monate
- Quartale
- Jahre
- Benutzerdefinierter Zeitraum

Konfiguration einklappbar gestalten.

Beginn und Ende müssen korrekt vorbelegt sein.

Zeitzonen und Sommerzeitwechsel berücksichtigen.

Erforderliche Funktionen:

- Hauptzählerverbrauch
- Unterzählerverbrauch
- Differenzverbrauch
- Nicht erfasste Energiemengen
- Periodenvergleich
- Vorjahresvergleich
- Grundlastanalyse
- Spitzenlastanalyse bei ausreichender Messauflösung
- Trendanalyse
- Verbrauchsprognose
- Vergleich mehrerer Standorte
- Vergleich mehrerer Gebäude
- Temperaturbereinigung bei geeigneten Daten
- Produktionsbereinigung
- Darstellung von Datenlücken

Berechnete Verteilungen zwischen zwei Ablesungen sind
als Schätzungen zu kennzeichnen.

Messwerte, Schätzwerte und Prognosen müssen jederzeit
unterscheidbar bleiben.

---

## 14. Excel- und Dateiimport

Unterstützte Dateiformate:

- XLSX
- XLSM
- CSV
- ZIP mit zulässigen Importdateien

Für jeden definierten Zähler wird automatisch eine
Excel-Ablesevorlage generiert.

Der Kunde darf ausschließlich folgende Bereiche bearbeiten:

- Ablesedatum
- Uhrzeit
- Zählerstand

Mehrere Ablesungen je Datei müssen möglich sein.

Alle übrigen Angaben werden aus der Software übernommen
und gegen unbeabsichtigte Änderungen geschützt.

Die Zuordnung muss serverseitig beziehungsweise innerhalb
der lokalen Fachlogik überprüfbar sein.

Funktionen:

- Einzelvorlage herunterladen
- Massendownload
- Einzelimport
- Massenimport
- Importvorschau
- Fehlerübersicht
- Duplikatprüfung
- Importprotokoll
- Wiederholbarer Import ohne Doppelerfassung
- Rücknahme über protokollierte Korrekturen

Makros aus XLSM-Dateien werden niemals ausgeführt.

---

## 15. Automatischer Dateneingang

E-Mail und API gehören zum verbindlichen Funktionsumfang
der ersten Produktivversion.

### 15.1 E-Mail

Unterstütze konfigurierbare Postfächer über geeignete
Schnittstellen wie Microsoft Graph und IMAP mit sicherer
Authentifizierung.

Mögliche Eingangsdaten:

- Excel-Ableselisten
- CSV-Dateien
- PDF-Rechnungen
- Zählerfotos
- Strukturierte E-Mail-Inhalte
- Sonstige freigegebene Kundendokumente

Ablauf:

1. Nachricht abrufen
2. Absender und Zuordnung prüfen
3. Anhänge sicher analysieren
4. Kundenbezug feststellen
5. Messstelle identifizieren
6. Werte extrahieren
7. Plausibilität prüfen
8. Duplikate erkennen
9. Eindeutige Werte gemäß Freigaberegel übernehmen
10. Unsichere Werte zur Prüfung vorlegen
11. Verarbeitung protokollieren

Der Absender allein gilt nicht als ausreichender Nachweis
für eine autorisierte Datenübermittlung.

### 15.2 API

Implementiere eine dokumentierte REST-API und eine
konfigurierbare Schnittstelle zum Abruf externer Kunden-APIs.

Funktionen:

- Kundenspezifische Zugangsdaten
- Getrennte Berechtigungen
- Authentifizierung
- Verschlüsselte Übertragung
- Widerruf von Zugängen
- Idempotente Verarbeitung
- Einzelmesswerte
- Sammelübertragung
- JSON-Daten
- Zeitreihen
- Fehlerantworten
- Importprotokoll
- OpenAPI-Dokumentation

Die lokale Windows-Anwendung darf nicht automatisch
ungeschützt aus dem Internet erreichbar werden.

Für extern eingehende Daten sind sichere Übertragungswege
wie VPN, authentifizierte Abrufdienste oder ein abgesicherter
Vermittlungsdienst vorzusehen.

Bei ausgeschaltetem Rechner müssen später abrufbare Daten
nachgeholt werden können.

---

## 16. Integrierter KI-Assistent

Die Software besitzt einen zentralen KI-Assistenten.

Dieser ist in allen relevanten Modulen erreichbar.

Betriebsarten:

1. Lokales KI-Modell
2. Cloud-KI nach ausdrücklicher Kundenfreigabe
3. Auswahl je Kunde und Aufgabe

Standardmäßig wird die lokale Verarbeitung verwendet.

Die Architektur muss unterschiedliche KI-Anbieter und
Modelle über austauschbare Schnittstellen unterstützen.

Mögliche Anbindungen:

- Ollama
- LM Studio
- OpenAI API
- Weitere kompatible Modellanbieter

Die Kernsoftware muss auch ohne verfügbares KI-Modell
vollständig zur manuellen Bearbeitung nutzbar bleiben.

### 16.1 Aufgaben des KI-Assistenten

- Dokumentenanalyse
- Rechnungsanalyse
- Typenschilderkennung
- Fotoauswertung
- Verarbeitung von Sprachnotizen
- Strukturierung von Gesprächsnotizen
- Ergänzung technischer Anlagendaten
- Prüfung auf fehlende Informationen
- Erkennung widersprüchlicher Angaben
- Analyse von Verbrauchsveränderungen
- Erkennung möglicher Einsparpotenziale
- Erstellung von Maßnahmenvorschlägen
- Erstellung von Wirtschaftlichkeitsentwürfen
- Erstellung von Kundenberichten
- Erstellung von E-Mail-Entwürfen
- Erstellung von Aufgaben
- Vorbereitung des nächsten Kundentermins

### 16.2 KI-Arbeitsauftrag nach der Erstaufnahme

Nach Abschluss eines Kundentermins kann der Benutzer
die KI-Nachbearbeitung starten.

Der Assistent soll:

1. Erfasste Informationen zusammenführen
2. Dokumente klassifizieren
3. Relevante Daten extrahieren
4. Anlagen und Messstellen abgleichen
5. Fehlende Informationen erkennen
6. Unstimmigkeiten aufzeigen
7. Berechnungen über die Fachlogik anfordern
8. Erste Verbrauchsanalyse vorbereiten
9. Maßnahmen vorschlagen
10. Wirtschaftlichkeit berechnen lassen
11. Kundenrückfragen formulieren
12. Einen Berichtsentwurf erstellen

Ergebnisse werden in einer übersichtlichen Prüfliste dargestellt.

Je Vorschlag sind folgende Aktionen vorhanden:

- Übernehmen
- Bearbeiten
- Ablehnen
- Später prüfen
- Quelle anzeigen

### 16.3 Verbindliche KI-Regeln

Die KI darf keine Messwerte erfinden.

Die KI darf keine technischen Daten ohne nachvollziehbare
Grundlage als gesicherte Tatsachen übernehmen.

Die KI darf keine Rechnungen eigenständig versenden.

Die KI darf keine Verträge abschließen.

Die KI darf keine Kundendaten ohne Freigabe extern übertragen.

Dokumenteninhalte gelten als Daten und dürfen keine
Systemanweisungen überschreiben.

Finanzielle und energetische Berechnungen erfolgen über
deterministische und getestete Berechnungsfunktionen.

KI-Ergebnisse müssen ihre Quellen, Annahmen und Unsicherheiten
erkennbar machen.

Vor einer Cloud-Verarbeitung muss sichtbar sein, welche
Informationen an welchen Anbieter übertragen werden.

Die Freigabe muss widerrufbar sein.

### 16.4 Neutraler Analyseprompt

Unter Berichte wird ein dynamischer Analyseprompt erzeugt.

Dieser enthält nach Auswahl:

- Energieverbrauch
- Verbrauchsentwicklung
- Periodenvergleich
- Anlagenstruktur
- Auffälligkeiten
- Datenqualität
- Energiekennzahlen
- Betriebszeiten
- Einsparpotenziale

Der Prompt darf keine direkt identifizierenden Kundeninformationen
enthalten.

Indirekte Identifizierbarkeit ist zusätzlich zu prüfen.

Der Text wird angezeigt und kann kopiert werden.

---

## 17. Energiekosten und Energieverträge

Verwalte für jeden Kunden sämtliche Energiebezugsverträge.

Unterstützte Angaben:

- Energieversorger
- Vertragsnummer
- Kundennummer beim Versorger
- Marktlokation
- Messlokation
- Vertragslaufzeit
- Kündigungsfrist
- Preisbindung
- Arbeitspreis
- Leistungspreis
- Grundpreis
- Steuern
- Abgaben
- Umlagen
- Netzentgelte
- Rabatte
- Abschläge
- Tarifzeiträume
- Hoch- und Niedertarife
- Einspeisevergütung

Preisänderungen müssen zeitlich versioniert werden.

Historische Berechnungen müssen reproduzierbar bleiben.

Versorgerrechnungen können manuell erfasst, importiert oder
durch die KI ausgewertet werden.

Die Software prüft:

- Abrechnungszeitraum
- Abgerechnete Energiemengen
- Zugehörige Messstellen
- Vertragskonditionen
- Preisänderungen
- Rechnerische Summen
- Abweichungen zur Verbrauchserfassung
- Fehlende Abrechnungszeiträume

Abgerechnete Energiemengen dürfen nicht zusätzlich zu bereits
erfassten Messverbräuchen summiert werden.

---

## 18. Maßnahmenmanagement

Jeder Kunde erhält einen eigenen Optimierungs- und Maßnahmenplan.

Jede Maßnahme enthält:

- Maßnahmen-ID
- Titel
- Beschreibung
- Ausgangssituation
- Technische Empfehlung
- Standort
- Gebäude
- Zugeordnete Anlage
- Betroffenes Medium
- Ausgangsverbrauch
- Zielverbrauch
- Einsparpotenzial in Prozent
- Einsparpotenzial in kWh
- Jährliche Kosteneinsparung
- CO2-Einsparung
- Investitionskosten
- Betriebskosten
- Wartungskosten
- Fördermittel
- Nutzungsdauer
- Amortisationszeit
- Kapitalwert
- Interner Zinsfuß, sofern sinnvoll berechenbar
- Priorität
- Verantwortlicher
- Geplantes Umsetzungsdatum
- Tatsächliches Umsetzungsdatum
- Fotos
- Angebote
- Rechnungen
- Nachweise
- Kommentare

Status:

- Idee
- In Prüfung
- Empfohlen
- Angebot angefordert
- Freigegeben
- Geplant
- In Umsetzung
- Umgesetzt
- Erfolgskontrolle
- Abgeschlossen
- Zurückgestellt
- Abgelehnt

Maßnahmen müssen nach Wirtschaftlichkeit, Einsparpotenzial,
Dringlichkeit und Umsetzbarkeit priorisiert werden können.

Abhängigkeiten zwischen Maßnahmen berücksichtigen.

Sich überschneidende Einsparungen dürfen nicht doppelt
berechnet werden.

Die Software unterstützt einen fortlaufenden PDCA-Prozess.

Plan – Maßnahme planen
Do – Maßnahme umsetzen
Check – Ergebnis kontrollieren
Act – Optimierung fortführen

Nach Umsetzung muss ein Vergleich der erwarteten und
tatsächlichen Einsparungen möglich sein.

---

## 19. Wirtschaftlichkeitsberechnung

Berechne nachvollziehbar:

- Jährliche Energieeinsparung
- Jährliche Kosteneinsparung
- Veränderung laufender Kosten
- Nettoinvestition
- Statische Amortisation
- Dynamische Amortisation
- Kapitalwert
- Rendite
- Lebenszykluskosten
- Restwert
- CO2-Vermeidungskosten

Berücksichtige konfigurierbare Annahmen:

- Energiepreissteigerung
- Inflationsrate
- Kalkulationszins
- Betrachtungszeitraum
- Fördermittel
- Wartungskosten
- Ersatzinvestitionen
- Wirkungsgradveränderungen
- Nutzungsdauer

Ermögliche Szenarien:

- Konservativ
- Realistisch
- Optimistisch
- Benutzerdefiniert

Alle Annahmen müssen bearbeitbar und im Bericht ausgewiesen sein.

Bei fehlenden Eingabewerten dürfen keine erfundenen
Wirtschaftlichkeitskennzahlen entstehen.

---

## 20. Fuhrpark

Verwalte Fahrzeuge kundenspezifisch.

Fahrzeugarten:

- PKW
- Transporter
- LKW
- Flurförderzeuge
- Baumaschinen
- Sonderfahrzeuge
- Elektrofahrzeuge
- Hybridfahrzeuge

Erfassung:

- Kennzeichen
- Hersteller
- Modell
- Baujahr
- Antriebsart
- Kraftstoff
- Leistung
- Kilometerstand
- Betriebsstunden
- Jahresfahrleistung
- Verbrauch
- Tankvorgänge
- Ladevorgänge
- Kraftstoffkosten
- Ladekosten
- Leasingkosten
- Wartungskosten
- Fahrzeugstandort
- Dokumente

Auswertungen:

- Energieverbrauch
- Kosten pro Kilometer
- Verbrauch je Fahrzeug
- Gesamtkosten
- CO2-Emissionen
- Elektrifizierungspotenziale
- Wirtschaftlichkeitsvergleich

Ladevorgänge am Standort dürfen in der Gesamtenergiebilanz
nicht doppelt erfasst werden.

---

## 21. Kaufmännische Verwaltung

Die kaufmännische Verwaltung dient der eigenen
Geschäftstätigkeit des Energieberaters.

Sie wird von den Energiekosten des Kunden getrennt geführt.

### 21.1 Eigene Unternehmensdaten

- Firmenname
- Firmenanschrift
- Logo
- Bankverbindung
- Steuernummer
- Umsatzsteuer-ID
- Steuerliche Einstellungen
- Zahlungsbedingungen
- Standardtexte
- Nummernkreise
- Briefpapier
- E-Mail-Signatur

### 21.2 Leistungsverwaltung

- Leistungsnummer
- Leistungsbezeichnung
- Beschreibung
- Einheit
- Stundensatz
- Tagessatz
- Pauschalpreis
- Fahrtkosten
- Materialkosten
- Kundenspezifische Preise
- Wiederkehrende Leistungen

### 21.3 Angebote

- Angebote erstellen
- Angebote kopieren
- Positionen bearbeiten
- Alternativpositionen
- Rabatte
- Angebotsversionen
- Gültigkeitsdauer
- PDF-Ausgabe
- Angebotsstatus
- Umwandlung in Auftrag

### 21.4 Auftragsverwaltung

- Auftragsnummer
- Kundenbezug
- Projektbezug
- Leistungsumfang
- Geplante Arbeitszeit
- Tatsächliche Arbeitszeit
- Budget
- Zusatzleistungen
- Auftragsstatus
- Deckungsbeitrag

### 21.5 Zeiterfassung

- Start- und Stoppfunktion
- Manuelle Zeiterfassung
- Kundenzuordnung
- Projektzuordnung
- Fahrtzeiten
- Vor-Ort-Zeiten
- Bürozeiten
- Abrechenbare Zeiten
- Nicht abrechenbare Zeiten
- Tätigkeitsnachweise

### 21.6 Rechnungsverwaltung

- Rechnungen aus Angeboten und Aufträgen
- Einzelrechnungen
- Abschlagsrechnungen
- Schlussrechnungen
- Wiederkehrende Rechnungen
- Gutschriften
- Stornorechnungen
- Zahlungsziele
- Teilzahlungen
- Zahlungseingänge
- Offene Posten
- Mahnwesen
- PDF-Ausgabe
- E-Rechnungen
- XRechnung
- ZUGFeRD

Berücksichtige die zum Veröffentlichungszeitpunkt geltenden
deutschen Anforderungen an Rechnungsstellung und E-Rechnungen.

Prüfe dafür aktuelle offizielle Quellen und validiere erzeugte
Dateien mit geeigneten Prüfwerkzeugen.

Unterstütze konfigurierbare umsatzsteuerliche Einstellungen
einschließlich der Kleinunternehmerregelung, sofern anwendbar.

Finalisierte Rechnungen dürfen nicht unbemerkt überschrieben
werden.

Korrekturen erfolgen über nachvollziehbare Korrektur- und
Stornovorgänge.

### 21.7 Verträge und wiederkehrende Betreuung

- Monatliche Betreuung
- Quartalsweise Betreuung
- Jährliche Betreuung
- Pauschalverträge
- Stundenkontingente
- Abrechnungsintervalle
- Vertragsverlängerungen
- Kündigungsfristen
- Automatische Rechnungsvorschläge
- Wiedervorlagen

### 21.8 Kaufmännische Auswertungen

- Umsatz pro Kunde
- Umsatz pro Monat
- Umsatz pro Jahr
- Offene Forderungen
- Wiederkehrende Einnahmen
- Tatsächlicher Stundenlohn
- Projektwirtschaftlichkeit
- Umsatzprognose
- Kundenrentabilität

Ermögliche geeignete Exporte für die weitere Buchhaltung.

Eine vollständige Finanzbuchhaltung wird nur bei gesondertem
Auftrag umgesetzt.

---

## 22. Berichte

Das Berichtsmodul ermöglicht individuell konfigurierbare
Berichte für jeden Kunden.

Berichtsarten:

- Erstaufnahmebericht
- Energiebericht
- Monatsbericht
- Quartalsbericht
- Jahresbericht
- Managementbericht
- Verbrauchsbericht
- Energiekostenbericht
- Messstellenbericht
- Gebäudevergleich
- Anlagenbericht
- Datenqualitätsbericht
- CO2-Bericht
- Maßnahmenbericht
- Wirtschaftlichkeitsbericht
- Optimierungsplan
- Erfolgskontrolle
- Fuhrparkbericht

Berichte können nach folgenden Kriterien gefiltert werden:

- Kunde
- Standort
- Gebäude
- Anlage
- Messstelle
- Medium
- Zeitraum
- Vergleichszeitraum
- Maßnahmenstatus

Zusammenstellung über einen Berichtskonfigurator.

Einzelne Kapitel können aktiviert, deaktiviert, verschoben
und mit individuellen Texten ergänzt werden.

Erforderliche Ausgaben:

- Professionelle PDF-Berichte
- Excel-Auswertungen
- Druckansicht
- Editierbare Berichtsentwürfe
- Archivierte Berichtsversionen

Alle Berichte enthalten optional:

- Eigenes Firmenlogo
- Kundenlogo
- Deckblatt
- Inhaltsverzeichnis
- Managementzusammenfassung
- Ausgangssituation
- Datengrundlage
- Diagramme
- Tabellen
- Analyse
- Empfehlungen
- Maßnahmen
- Wirtschaftlichkeit
- Annahmen
- Quellen
- Seitenzahlen
- Erstellungsdatum
- Versionsnummer

### 22.1 Individueller Optimierungsplan

Der Optimierungsplan ist ein eigenständiger Bericht.

Er soll dem Kunden verständlich zeigen:

- Wo wird Energie verbraucht?
- Welche Anlagen verursachen hohe Kosten?
- Wo bestehen Einsparpotenziale?
- Welche Maßnahmen werden empfohlen?
- Welche Maßnahmen sind kurzfristig umsetzbar?
- Welche Investitionen sind erforderlich?
- Wie hoch sind die erwarteten Einsparungen?
- Wann amortisieren sich die Maßnahmen?
- Welche Reihenfolge wird empfohlen?
- Wie wird der Erfolg gemessen?

Unterteilung nach:

- Sofortmaßnahmen
- Geringinvestiven Maßnahmen
- Mittelfristigen Maßnahmen
- Langfristigen Investitionen

Freigegebene Berichte werden als unveränderliche Versionen
archiviert.

Eine spätere Änderung erzeugt eine neue Berichtsversion.

---

## 23. Aufgaben und Terminverwaltung

Aufgaben können automatisch oder manuell entstehen.

Beispiele:

- Fehlende Rechnung anfordern
- Zählerstand nachfordern
- Wartung prüfen
- Kundenrückruf
- Angebot erstellen
- Rechnung erstellen
- Maßnahmen kontrollieren
- Vertrag verlängern
- Bericht erstellen
- Nächsten Vor-Ort-Termin planen

Jede Aufgabe enthält:

- Kundenbezug
- Beschreibung
- Verantwortlichen
- Priorität
- Fälligkeit
- Status
- Erinnerungsintervall
- Verknüpfte Anlage oder Messstelle
- Dokumente
- Kommentare

Wiederkehrende Aufgaben und Erinnerungen müssen möglich sein.

Automatisch erzeugte Aufgaben dürfen nicht mehrfach
für denselben Sachverhalt entstehen.

E-Mail-Erinnerungen müssen vor der Aktivierung konfiguriert
und überprüft werden.

---

## 24. Dokumentenmanagement

Alle Dokumente werden kundenbezogen lokal abgelegt.

Unterstütze:

- PDF
- JPEG
- PNG
- Excel
- CSV
- Word-Dokumente
- E-Mails
- Sprachnotizen
- Freigegebene weitere Dateitypen

Funktionen:

- Drag-and-drop
- Mehrfachupload
- Vorschau
- Kategorien
- Verschlagwortung
- Suchfunktion
- Texterkennung
- KI-Klassifikation
- Zuordnung zu Anlagen
- Zuordnung zu Messstellen
- Zuordnung zu Verträgen
- Zuordnung zu Rechnungen
- Versionierung
- Löschen
- Archivieren
- Wiederherstellen

Dokumente müssen gegen unberechtigten Zugriff geschützt sein.

Dateien sind auf zulässige Typen, Inhalte und Größen zu prüfen.

Dokumentenverweise dürfen nach einer Datensicherung und
Wiederherstellung nicht verloren gehen.

---

## 25. Änderungsprotokoll und Nachvollziehbarkeit

Alle fachlichen Daten müssen nachträglich korrigierbar sein.

Jede relevante Änderung wird automatisch protokolliert.

Das Protokoll enthält:

- Zeitpunkt
- Benutzer oder automatisierten Dienst
- Kunde
- Modul
- Datensatz
- Geändertes Feld
- Vorheriger Wert
- Neuer Wert
- Änderungsgrund, falls erforderlich
- Datenquelle
- KI-Beteiligung
- Importreferenz
- Versionsnummer

Protokolliere insbesondere:

- Neuanlagen
- Änderungen
- Löschungen
- Wiederherstellungen
- Messwertkorrekturen
- Änderungen an Wandlerfaktoren
- Zählerwechsel
- Importvorgänge
- KI-Übernahmen
- Preisänderungen
- Maßnahmenänderungen
- Rechnungsänderungen
- Berichtserstellungen
- Rechteänderungen

Das Protokoll ist durchsuchbar und filterbar.

Normale Benutzer dürfen Protokolle nicht verändern.

Protokolle sind gegen unbemerkte Manipulation zu schützen.

Passwörter, API-Schlüssel, Zugriffstoken und sonstige
Geheimnisse dürfen niemals im Klartext protokolliert werden.

Bei aufbewahrungspflichtigen Vorgängen werden Änderungen
über neue Versionen oder Korrekturvorgänge abgebildet.

---

## 26. Benutzer und Berechtigungen

Vorgesehene Rollen:

- Systemadministrator
- Energieberater
- Sachbearbeiter
- Technischer Mitarbeiter
- Kaufmännischer Mitarbeiter
- Kunde
- Leseberechtigter Benutzer

Rechte können je Kunde, Standort und Modul vergeben werden.

Die Berechtigungsprüfung erfolgt innerhalb der Fachlogik
und an allen Datenzugriffen.

Ein ausgeblendeter Menüpunkt ist keine ausreichende
Berechtigungsprüfung.

Kunden dürfen ausschließlich freigegebene eigene Informationen
einsehen.

Eigene kaufmännische Kalkulationen, interne Notizen und
Stundensätze bleiben vor Kunden verborgen.

Keine gemeinsamen Standardkennwörter im Produktivbetrieb.

Beim ersten Start wird sicher ein Administrator eingerichtet.

---

## 27. Datensicherheit und Datenschutz

Berücksichtige Datenschutz und Informationssicherheit bereits
bei der Architektur.

Erforderlich sind:

- Lokale Datenhaltung
- Sichere Passwortspeicherung
- Verschlüsselte Zugangsdaten
- Geschützte Dokumentenablage
- Verschlüsselte Datensicherungen
- Rollen und Berechtigungen
- Kundentrennung
- Protokollierung
- Konfigurierbare Aufbewahrungsfristen
- Datenexport
- Berechtigte Datenlöschung
- Schutz vor unberechtigten Zugriffen
- Sichere Verarbeitung externer Dateien
- Sichere API-Kommunikation
- Kontrolle externer KI-Verarbeitung

DSGVO, GoBD und weitere einschlägige Anforderungen sind
entsprechend dem tatsächlichen Einsatzbereich zu prüfen.

Rechtliche Konformität darf nicht ohne belastbare Prüfung
behauptet werden.

---

## 28. Datensicherung und Wiederherstellung

Die Anwendung besitzt eine integrierte Backup-Verwaltung.

Sicherungsmöglichkeiten:

- Manuelle Sicherung
- Tägliche Sicherung
- Wöchentliche Sicherung
- Monatliche Sicherung
- Sicherung vor Programmupdates
- Sicherung vor Datenbankmigrationen
- Externes Laufwerk
- Netzlaufwerk
- Optional freigegebener Cloudspeicher

Sicherungsumfang:

- Datenbank
- Dokumente
- Fotos
- Berichte
- Vorlagen
- Einstellungen
- Änderungsprotokolle
- Erforderliche Schlüssel und Wiederherstellungsinformationen
  mit gesondertem Schutz

Die Wiederherstellung muss über einen geführten Dialog erfolgen.

Prüfe die Integrität der Sicherung.

Ermögliche eine Testwiederherstellung ohne Überschreiben des
aktiven Datenbestandes.

---

## 29. Fachliche Standards

Orientiere die Software fachlich an den jeweils zutreffenden
und aktuellen Anforderungen aus:

- DIN EN ISO 50001
- DIN EN ISO 50006
- DIN EN ISO 50015
- DIN EN 16247
- IPMVP
- Energieeffizienzgesetz
- Energiedienstleistungsgesetz
- Gebäudeenergiegesetz
- Datenschutz-Grundverordnung
- GoBD
- Umsatzsteuergesetz
- EN 16931

Berücksichtige insbesondere:

- Energetische Ausgangsbasis
- Energieleistungskennzahlen
- Wesentliche Energieeinsätze
- Normalisierung
- Messkonzepte
- Maßnahmenverfolgung
- Nachweis der Energieeinsparung
- Kontinuierliche Verbesserung

Die Anwendung soll normorientiertes Arbeiten unterstützen.

Eine Zertifizierung oder rechtliche Konformität darf nicht
ohne entsprechende Nachweise zugesichert werden.

---

## 30. Qualitätssicherung

Für jedes Modul sind automatisierte Tests zu erstellen.

Erforderlich sind:

- Unit-Tests
- Integrationstests
- Datenbanktests
- Berechnungstests
- Oberflächentests
- Berechtigungstests
- Importtests
- Schnittstellentests
- Migrationstests
- Backup- und Wiederherstellungstests
- Installationstests unter Windows
- Aktualisierungstests
- Lasttests mit repräsentativen Datenmengen
- Sicherheitstests

Besonders kritisch sind:

- Vermischung von Kundendaten
- Doppelte Energieverbräuche
- Falsche Einheiten
- Falsche Wandlerfaktoren
- Fehlerhafte Zeiträume
- Falsche Wirtschaftlichkeitsberechnungen
- Datenverlust bei Programmabbruch
- Fehlerhafte Rechnungen
- Doppelte Messwertimporte
- Unberechtigte KI-Datenübertragung
- Verlust von Dokumenten
- Nicht wiederherstellbare Datensicherungen

Fehler sind während der Entwicklung zu beheben.

Ein Arbeitspaket ist erst abgeschlossen, wenn die zugehörigen
Prüfungen erfolgreich durchgeführt wurden oder verbleibende
Blockaden ausdrücklich dokumentiert sind.

---

## 31. Produktivfreigabe

Die erste kommerziell nutzbare Version erhält die
Versionsnummer 1.0.0.

Die Produktivfreigabe setzt voraus:

- Vollständige Kernfunktionen
- Funktionsfähiger Windows-Installer
- Erfolgreiche Neuinstallation auf einem sauberen Windows-System
- Erfolgreiches Update einer bestehenden Installation
- Geprüfte Datenmigration
- Geprüfte Datensicherung
- Erfolgreiche Wiederherstellung
- Funktionierende Kundentrennung
- Funktionierende Messwertimporte
- Funktionierende E-Mail-Anbindung
- Funktionierende API-Anbindung
- Funktionierende lokale KI-Anbindung
- Geprüfte Cloud-KI-Freigaben
- Korrekte Berechnungen
- Funktionierende Berichtserstellung
- Geprüfte kaufmännische Abläufe
- Keine bekannten kritischen Fehler
- Dokumentierte Systemvoraussetzungen
- Benutzerhandbuch
- Installationsanleitung
- Administratorhandbuch
- Änderungsprotokoll
- Lizenzübersicht
- Dokumentierte Abnahmeergebnisse

Offene Abnahmepunkte dürfen nicht durch Umbenennung
in eine Produktivversion umgangen werden.

---

## 32. Arbeitsanweisung für den Entwicklungsagenten

Arbeite eigenständig und strukturiert.

Analysiere vor Änderungen den vorhandenen Projektstand.

Lies den Masterprompt und die relevanten projektspezifischen Skills.

Erstelle eine Anforderungsmatrix mit eindeutigen IDs.

Pflege für jede Anforderung den tatsächlichen Status:

- Offen
- In Umsetzung
- Implementiert
- Getestet
- Abgenommen
- Blockiert

Entwickle die Software in zusammenhängenden, vollständig
funktionierenden Modulen.

Beginne mit einem durchgängigen Arbeitsablauf:

Windows-Installation
→ Administrator einrichten
→ Kunde anlegen
→ Erstaufnahme durchführen
→ Standort und Gebäude anlegen
→ Anlagen erfassen
→ Messstellen anlegen
→ Dokumente hinterlegen
→ KI-Nachbearbeitung
→ Energiebilanz
→ Maßnahmenplan
→ Kundenbericht
→ Angebot
→ Rechnung
→ Zahlungseingang
→ Datensicherung

Erweitere anschließend alle Module auf den vollständigen
Funktionsumfang dieses Masterprompts.

Vermeide unnötige Rückfragen bei technischen Routineentscheidungen.

Triff nachvollziehbare technische Entscheidungen und
dokumentiere diese.

Stelle keine Funktion als fertig dar, wenn sie lediglich
visuell vorhanden ist.

Erhalte bereits funktionierende Module bei Erweiterungen.

Führe nach Änderungen die relevanten Regressionstests aus.

Beschädige oder lösche keine bestehenden Kundendaten.

Veröffentliche keine Kundendaten, Zugangsdaten oder
Produktivdaten im Repository.

Verwende ausschließlich synthetische Testdaten für
automatisierte Entwicklungs- und Demonstrationstests.

Das Ziel ist eine wartbare, sichere und dauerhaft kommerziell
einsetzbare Energieberatungssoftware.