# Anforderungsmatrix · 0.3

IDs entsprechen den Startzeilen in [Auftrag](Auftrag.md). Aufzählungen werden einzeln geführt. „Getestet“ bezeichnet den in der [Prüfdokumentation](../README.md) beschriebenen Umfang. „Offen“ umfasst auch noch nicht nachgewiesene Teilkriterien. Windows und lokales Modell fehlen für die blockierten Prüfungen. Keine Abnahme.

ID | Anforderung | Status
---|---|---
EM-0001 | MASTERPROMPT – ENERGIEMANAGER DESKTOP | In Umsetzung
EM-0003 | 1. Projektauftrag | In Umsetzung
EM-0005 | Entwickle eine professionelle, produktiv einsetzbare Energie- und Effizienzmanagementsoftware für Windows. | In Umsetzung
EM-0008 | Projektname: Energiemanager Desktop Produktname: SysDatIQ Energiemanager | Offen
EM-0011 | Die Software dient einem selbstständigen Energieberater zur strukturierten Aufnahme, Analyse, Optimierung und langfristigen Betreuung von gewerblichen und industriellen Kunden. | Offen
EM-0015 | Das bisherige Projekt Petzi2712/Energiemanager in Version 0.8 dient als funktionale Referenz. | Implementiert
EM-0018 | Das neue Projekt wird eigenständig entwickelt. | Implementiert
EM-0020 | Bestehende sinnvolle Funktionen sind zu übernehmen und weiterzuentwickeln. | Offen
EM-0023 | Technische Entscheidungen dürfen grundlegend verbessert werden. | Offen
EM-0025 | Die Software soll langfristig kommerziell eingesetzt werden können. | Offen
EM-0027 | Entwickle eine vollständige Anwendung mit realen Funktionen, persistenter Datenhaltung, Fehlerbehandlung und automatisierten Tests. | Offen
EM-0030 | Keine funktionslosen Schaltflächen. | Offen
EM-0031 | Keine simulierten produktiven Funktionen. | Offen
EM-0032 | Keine erfundenen Analyseergebnisse. | Offen
EM-0033 | Keine fest eingebauten Beispieldaten im Produktivbetrieb. | Offen
EM-0034 | Keine Freigabe als Produktivversion ohne bestandene Abnahmetests. | Implementiert
EM-0036 | Die gesamte Benutzeroberfläche ist deutschsprachig. | Offen
EM-0040 | 2. Geschäftliches Ziel | In Umsetzung
EM-0042 | Die Software soll den vollständigen Arbeitsprozess eines Energieberaters digital unterstützen. | Offen
EM-0045 | Der Energieberater besucht einen Betrieb und führt innerhalb von maximal vier Stunden eine strukturierte Erstaufnahme durch. | Offen
EM-0048 | Anschließend übernimmt ein integrierter KI-Assistent wesentliche Teile der Nachbearbeitung. | Offen
EM-0051 | Die Software unterstützt folgende Dienstleistungen: | Offen
EM-0053 | Energieberatung | Offen
EM-0054 | Energieverbrauchsanalyse | Offen
EM-0055 | Effizienzberatung | Offen
EM-0056 | Energiecontrolling | Offen
EM-0057 | Technische Bestandsaufnahme | Offen
EM-0058 | Wirtschaftlichkeitsberechnungen | Offen
EM-0059 | Maßnahmenplanung | Offen
EM-0060 | Investitionsplanung | Offen
EM-0061 | Laufendes Energiemonitoring | Offen
EM-0062 | Wiederkehrende Kundenberichte | Offen
EM-0063 | Kaufmännische Abwicklung eigener Dienstleistungen | Offen
EM-0065 | Die Anwendung soll den manuellen Verwaltungsaufwand reduzieren und die Betreuung vieler Kunden ermöglichen. | Offen
EM-0068 | Einmal erfasste Informationen sollen in allen relevanten Modulen wiederverwendet werden. | Offen
EM-0071 | Doppelte Dateneingaben sind zu vermeiden. | Offen
EM-0075 | 3. Technische Grundanforderungen | In Umsetzung
EM-0077 | Die Anwendung muss lokal auf Windows 11 installierbar sein. | Offen
EM-0079 | Anforderungen: | Offen
EM-0081 | Eigenständige Windows-Anwendung | Implementiert
EM-0082 | Installationsprogramm als EXE oder MSI | Implementiert
EM-0083 | Start über Desktop-Verknüpfung | Implementiert
EM-0084 | Kein Docker-Zwang | Implementiert
EM-0085 | Kein manuell zu startender Webserver | Implementiert
EM-0086 | Kein dauerhaft geöffnetes Terminal | Implementiert
EM-0087 | Keine zwingende Internetverbindung für Kernfunktionen | Implementiert
EM-0088 | Lokale Datenbank | Getestet
EM-0089 | Lokale Dokumentenablage | Getestet
EM-0090 | Automatische Datensicherung | In Umsetzung
EM-0091 | Wiederherstellungsfunktion | In Umsetzung
EM-0092 | Sichere Aktualisierungsfunktion | In Umsetzung
EM-0093 | Datenübernahme aus vorherigen Versionen | Offen
EM-0094 | Trennung von Programmdateien und Kundendaten | Implementiert
EM-0095 | Unterstützung mehrerer Bildschirmauflösungen | In Umsetzung
EM-0096 | Unterstützung von Touchbedienung | In Umsetzung
EM-0097 | Mehrkundenfähigkeit | Getestet
EM-0098 | Erweiterbare Schnittstellen | In Umsetzung
EM-0099 | Vorbereitete Mehrbenutzerfähigkeit | Offen
EM-0101 | Die Anwendung soll auch während eines Kundentermins ohne Internetzugang vollständig zur Datenerfassung verwendbar sein. | Offen
EM-0104 | Für die technische Umsetzung wird folgende Architektur bevorzugt: | Offen
EM-0106 | C# mit einer unterstützten .NET-LTS-Version | Offen
EM-0107 | Windows-Desktopoberfläche mit WPF oder WebView2 | Getestet
EM-0108 | Wiederverwendung geeigneter React- und TypeScript-Komponenten aus Version 0.8 | Offen
EM-0110 | SQLite für den lokalen Einzelplatzbetrieb | Offen
EM-0111 | Abstraktion der Datenhaltung für spätere Serverdatenbanken | Offen
EM-0112 | Entity Framework Core | Offen
EM-0113 | Modularer Aufbau | Offen
EM-0114 | Lokaler Hintergrunddienst für geplante Aufgaben | Offen
EM-0115 | Verschlüsselte Speicherung von Zugangsdaten über Windows | Offen
EM-0116 | Versionsgeführte Datenbankmigrationen | Offen
EM-0118 | Technische Alternativen sind zulässig, wenn sie nachweislich besser zum Einsatzzweck passen. | Offen
EM-0121 | Verwende gepflegte, kommerziell nutzbare Bibliotheken. | Offen
EM-0122 | Prüfe Lizenzen und Sicherheitsrisiken vor der Integration. | Offen
EM-0126 | 4. Design und Bedienphilosophie | In Umsetzung
EM-0128 | Die Bedienung soll sich an der intuitiven Interviewführung moderner Steuersoftware wie WISO orientieren. | Offen
EM-0131 | Übernimm die Bedienprinzipien und entwickle ein eigenständiges Erscheinungsbild. | Offen
EM-0134 | Die Software soll den Bediener aktiv durch seine Aufgaben führen. | Offen
EM-0136 | Gestaltungsgrundsätze: | Offen
EM-0138 | Modernes und hochwertiges Erscheinungsbild | Offen
EM-0139 | Ruhige, aufgeräumte Oberfläche | Offen
EM-0140 | Helle und dunkle Darstellung | Offen
EM-0141 | Dezente Farbgestaltung | Offen
EM-0142 | Klare Informationshierarchie | Offen
EM-0143 | Gut lesbare Typografie | Offen
EM-0144 | Einheitliche Schaltflächen | Offen
EM-0145 | Aussagekräftige Symbole | Offen
EM-0146 | Klare und verständliche Formulierungen | Offen
EM-0147 | Möglichst wenige gleichzeitig sichtbare Eingabefelder | Offen
EM-0148 | Erweiterte Einstellungen einklappbar | Offen
EM-0149 | Keine unnötigen Dialogfenster | Offen
EM-0150 | Keine überladenen Dashboards | Offen
EM-0151 | Diagramme ohne seitliches Scrollen | Offen
EM-0152 | Tastaturbedienung | Offen
EM-0153 | Gut sichtbare Fokusmarkierungen | Offen
EM-0154 | Eingabehilfen und Beispiele | Offen
EM-0155 | Barrierearme Bedienung | Offen
EM-0156 | Automatisches Zwischenspeichern | Offen
EM-0157 | Verständliche Fehlermeldungen mit Lösungsvorschlägen | Offen
EM-0159 | Jedes relevante Eingabefeld erhält eine kontextbezogene Hilfe. | Offen
EM-0161 | Diese erklärt: | Offen
EM-0163 | Welche Information benötigt wird | Offen
EM-0164 | Warum sie benötigt wird | Offen
EM-0165 | Wo sie zu finden ist | Offen
EM-0166 | Welche Einheit erwartet wird | Offen
EM-0167 | Ein realistisches Eingabebeispiel | Offen
EM-0169 | Die Anwendung soll dem Benutzer jederzeit zeigen: | Offen
EM-0171 | Wo befinde ich mich? | Offen
EM-0172 | Was wurde bereits erledigt? | Offen
EM-0173 | Welche Informationen fehlen? | Offen
EM-0174 | Was ist der nächste sinnvolle Schritt? | Offen
EM-0175 | Welche Aufgaben kann die KI übernehmen? | Offen
EM-0179 | 5. Hauptnavigation | In Umsetzung
EM-0181 | Die linke Seitenleiste enthält folgende Hauptbereiche: | Offen
EM-0183 | 01. Übersicht | Offen
EM-0184 | 02. Kundenverwaltung | Offen
EM-0185 | 03. Erstaufnahme | Offen
EM-0186 | 04. Anlagenkataster | Offen
EM-0187 | 05. Zähleranlagenbaum | Offen
EM-0188 | 06. Fuhrpark | Offen
EM-0189 | 07. Dateneingang | Offen
EM-0190 | 08. Verbrauch und Analyse | In Umsetzung
EM-0191 | 09. Energiekosten | Offen
EM-0192 | 10. KI-Assistent | In Umsetzung
EM-0193 | 11. Maßnahmenmanagement | In Umsetzung
EM-0194 | 12. Berichte | In Umsetzung
EM-0195 | 13. Kaufmännisch | In Umsetzung
EM-0196 | 14. Aufgaben und Termine | In Umsetzung
EM-0197 | 15. Dokumentenverwaltung | Offen
EM-0198 | 16. Änderungsprotokoll | In Umsetzung
EM-0199 | 17. Administration | In Umsetzung
EM-0201 | Die Navigation soll logisch gruppiert und einklappbar sein. | Offen
EM-0203 | Im oberen Bereich befindet sich eine dauerhaft sichtbare Kopfzeile mit: | Offen
EM-0206 | Aktuell ausgewähltem Kunden | Offen
EM-0207 | Kundenauswahl mit Suchfunktion | Offen
EM-0208 | Standortauswahl | Offen
EM-0209 | Schnellzugriff | Offen
EM-0210 | Offenen Aufgaben | Offen
EM-0211 | Benachrichtigungen | Offen
EM-0212 | Angemeldetem Benutzer | Offen
EM-0214 | Die Kopfzeile bleibt beim Scrollen sichtbar. | Offen
EM-0216 | Unten in der Seitenleiste befinden sich: | Offen
EM-0218 | Versionsnummer | Offen
EM-0219 | Einstellungen als Zahnrad | Offen
EM-0220 | Mein Konto | Offen
EM-0221 | Hilfe | Offen
EM-0223 | Das eigene Firmenlogo, der Produktname und der Leitspruch des Anmeldebildschirms müssen administrativ änderbar sein. | Offen
EM-0226 | Standardleitspruch: | Offen
EM-0228 | Energie verstehen. | Offen
EM-0229 | Effizienz gestalten. | Offen
EM-0233 | 6. Dashboard | In Umsetzung
EM-0235 | Das Dashboard besitzt zwei Ansichten. | Offen
EM-0237 | 6.1 Unternehmensübergreifende Übersicht | Offen
EM-0239 | Darstellung aller betreuten Kunden mit: | Offen
EM-0241 | Anzahl aktiver Kunden | Offen
EM-0242 | Laufenden Projekten | Offen
EM-0243 | Offenen Erstaufnahmen | Offen
EM-0244 | Fehlenden Kundendaten | Offen
EM-0245 | Fälligen Zählerablesungen | Offen
EM-0246 | Ausstehenden Angeboten | Offen
EM-0247 | Offenen Rechnungen | Offen
EM-0248 | Überfälligen Zahlungen | Offen
EM-0249 | Geplanten Kundenterminen | Offen
EM-0250 | Offenen Maßnahmen | Offen
EM-0251 | KI-Aufgaben | Offen
EM-0252 | Fehlgeschlagenen Datenimporten | Offen
EM-0253 | Anstehenden Berichten | Offen
EM-0254 | Umsatz des laufenden Jahres | Offen
EM-0255 | Erwarteten wiederkehrenden Einnahmen | Offen
EM-0257 | 6.2 Kundenspezifische Übersicht | Offen
EM-0259 | Darstellung des ausgewählten Kunden mit: | Offen
EM-0261 | Energieverbrauch nach Medium | Offen
EM-0262 | Verbrauch im laufenden Jahr | Offen
EM-0263 | Vergleich zum Vorjahr | Offen
EM-0264 | Energiekosten | Offen
EM-0265 | Lastentwicklung | Offen
EM-0266 | Größten Energieverbrauchern | Offen
EM-0267 | Einsparpotenzialen | Offen
EM-0268 | Umgesetzten Maßnahmen | Offen
EM-0269 | Offenen Maßnahmen | Offen
EM-0270 | Datenqualität | Offen
EM-0271 | Fehlenden Messwerten | Offen
EM-0272 | Nächsten Aufgaben | Offen
EM-0273 | Letztem Kundenkontakt | Offen
EM-0274 | Aktuellen Verträgen | Offen
EM-0276 | Fehlende Daten dürfen nicht als Nullverbrauch angezeigt werden. | Offen
EM-0280 | 7. Kundenverwaltung | In Umsetzung
EM-0282 | Es müssen beliebig viele Kunden innerhalb der technischen Kapazitätsgrenzen verwaltet werden können. | Offen
EM-0285 | Jeder Kunde erhält eine eindeutige interne ID und eine eindeutige, bearbeitbare Kundennummer. | Offen
EM-0288 | Zu erfassen sind: | Offen
EM-0290 | Firmenname | Offen
EM-0291 | Rechtsform | Offen
EM-0292 | Branche | Offen
EM-0293 | Kundennummer | Getestet
EM-0294 | Anschrift | Offen
EM-0295 | Rechnungsanschrift | Offen
EM-0296 | Lieferanschrift | Offen
EM-0297 | Ansprechpartner | Offen
EM-0298 | Geschäftsführung | Offen
EM-0299 | Technischer Ansprechpartner | Offen
EM-0300 | Ansprechpartner Buchhaltung | Offen
EM-0301 | Telefonnummer | Offen
EM-0302 | E-Mail-Adresse | Offen
EM-0303 | Internetseite | Offen
EM-0304 | Umsatzsteuer-ID | Offen
EM-0305 | Zahlungsbedingungen | Offen
EM-0306 | Vertragsbeginn | Offen
EM-0307 | Vertragsende | Offen
EM-0308 | Kündigungsfristen | Offen
EM-0309 | Kundenstatus | Offen
EM-0310 | Mitarbeiteranzahl | Offen
EM-0311 | Betriebszeiten | Offen
EM-0312 | Schichtmodell | Offen
EM-0313 | Produktionskennzahlen | Offen
EM-0314 | Individuelle Notizen | Offen
EM-0315 | Kundenspezifische Dokumente | Offen
EM-0317 | Mehrere Ansprechpartner je Kunde müssen möglich sein. | Offen
EM-0319 | Jeder Kunde besitzt eine eigene digitale Kundenakte. | Offen
EM-0321 | Diese enthält: | Offen
EM-0323 | Stammdaten | Offen
EM-0324 | Technische Anlagen | Offen
EM-0325 | Standorte | Offen
EM-0326 | Gebäude | Offen
EM-0327 | Messstellen | Offen
EM-0328 | Fahrzeuge | Offen
EM-0329 | Energiedaten | Offen
EM-0330 | Energieverträge | Offen
EM-0331 | Versorgerrechnungen | Offen
EM-0332 | Dokumente | Offen
EM-0333 | Gesprächsnotizen | Offen
EM-0334 | Aufgaben | Offen
EM-0335 | Maßnahmen | Offen
EM-0336 | Angebote | Offen
EM-0337 | Ausgangsrechnungen | Offen
EM-0338 | Zahlungseingänge | Getestet
EM-0339 | Berichte | Offen
EM-0340 | Änderungshistorie | Offen
EM-0342 | Kundendaten müssen logisch und zugriffsseitig vollständig voneinander getrennt sein. | Offen
EM-0347 | 8. Geführte Erstaufnahme | In Umsetzung
EM-0349 | Die Erstaufnahme ist eines der wichtigsten Module der Software. | Offen
EM-0351 | Beim Anlegen eines Kunden wird angeboten: | Offen
EM-0353 | Geführte Erstaufnahme beginnen | Offen
EM-0354 | Kunden manuell anlegen | Offen
EM-0355 | Vorhandene Kundendaten importieren | Offen
EM-0356 | Gespeicherte Aufnahme fortsetzen | Offen
EM-0358 | Die geführte Aufnahme funktioniert wie ein interaktives Interview. | Offen
EM-0360 | Sie wird dynamisch an den jeweiligen Betrieb angepasst. | Offen
EM-0362 | Ein Bürogebäude benötigt andere Fragen als ein Metallbetrieb, eine Werkstatt, ein Hotel oder ein produzierendes Unternehmen. | Offen
EM-0365 | 8.1 Zeitmanagement | In Umsetzung
EM-0367 | Standardzeitbudget für einen Kundentermin sind 240 Minuten. | Implementiert
EM-0369 | Vorgesehene Aufteilung: | Offen
EM-0371 | Unternehmen und Ansprechpartner – 15 Minuten | Offen
EM-0372 | Standorte und Gebäude – 30 Minuten | Offen
EM-0373 | Zähler und Energieversorgung – 75 Minuten | Offen
EM-0374 | Anlagen und Verbraucher – 60 Minuten | Offen
EM-0375 | Abschluss und Übergabe – 30 Minuten | Offen
EM-0376 | Zeitreserve – 30 Minuten | Offen
EM-0378 | Die Software zeigt: | Offen
EM-0380 | Verstrichene Zeit | Offen
EM-0381 | Verbleibende Zeit | Offen
EM-0382 | Aktuellen Aufnahmeschritt | Offen
EM-0383 | Bereits bearbeitete Kapitel | Offen
EM-0384 | Offene Punkte | Offen
EM-0385 | Empfohlene nächste Tätigkeit | Offen
EM-0387 | Bei knapper Zeit werden wichtige Erfassungen priorisiert. | Offen
EM-0389 | Spätestens 30 Minuten vor Ablauf soll der Abschluss empfohlen werden. | Offen
EM-0391 | Die Software darf Eingaben nach Ablauf nicht sperren oder verwerfen. | Offen
EM-0393 | 8.2 Bedienung | Offen
EM-0395 | Jeder Abschnitt bietet: | Offen
EM-0397 | Zurück | Offen
EM-0398 | Speichern und weiter | Offen
EM-0399 | Später ergänzen | Offen
EM-0400 | Nicht vorhanden | Offen
EM-0401 | Unbekannt | Offen
EM-0402 | Dokument hinzufügen | Offen
EM-0403 | Foto hinzufügen | Offen
EM-0404 | Sprachnotiz hinzufügen | Offen
EM-0405 | KI-Nachbearbeitung vormerken | Offen
EM-0406 | Aufnahme pausieren | Offen
EM-0408 | Unbekannt, nicht vorhanden und der Zahlenwert Null müssen fachlich unterschiedlich behandelt werden. | Offen
EM-0411 | Alle bestätigten Eingaben werden automatisch gespeichert. | Offen
EM-0413 | Nach einem Programmabbruch muss die Aufnahme ohne Datenverlust ab dem letzten gespeicherten Stand fortgesetzt werden können. | Offen
EM-0416 | 8.3 Dynamische Fragen | Offen
EM-0418 | Beispiel Beleuchtung: | Offen
EM-0420 | Welche Beleuchtungsart ist vorhanden? | Offen
EM-0421 | Wie viele Leuchten sind installiert? | Offen
EM-0422 | Welche elektrische Systemleistung besitzt eine Leuchte? | Offen
EM-0423 | Wie lange ist die Beleuchtung eingeschaltet? | Offen
EM-0424 | Gibt es Bewegungsmelder? | Offen
EM-0425 | Gibt es Tageslichtsteuerung? | Offen
EM-0426 | Ist bereits LED-Technik installiert? | Offen
EM-0427 | Sind technische Daten oder Fotos vorhanden? | Offen
EM-0429 | Bereits beantwortete oder irrelevante Fragen werden übersprungen. | Offen
EM-0431 | Die Aufnahme erfasst vorrangig Informationen, die vor Ort tatsächlich benötigt werden. | Offen
EM-0434 | Informationen aus Rechnungen, Typenschildern und Dokumenten können im Nachgang durch die KI ergänzt werden. | Offen
EM-0437 | 8.4 Abschluss | Offen
EM-0439 | Zum Ende der Aufnahme erstellt die Software: | Offen
EM-0441 | Aufnahmeprotokoll | Offen
EM-0442 | Liste vorhandener Anlagen | Offen
EM-0443 | Liste vorhandener Messstellen | Offen
EM-0444 | Liste fehlender Unterlagen | Offen
EM-0445 | Offene Fragen | Offen
EM-0446 | Aufgaben für den Energieberater | Offen
EM-0447 | Aufgaben für den Kunden | Offen
EM-0448 | Vorgeschlagenen nächsten Termin | Offen
EM-0449 | Arbeitsauftrag für die KI-Nachbearbeitung | Offen
EM-0453 | 9. Anlagenkataster | In Umsetzung
EM-0455 | Das Anlagenkataster bildet die installierte technische Infrastruktur eines Kunden hierarchisch ab. | Offen
EM-0458 | Grundstruktur: | Offen
EM-0460 | Kunde Standort Gebäude Etage Bereich Anlage Unteranlage Verbraucher | Offen
EM-0469 | Nicht jede Hierarchieebene muss genutzt werden. | Offen
EM-0471 | Außenanlagen können direkt einem Standort zugeordnet werden. | Offen
EM-0473 | Messstellen werden im Zähleranlagenbaum verwaltet. | Offen
EM-0474 | Im Anlagenkataster sind technische Verknüpfungen zu ihnen möglich. | Offen
EM-0476 | Folgende Anlagenkategorien sind mindestens vorzusehen: | Offen
EM-0478 | Beleuchtung | Offen
EM-0479 | Elektromotoren | Offen
EM-0480 | Maschinen | Offen
EM-0481 | Produktionsanlagen | Offen
EM-0482 | Fördertechnik | Offen
EM-0483 | Druckluftanlagen | Offen
EM-0484 | Pumpen | Offen
EM-0485 | Lüftungsanlagen | Offen
EM-0486 | Klimaanlagen | Offen
EM-0487 | Kälteanlagen | Offen
EM-0488 | Heizungsanlagen | Offen
EM-0489 | Wärmepumpen | Offen
EM-0490 | Warmwasserbereitung | Offen
EM-0491 | Prozesswärme | Offen
EM-0492 | Dampfanlagen | Offen
EM-0493 | Absauganlagen | Offen
EM-0494 | Schweißtechnik | Offen
EM-0495 | Trocknungsanlagen | Offen
EM-0496 | Öfen | Offen
EM-0497 | Transformatoren | Offen
EM-0498 | Schaltanlagen | Offen
EM-0499 | EDV-Technik | Offen
EM-0500 | Serverräume | Offen
EM-0501 | USV-Anlagen | Offen
EM-0502 | Ladeinfrastruktur | Offen
EM-0503 | Photovoltaikanlagen | Offen
EM-0504 | Batteriespeicher | Offen
EM-0505 | Blockheizkraftwerke | Offen
EM-0506 | Windkraftanlagen | Offen
EM-0507 | Notstromaggregate | Offen
EM-0508 | Sonstige Verbraucher | Offen
EM-0509 | Individuelle Anlagenkategorien | Offen
EM-0511 | Jede Anlage besitzt je nach Kategorie geeignete Attribute: | Offen
EM-0513 | ID | Offen
EM-0514 | Bezeichnung | Offen
EM-0515 | Hersteller | Offen
EM-0516 | Typ | Offen
EM-0517 | Seriennummer | Offen
EM-0518 | Baujahr | Offen
EM-0519 | Anzahl | Offen
EM-0520 | Anschlussleistung | Offen
EM-0521 | Elektrische Aufnahmeleistung | Offen
EM-0522 | Nutzleistung | Offen
EM-0523 | Wirkungsgrad | Offen
EM-0524 | Betriebsstunden | Offen
EM-0525 | Betriebszeiten | Offen
EM-0526 | Auslastung | Offen
EM-0527 | Gleichzeitigkeitsfaktor | Offen
EM-0528 | Energieart | Offen
EM-0529 | Jahresverbrauch | Offen
EM-0530 | Messwertquelle | Offen
EM-0531 | Wartungszustand | Offen
EM-0532 | Technischer Zustand | Offen
EM-0533 | Wartungsintervall | Offen
EM-0534 | Standort | Offen
EM-0535 | Zugeordnete Messstelle | Offen
EM-0536 | Fotos | Offen
EM-0537 | Dokumente | Offen
EM-0538 | Bemerkungen | Offen
EM-0540 | Einträge müssen erstellt, bearbeitet, verschoben, kopiert, archiviert und gelöscht werden können. | Offen
EM-0543 | Das Kopieren kompletter Unterstrukturen muss möglich sein. | Offen
EM-0545 | Beim Kopieren werden neue IDs erzeugt. | Offen
EM-0546 | Messwerte und individuelle Nachweise werden nicht unkontrolliert übernommen. | Offen
EM-0551 | 10. Theoretische Energiebilanz | In Umsetzung
EM-0553 | Für jeden Kunden, Standort und jedes Gebäude wird automatisch eine theoretische Energiebilanz erstellt. | In Umsetzung
EM-0556 | Grundformel für elektrische Verbraucher: | Offen
EM-0558 | Jahresenergie in kWh = Anzahl × elektrische Aufnahmeleistung in kW × jährliche Betriebsstunden × mittlerer Lastfaktor | Getestet
EM-0562 | Weitere Faktoren dürfen nur berücksichtigt werden, wenn sie fachlich erforderlich und dokumentiert sind. | Offen
EM-0565 | Bei bereits angegebenen jährlichen Betriebsstunden dürfen Betriebstage nicht erneut multipliziert werden. | Offen
EM-0568 | Direkt dokumentierte Jahresverbräuche können gegenüber einer rechnerischen Schätzung priorisiert werden. | Offen
EM-0571 | Übergeordnete und untergeordnete Verbraucher dürfen nicht doppelt bilanziert werden. | Offen
EM-0574 | Energieerzeugung, Speicherung, Netzbezug, Einspeisung und Energieverbrauch sind getrennt darzustellen. | Offen
EM-0577 | Die Darstellung umfasst: | Offen
EM-0579 | Gesamtbilanz des Kunden | Offen
EM-0580 | Einzelbilanz jedes Standortes | Offen
EM-0581 | Einzelbilanz jedes Gebäudes | Offen
EM-0582 | Bilanz nach Anlagenkategorie | Offen
EM-0583 | Bilanz nach Energieart | Offen
EM-0584 | Rangliste der größten Verbraucher | Offen
EM-0585 | Vergleich theoretischer und gemessener Werte | Offen
EM-0586 | Nicht zugeordnete Energiemengen | Offen
EM-0587 | Datenqualität und Berechnungsgrundlagen | Offen
EM-0589 | Standarddarstellung ist ein Ringdiagramm. | Offen
EM-0591 | Weitere Darstellungen: | Offen
EM-0593 | Kreisdiagramm | Offen
EM-0594 | Balkendiagramm | Offen
EM-0595 | Säulendiagramm | Offen
EM-0596 | Gestapeltes Diagramm | Offen
EM-0597 | Sankey-Diagramm | Offen
EM-0598 | Tabellenansicht | Offen
EM-0600 | Die Gebäudediagramme werden übersichtlich nebeneinander und bei Platzmangel in weiteren Zeilen angeordnet. | Offen
EM-0603 | Für jede Komponente kann ein individuelles Einsparszenario in Prozent oder absoluten Energiemengen hinterlegt werden. | Offen
EM-0606 | Jedes Szenario erhält: | Offen
EM-0608 | Ausgangsverbrauch | Offen
EM-0609 | Angenommene Einsparung | Offen
EM-0610 | Errechneten Zielverbrauch | Offen
EM-0611 | Energieeinsparung | Offen
EM-0612 | Kosteneinsparung | Offen
EM-0613 | Berechnungsgrundlage | Offen
EM-0614 | Investitionskosten | Offen
EM-0615 | Umsetzungsstatus | Offen
EM-0616 | Checkbox Maßnahme umgesetzt | Offen
EM-0617 | Umsetzungsdatum | Offen
EM-0618 | Freitext | Offen
EM-0619 | PDF-Nachweise | Offen
EM-0623 | 11. Zähleranlagenbaum | In Umsetzung
EM-0625 | Der Zähleranlagenbaum ist unabhängig vom Anlagenkataster. | Offen
EM-0627 | Er muss hierarchisch und frei konfigurierbar sein. | Offen
EM-0629 | Beispiel: | Offen
EM-0631 | Kunde Standort Strom Hauptzähler Produktion Maschine 1 Maschine 2 Verwaltung Beleuchtung Ladeinfrastruktur Gas Hauptzähler Wasser Hauptzähler Photovoltaik Erzeugung Einspeisung | Offen
EM-0646 | Administratoren können die Hierarchie per Drag-and-drop und alternativ per Tastatur oder Dialog verändern. | Offen
EM-0649 | Zyklische Verknüpfungen und fachlich unzulässige Zuordnungen sind zu verhindern. | Offen
EM-0652 | Unterscheide fachlich zwischen: | Offen
EM-0654 | Messstelle | Offen
EM-0655 | Physischem Messgerät | Offen
EM-0656 | Geräteeinbau | Offen
EM-0657 | Zählerregister | Offen
EM-0658 | Messwert | Offen
EM-0659 | Verbrauch | Offen
EM-0660 | Hierarchischer Zuordnung | Offen
EM-0662 | Ein Zählerwechsel darf die Verbrauchshistorie nicht zerstören. | Offen
EM-0664 | Zu erfassende Angaben: | Offen
EM-0666 | ID Messstelle | Offen
EM-0667 | Bezeichnung | Offen
EM-0668 | Zählernummer | Offen
EM-0669 | Hersteller | Offen
EM-0670 | Gerätetyp | Offen
EM-0671 | Seriennummer | Offen
EM-0672 | Medium | Offen
EM-0673 | Einheit | Offen
EM-0674 | Einbauort | Offen
EM-0675 | Einbaudatum | Offen
EM-0676 | Ausbaudatum | Offen
EM-0677 | Wandlerfaktor | Getestet
EM-0678 | Nachkommastellen | Offen
EM-0679 | Zählerüberlauf | Offen
EM-0680 | Messrichtung | Offen
EM-0681 | Ableseintervall | Offen
EM-0682 | Verantwortlicher | Offen
EM-0683 | Optionaler Grenzwert | Offen
EM-0684 | Kommunikationsart | Offen
EM-0685 | API-Zuordnung | Offen
EM-0686 | Fotos und Dokumente | Offen
EM-0688 | Unterstützte Medien: | Offen
EM-0690 | Strom | Offen
EM-0691 | Erdgas | Offen
EM-0692 | Wasser | Offen
EM-0693 | Wärme | Offen
EM-0694 | Kälte | Offen
EM-0695 | Heizöl | Offen
EM-0696 | Flüssiggas | Offen
EM-0697 | Druckluft | Offen
EM-0698 | Dampf | Offen
EM-0699 | Eigenstromerzeugung | Offen
EM-0700 | Einspeisung | Offen
EM-0701 | Individuelle Medien | Offen
EM-0703 | Bei Auswahl der obersten Ebene wird der Gesamtverbrauch nach Medium angezeigt. | Offen
EM-0706 | Unterzähler dürfen nicht zusätzlich zu ihren bereits enthaltenen Hauptzählern summiert werden. | In Umsetzung
EM-0709 | Jede Messstellenkachel zeigt: | Offen
EM-0711 | Aktuellen Zählerstand | Implementiert
EM-0712 | Datum der letzten Ablesung | Implementiert
EM-0713 | Tatsächlich ermittelten Verbrauch im laufenden Jahr | Offen
EM-0714 | Datenqualität | Offen
EM-0715 | Nächste fällige Ablesung | Offen
EM-0717 | Die Ansicht enthält zuerst Verbrauch und Unterzählerbilanz. | Offen
EM-0718 | Darunter folgt die Ablesehistorie. | Offen
EM-0722 | 12. Messwertverwaltung | In Umsetzung
EM-0724 | Messwerte können erfasst werden über: | Offen
EM-0726 | Manuelle Eingabe | Implementiert
EM-0727 | Excel-Import | Offen
EM-0728 | CSV-Import | Getestet
EM-0729 | E-Mail-Eingang | Offen
EM-0730 | REST-API | Offen
EM-0731 | Foto und KI-Erkennung | Offen
EM-0732 | Spätere automatische Messsysteme | Offen
EM-0734 | Jeder Messwert speichert: | Offen
EM-0736 | Kunden-ID | Getestet
EM-0737 | Messstellen-ID | Getestet
EM-0738 | Geräte-ID | Getestet
EM-0739 | Zeitpunkt | Getestet
EM-0740 | Zeitzone | In Umsetzung
EM-0741 | Zählerstand | Getestet
EM-0742 | Einheit | Getestet
EM-0743 | Herkunft | Getestet
EM-0744 | Importzeitpunkt | Implementiert
EM-0745 | Erfassenden Benutzer oder Dienst | Implementiert
EM-0746 | Prüfstatus | Offen
EM-0747 | Dokumentennachweis | Offen
EM-0748 | Änderungshistorie | Offen
EM-0750 | Die Ablesehistorie wird kompakt dargestellt. | Offen
EM-0752 | Maximal 15 Einträge pro Seite | Implementiert
EM-0753 | Frei definierbarer Zeitraum | Offen
EM-0754 | Sortierung | Offen
EM-0755 | Filterung | Offen
EM-0756 | Suchfunktion | Offen
EM-0757 | Nachweise erst nach dem Aufklappen sichtbar | Offen
EM-0759 | Verbrauchsberechnung: | Offen
EM-0761 | Verbrauch = Differenz der Zählerstände × gültiger Wandlerfaktor | Getestet
EM-0764 | Gerätewechsel, Zählerüberläufe und Änderungen am Messkonzept müssen zeitlich korrekt berücksichtigt werden. | Offen
EM-0767 | Eine einzelne Ablesung stellt noch keinen Verbrauch dar. | Getestet
EM-0769 | WICHTIG: | Offen
EM-0771 | Es darf keine automatische Sperre aufgrund eines historischen Medianwertes oder eines statistisch ungewöhnlichen Verbrauchs geben. | Getestet
EM-0774 | Eine verbindliche Grenzwertprüfung erfolgt ausschließlich, wenn ein Grenzwert ausdrücklich konfiguriert wurde. | Offen
EM-0777 | Statistische Auffälligkeiten dürfen als unverbindliche Hinweise in der Analyse erscheinen. | Offen
EM-0780 | Technisch ungültige Daten und unklare Gerätezuordnungen müssen weiterhin geprüft werden. | Offen
EM-0785 | 13. Verbrauchsanalyse | In Umsetzung
EM-0787 | Standardzeitraum sind die letzten 30 Tage. | Offen
EM-0789 | Die zeitliche Aggregation ist umschaltbar: | Offen
EM-0791 | Stunden bei geeigneter Datenbasis | Offen
EM-0792 | Tage | Offen
EM-0793 | Wochen | Offen
EM-0794 | Monate | Offen
EM-0795 | Quartale | Offen
EM-0796 | Jahre | Offen
EM-0797 | Benutzerdefinierter Zeitraum | Offen
EM-0799 | Konfiguration einklappbar gestalten. | Offen
EM-0801 | Beginn und Ende müssen korrekt vorbelegt sein. | Offen
EM-0803 | Zeitzonen und Sommerzeitwechsel berücksichtigen. | Offen
EM-0805 | Erforderliche Funktionen: | Offen
EM-0807 | Hauptzählerverbrauch | Offen
EM-0808 | Unterzählerverbrauch | Offen
EM-0809 | Differenzverbrauch | Offen
EM-0810 | Nicht erfasste Energiemengen | Offen
EM-0811 | Periodenvergleich | Offen
EM-0812 | Vorjahresvergleich | Offen
EM-0813 | Grundlastanalyse | Offen
EM-0814 | Spitzenlastanalyse bei ausreichender Messauflösung | Offen
EM-0815 | Trendanalyse | Offen
EM-0816 | Verbrauchsprognose | Offen
EM-0817 | Vergleich mehrerer Standorte | Offen
EM-0818 | Vergleich mehrerer Gebäude | Offen
EM-0819 | Temperaturbereinigung bei geeigneten Daten | Offen
EM-0820 | Produktionsbereinigung | Offen
EM-0821 | Darstellung von Datenlücken | In Umsetzung
EM-0823 | Berechnete Verteilungen zwischen zwei Ablesungen sind als Schätzungen zu kennzeichnen. | Offen
EM-0826 | Messwerte, Schätzwerte und Prognosen müssen jederzeit unterscheidbar bleiben. | Offen
EM-0831 | 14. Excel- und Dateiimport | In Umsetzung
EM-0833 | Unterstützte Dateiformate: | Offen
EM-0835 | XLSX | Offen
EM-0836 | XLSM | Offen
EM-0837 | CSV | Offen
EM-0838 | ZIP mit zulässigen Importdateien | Offen
EM-0840 | Für jeden definierten Zähler wird automatisch eine Excel-Ablesevorlage generiert. | Offen
EM-0843 | Der Kunde darf ausschließlich folgende Bereiche bearbeiten: | Offen
EM-0845 | Ablesedatum | Offen
EM-0846 | Uhrzeit | Offen
EM-0847 | Zählerstand | Offen
EM-0849 | Mehrere Ablesungen je Datei müssen möglich sein. | In Umsetzung
EM-0851 | Alle übrigen Angaben werden aus der Software übernommen und gegen unbeabsichtigte Änderungen geschützt. | Offen
EM-0854 | Die Zuordnung muss serverseitig beziehungsweise innerhalb der lokalen Fachlogik überprüfbar sein. | Offen
EM-0857 | Funktionen: | Offen
EM-0859 | Einzelvorlage herunterladen | Offen
EM-0860 | Massendownload | Offen
EM-0861 | Einzelimport | Offen
EM-0862 | Massenimport | Offen
EM-0863 | Importvorschau | Offen
EM-0864 | Fehlerübersicht | Offen
EM-0865 | Duplikatprüfung | Offen
EM-0866 | Importprotokoll | Offen
EM-0867 | Wiederholbarer Import ohne Doppelerfassung | Getestet
EM-0868 | Rücknahme über protokollierte Korrekturen | Offen
EM-0870 | Makros aus XLSM-Dateien werden niemals ausgeführt. | Offen
EM-0874 | 15. Automatischer Dateneingang | Offen
EM-0876 | E-Mail und API gehören zum verbindlichen Funktionsumfang der ersten Produktivversion. | Offen
EM-0879 | 15.1 E-Mail | Offen
EM-0881 | Unterstütze konfigurierbare Postfächer über geeignete Schnittstellen wie Microsoft Graph und IMAP mit sicherer Authentifizierung. | Offen
EM-0885 | Mögliche Eingangsdaten: | Offen
EM-0887 | Excel-Ableselisten | Offen
EM-0888 | CSV-Dateien | Offen
EM-0889 | PDF-Rechnungen | Offen
EM-0890 | Zählerfotos | Offen
EM-0891 | Strukturierte E-Mail-Inhalte | Offen
EM-0892 | Sonstige freigegebene Kundendokumente | Offen
EM-0894 | Ablauf: | Offen
EM-0896 | 1. Nachricht abrufen | In Umsetzung
EM-0897 | 2. Absender und Zuordnung prüfen | In Umsetzung
EM-0898 | 3. Anhänge sicher analysieren | In Umsetzung
EM-0899 | 4. Kundenbezug feststellen | In Umsetzung
EM-0900 | 5. Messstelle identifizieren | In Umsetzung
EM-0901 | 6. Werte extrahieren | In Umsetzung
EM-0902 | 7. Plausibilität prüfen | In Umsetzung
EM-0903 | 8. Duplikate erkennen | In Umsetzung
EM-0904 | 9. Eindeutige Werte gemäß Freigaberegel übernehmen | In Umsetzung
EM-0905 | 10. Unsichere Werte zur Prüfung vorlegen | In Umsetzung
EM-0906 | 11. Verarbeitung protokollieren | In Umsetzung
EM-0908 | Der Absender allein gilt nicht als ausreichender Nachweis für eine autorisierte Datenübermittlung. | Offen
EM-0911 | 15.2 API | Offen
EM-0913 | Implementiere eine dokumentierte REST-API und eine konfigurierbare Schnittstelle zum Abruf externer Kunden-APIs. | Offen
EM-0916 | Funktionen: | Offen
EM-0918 | Kundenspezifische Zugangsdaten | Offen
EM-0919 | Getrennte Berechtigungen | Offen
EM-0920 | Authentifizierung | Offen
EM-0921 | Verschlüsselte Übertragung | Offen
EM-0922 | Widerruf von Zugängen | Offen
EM-0923 | Idempotente Verarbeitung | Offen
EM-0924 | Einzelmesswerte | Offen
EM-0925 | Sammelübertragung | Offen
EM-0926 | JSON-Daten | Offen
EM-0927 | Zeitreihen | Offen
EM-0928 | Fehlerantworten | Offen
EM-0929 | Importprotokoll | Offen
EM-0930 | OpenAPI-Dokumentation | Offen
EM-0932 | Die lokale Windows-Anwendung darf nicht automatisch ungeschützt aus dem Internet erreichbar werden. | Offen
EM-0935 | Für extern eingehende Daten sind sichere Übertragungswege wie VPN, authentifizierte Abrufdienste oder ein abgesicherter Vermittlungsdienst vorzusehen. | Offen
EM-0939 | Bei ausgeschaltetem Rechner müssen später abrufbare Daten nachgeholt werden können. | Offen
EM-0944 | 16. Integrierter KI-Assistent | In Umsetzung
EM-0946 | Die Software besitzt einen zentralen KI-Assistenten. | Offen
EM-0948 | Dieser ist in allen relevanten Modulen erreichbar. | Offen
EM-0950 | Betriebsarten: | Offen
EM-0952 | 1. Lokales KI-Modell | In Umsetzung
EM-0953 | 2. Cloud-KI nach ausdrücklicher Kundenfreigabe | In Umsetzung
EM-0954 | 3. Auswahl je Kunde und Aufgabe | In Umsetzung
EM-0956 | Standardmäßig wird die lokale Verarbeitung verwendet. | Offen
EM-0958 | Die Architektur muss unterschiedliche KI-Anbieter und Modelle über austauschbare Schnittstellen unterstützen. | Offen
EM-0961 | Mögliche Anbindungen: | Offen
EM-0963 | Ollama | Offen
EM-0964 | LM Studio | Offen
EM-0965 | OpenAI API | Offen
EM-0966 | Weitere kompatible Modellanbieter | Offen
EM-0968 | Die Kernsoftware muss auch ohne verfügbares KI-Modell vollständig zur manuellen Bearbeitung nutzbar bleiben. | Offen
EM-0971 | 16.1 Aufgaben des KI-Assistenten | Offen
EM-0973 | Dokumentenanalyse | Offen
EM-0974 | Rechnungsanalyse | Offen
EM-0975 | Typenschilderkennung | Offen
EM-0976 | Fotoauswertung | Offen
EM-0977 | Verarbeitung von Sprachnotizen | Offen
EM-0978 | Strukturierung von Gesprächsnotizen | Offen
EM-0979 | Ergänzung technischer Anlagendaten | Offen
EM-0980 | Prüfung auf fehlende Informationen | Offen
EM-0981 | Erkennung widersprüchlicher Angaben | Offen
EM-0982 | Analyse von Verbrauchsveränderungen | Offen
EM-0983 | Erkennung möglicher Einsparpotenziale | Offen
EM-0984 | Erstellung von Maßnahmenvorschlägen | Offen
EM-0985 | Erstellung von Wirtschaftlichkeitsentwürfen | Offen
EM-0986 | Erstellung von Kundenberichten | Offen
EM-0987 | Erstellung von E-Mail-Entwürfen | Offen
EM-0988 | Erstellung von Aufgaben | Offen
EM-0989 | Vorbereitung des nächsten Kundentermins | Offen
EM-0991 | 16.2 KI-Arbeitsauftrag nach der Erstaufnahme | Offen
EM-0993 | Nach Abschluss eines Kundentermins kann der Benutzer die KI-Nachbearbeitung starten. | Offen
EM-0996 | Der Assistent soll: | Offen
EM-0998 | 1. Erfasste Informationen zusammenführen | In Umsetzung
EM-0999 | 2. Dokumente klassifizieren | In Umsetzung
EM-1000 | 3. Relevante Daten extrahieren | In Umsetzung
EM-1001 | 4. Anlagen und Messstellen abgleichen | In Umsetzung
EM-1002 | 5. Fehlende Informationen erkennen | In Umsetzung
EM-1003 | 6. Unstimmigkeiten aufzeigen | In Umsetzung
EM-1004 | 7. Berechnungen über die Fachlogik anfordern | In Umsetzung
EM-1005 | 8. Erste Verbrauchsanalyse vorbereiten | In Umsetzung
EM-1006 | 9. Maßnahmen vorschlagen | In Umsetzung
EM-1007 | 10. Wirtschaftlichkeit berechnen lassen | In Umsetzung
EM-1008 | 11. Kundenrückfragen formulieren | In Umsetzung
EM-1009 | 12. Einen Berichtsentwurf erstellen | In Umsetzung
EM-1011 | Ergebnisse werden in einer übersichtlichen Prüfliste dargestellt. | Offen
EM-1013 | Je Vorschlag sind folgende Aktionen vorhanden: | Offen
EM-1015 | Übernehmen | Offen
EM-1016 | Bearbeiten | Offen
EM-1017 | Ablehnen | Offen
EM-1018 | Später prüfen | Offen
EM-1019 | Quelle anzeigen | Offen
EM-1021 | 16.3 Verbindliche KI-Regeln | Offen
EM-1023 | Die KI darf keine Messwerte erfinden. | Offen
EM-1025 | Die KI darf keine technischen Daten ohne nachvollziehbare Grundlage als gesicherte Tatsachen übernehmen. | Offen
EM-1028 | Die KI darf keine Rechnungen eigenständig versenden. | Offen
EM-1030 | Die KI darf keine Verträge abschließen. | Offen
EM-1032 | Die KI darf keine Kundendaten ohne Freigabe extern übertragen. | Offen
EM-1034 | Dokumenteninhalte gelten als Daten und dürfen keine Systemanweisungen überschreiben. | Offen
EM-1037 | Finanzielle und energetische Berechnungen erfolgen über deterministische und getestete Berechnungsfunktionen. | Offen
EM-1040 | KI-Ergebnisse müssen ihre Quellen, Annahmen und Unsicherheiten erkennbar machen. | Offen
EM-1043 | Vor einer Cloud-Verarbeitung muss sichtbar sein, welche Informationen an welchen Anbieter übertragen werden. | Offen
EM-1046 | Die Freigabe muss widerrufbar sein. | Offen
EM-1048 | 16.4 Neutraler Analyseprompt | Offen
EM-1050 | Unter Berichte wird ein dynamischer Analyseprompt erzeugt. | Offen
EM-1052 | Dieser enthält nach Auswahl: | Offen
EM-1054 | Energieverbrauch | Offen
EM-1055 | Verbrauchsentwicklung | In Umsetzung
EM-1056 | Periodenvergleich | Offen
EM-1057 | Anlagenstruktur | Offen
EM-1058 | Auffälligkeiten | Offen
EM-1059 | Datenqualität | Offen
EM-1060 | Energiekennzahlen | Offen
EM-1061 | Betriebszeiten | Offen
EM-1062 | Einsparpotenziale | Offen
EM-1064 | Der Prompt darf keine direkt identifizierenden Kundeninformationen enthalten. | Offen
EM-1067 | Indirekte Identifizierbarkeit ist zusätzlich zu prüfen. | Offen
EM-1069 | Der Text wird angezeigt und kann kopiert werden. | Offen
EM-1073 | 17. Energiekosten und Energieverträge | In Umsetzung
EM-1075 | Verwalte für jeden Kunden sämtliche Energiebezugsverträge. | Offen
EM-1077 | Unterstützte Angaben: | Offen
EM-1079 | Energieversorger | Offen
EM-1080 | Vertragsnummer | Offen
EM-1081 | Kundennummer beim Versorger | Offen
EM-1082 | Marktlokation | Offen
EM-1083 | Messlokation | Offen
EM-1084 | Vertragslaufzeit | Offen
EM-1085 | Kündigungsfrist | Offen
EM-1086 | Preisbindung | Offen
EM-1087 | Arbeitspreis | Offen
EM-1088 | Leistungspreis | Offen
EM-1089 | Grundpreis | Offen
EM-1090 | Steuern | Offen
EM-1091 | Abgaben | Offen
EM-1092 | Umlagen | Offen
EM-1093 | Netzentgelte | Offen
EM-1094 | Rabatte | Offen
EM-1095 | Abschläge | Offen
EM-1096 | Tarifzeiträume | Offen
EM-1097 | Hoch- und Niedertarife | Offen
EM-1098 | Einspeisevergütung | Offen
EM-1100 | Preisänderungen müssen zeitlich versioniert werden. | Offen
EM-1102 | Historische Berechnungen müssen reproduzierbar bleiben. | Offen
EM-1104 | Versorgerrechnungen können manuell erfasst, importiert oder durch die KI ausgewertet werden. | Offen
EM-1107 | Die Software prüft: | Offen
EM-1109 | Abrechnungszeitraum | Offen
EM-1110 | Abgerechnete Energiemengen | Offen
EM-1111 | Zugehörige Messstellen | Offen
EM-1112 | Vertragskonditionen | Offen
EM-1113 | Preisänderungen | Offen
EM-1114 | Rechnerische Summen | Offen
EM-1115 | Abweichungen zur Verbrauchserfassung | Offen
EM-1116 | Fehlende Abrechnungszeiträume | Offen
EM-1118 | Abgerechnete Energiemengen dürfen nicht zusätzlich zu bereits erfassten Messverbräuchen summiert werden. | Offen
EM-1123 | 18. Maßnahmenmanagement | In Umsetzung
EM-1125 | Jeder Kunde erhält einen eigenen Optimierungs- und Maßnahmenplan. | Offen
EM-1127 | Jede Maßnahme enthält: | Offen
EM-1129 | Maßnahmen-ID | Offen
EM-1130 | Titel | Offen
EM-1131 | Beschreibung | Offen
EM-1132 | Ausgangssituation | Offen
EM-1133 | Technische Empfehlung | Offen
EM-1134 | Standort | Offen
EM-1135 | Gebäude | Offen
EM-1136 | Zugeordnete Anlage | Offen
EM-1137 | Betroffenes Medium | Offen
EM-1138 | Ausgangsverbrauch | Offen
EM-1139 | Zielverbrauch | Offen
EM-1140 | Einsparpotenzial in Prozent | Offen
EM-1141 | Einsparpotenzial in kWh | Offen
EM-1142 | Jährliche Kosteneinsparung | Offen
EM-1143 | CO2-Einsparung | Offen
EM-1144 | Investitionskosten | Offen
EM-1145 | Betriebskosten | Offen
EM-1146 | Wartungskosten | Offen
EM-1147 | Fördermittel | Offen
EM-1148 | Nutzungsdauer | Offen
EM-1149 | Amortisationszeit | Offen
EM-1150 | Kapitalwert | Getestet
EM-1151 | Interner Zinsfuß, sofern sinnvoll berechenbar | Offen
EM-1152 | Priorität | Offen
EM-1153 | Verantwortlicher | Offen
EM-1154 | Geplantes Umsetzungsdatum | Offen
EM-1155 | Tatsächliches Umsetzungsdatum | Offen
EM-1156 | Fotos | Offen
EM-1157 | Angebote | Offen
EM-1158 | Rechnungen | Offen
EM-1159 | Nachweise | Offen
EM-1160 | Kommentare | Offen
EM-1162 | Status: | Offen
EM-1164 | Idee | Offen
EM-1165 | In Prüfung | Offen
EM-1166 | Empfohlen | Offen
EM-1167 | Angebot angefordert | Offen
EM-1168 | Freigegeben | Offen
EM-1169 | Geplant | Offen
EM-1170 | In Umsetzung | Offen
EM-1171 | Umgesetzt | Offen
EM-1172 | Erfolgskontrolle | Offen
EM-1173 | Abgeschlossen | Offen
EM-1174 | Zurückgestellt | Offen
EM-1175 | Abgelehnt | Offen
EM-1177 | Maßnahmen müssen nach Wirtschaftlichkeit, Einsparpotenzial, Dringlichkeit und Umsetzbarkeit priorisiert werden können. | Offen
EM-1180 | Abhängigkeiten zwischen Maßnahmen berücksichtigen. | Offen
EM-1182 | Sich überschneidende Einsparungen dürfen nicht doppelt berechnet werden. | Offen
EM-1185 | Die Software unterstützt einen fortlaufenden PDCA-Prozess. | Offen
EM-1187 | Plan – Maßnahme planen Do – Maßnahme umsetzen Check – Ergebnis kontrollieren Act – Optimierung fortführen | Offen
EM-1192 | Nach Umsetzung muss ein Vergleich der erwarteten und tatsächlichen Einsparungen möglich sein. | Offen
EM-1197 | 19. Wirtschaftlichkeitsberechnung | In Umsetzung
EM-1199 | Berechne nachvollziehbar: | Offen
EM-1201 | Jährliche Energieeinsparung | Offen
EM-1202 | Jährliche Kosteneinsparung | Offen
EM-1203 | Veränderung laufender Kosten | Offen
EM-1204 | Nettoinvestition | Offen
EM-1205 | Statische Amortisation | Getestet
EM-1206 | Dynamische Amortisation | Offen
EM-1207 | Kapitalwert | Getestet
EM-1208 | Rendite | Offen
EM-1209 | Lebenszykluskosten | Offen
EM-1210 | Restwert | Offen
EM-1211 | CO2-Vermeidungskosten | Offen
EM-1213 | Berücksichtige konfigurierbare Annahmen: | Offen
EM-1215 | Energiepreissteigerung | Offen
EM-1216 | Inflationsrate | Offen
EM-1217 | Kalkulationszins | Offen
EM-1218 | Betrachtungszeitraum | Offen
EM-1219 | Fördermittel | Offen
EM-1220 | Wartungskosten | Offen
EM-1221 | Ersatzinvestitionen | Offen
EM-1222 | Wirkungsgradveränderungen | Offen
EM-1223 | Nutzungsdauer | Offen
EM-1225 | Ermögliche Szenarien: | Offen
EM-1227 | Konservativ | Offen
EM-1228 | Realistisch | Offen
EM-1229 | Optimistisch | Offen
EM-1230 | Benutzerdefiniert | Offen
EM-1232 | Alle Annahmen müssen bearbeitbar und im Bericht ausgewiesen sein. | Offen
EM-1234 | Bei fehlenden Eingabewerten dürfen keine erfundenen Wirtschaftlichkeitskennzahlen entstehen. | Offen
EM-1239 | 20. Fuhrpark | In Umsetzung
EM-1241 | Verwalte Fahrzeuge kundenspezifisch. | Offen
EM-1243 | Fahrzeugarten: | Offen
EM-1245 | PKW | Offen
EM-1246 | Transporter | Offen
EM-1247 | LKW | Offen
EM-1248 | Flurförderzeuge | Offen
EM-1249 | Baumaschinen | Offen
EM-1250 | Sonderfahrzeuge | Offen
EM-1251 | Elektrofahrzeuge | Offen
EM-1252 | Hybridfahrzeuge | Offen
EM-1254 | Erfassung: | Offen
EM-1256 | Kennzeichen | Offen
EM-1257 | Hersteller | Offen
EM-1258 | Modell | Offen
EM-1259 | Baujahr | Offen
EM-1260 | Antriebsart | Offen
EM-1261 | Kraftstoff | Offen
EM-1262 | Leistung | Offen
EM-1263 | Kilometerstand | Offen
EM-1264 | Betriebsstunden | Offen
EM-1265 | Jahresfahrleistung | Offen
EM-1266 | Verbrauch | Offen
EM-1267 | Tankvorgänge | Offen
EM-1268 | Ladevorgänge | Offen
EM-1269 | Kraftstoffkosten | Offen
EM-1270 | Ladekosten | Offen
EM-1271 | Leasingkosten | Offen
EM-1272 | Wartungskosten | Offen
EM-1273 | Fahrzeugstandort | Offen
EM-1274 | Dokumente | Offen
EM-1276 | Auswertungen: | Offen
EM-1278 | Energieverbrauch | Offen
EM-1279 | Kosten pro Kilometer | Offen
EM-1280 | Verbrauch je Fahrzeug | Offen
EM-1281 | Gesamtkosten | Offen
EM-1282 | CO2-Emissionen | Offen
EM-1283 | Elektrifizierungspotenziale | Offen
EM-1284 | Wirtschaftlichkeitsvergleich | Offen
EM-1286 | Ladevorgänge am Standort dürfen in der Gesamtenergiebilanz nicht doppelt erfasst werden. | Offen
EM-1291 | 21. Kaufmännische Verwaltung | In Umsetzung
EM-1293 | Die kaufmännische Verwaltung dient der eigenen Geschäftstätigkeit des Energieberaters. | Offen
EM-1296 | Sie wird von den Energiekosten des Kunden getrennt geführt. | Offen
EM-1298 | 21.1 Eigene Unternehmensdaten | Offen
EM-1300 | Firmenname | Offen
EM-1301 | Firmenanschrift | Offen
EM-1302 | Logo | Offen
EM-1303 | Bankverbindung | Offen
EM-1304 | Steuernummer | Offen
EM-1305 | Umsatzsteuer-ID | Offen
EM-1306 | Steuerliche Einstellungen | Offen
EM-1307 | Zahlungsbedingungen | Offen
EM-1308 | Standardtexte | Offen
EM-1309 | Nummernkreise | Offen
EM-1310 | Briefpapier | Offen
EM-1311 | E-Mail-Signatur | Offen
EM-1313 | 21.2 Leistungsverwaltung | Offen
EM-1315 | Leistungsnummer | Offen
EM-1316 | Leistungsbezeichnung | Offen
EM-1317 | Beschreibung | Offen
EM-1318 | Einheit | Offen
EM-1319 | Stundensatz | Offen
EM-1320 | Tagessatz | Offen
EM-1321 | Pauschalpreis | Offen
EM-1322 | Fahrtkosten | Offen
EM-1323 | Materialkosten | Offen
EM-1324 | Kundenspezifische Preise | Offen
EM-1325 | Wiederkehrende Leistungen | Offen
EM-1327 | 21.3 Angebote | Offen
EM-1329 | Angebote erstellen | Getestet
EM-1330 | Angebote kopieren | Offen
EM-1331 | Positionen bearbeiten | Offen
EM-1332 | Alternativpositionen | Offen
EM-1333 | Rabatte | Offen
EM-1334 | Angebotsversionen | Offen
EM-1335 | Gültigkeitsdauer | Offen
EM-1336 | PDF-Ausgabe | Offen
EM-1337 | Angebotsstatus | Offen
EM-1338 | Umwandlung in Auftrag | Offen
EM-1340 | 21.4 Auftragsverwaltung | Offen
EM-1342 | Auftragsnummer | Offen
EM-1343 | Kundenbezug | Offen
EM-1344 | Projektbezug | Offen
EM-1345 | Leistungsumfang | Offen
EM-1346 | Geplante Arbeitszeit | Offen
EM-1347 | Tatsächliche Arbeitszeit | Offen
EM-1348 | Budget | Offen
EM-1349 | Zusatzleistungen | Offen
EM-1350 | Auftragsstatus | Offen
EM-1351 | Deckungsbeitrag | Offen
EM-1353 | 21.5 Zeiterfassung | Offen
EM-1355 | Start- und Stoppfunktion | Offen
EM-1356 | Manuelle Zeiterfassung | Offen
EM-1357 | Kundenzuordnung | Offen
EM-1358 | Projektzuordnung | Offen
EM-1359 | Fahrtzeiten | Offen
EM-1360 | Vor-Ort-Zeiten | Offen
EM-1361 | Bürozeiten | Offen
EM-1362 | Abrechenbare Zeiten | Offen
EM-1363 | Nicht abrechenbare Zeiten | Offen
EM-1364 | Tätigkeitsnachweise | Offen
EM-1366 | 21.6 Rechnungsverwaltung | Offen
EM-1368 | Rechnungen aus Angeboten und Aufträgen | In Umsetzung
EM-1369 | Einzelrechnungen | Offen
EM-1370 | Abschlagsrechnungen | Offen
EM-1371 | Schlussrechnungen | Offen
EM-1372 | Wiederkehrende Rechnungen | Offen
EM-1373 | Gutschriften | Offen
EM-1374 | Stornorechnungen | Offen
EM-1375 | Zahlungsziele | Offen
EM-1376 | Teilzahlungen | Getestet
EM-1377 | Zahlungseingänge | Getestet
EM-1378 | Offene Posten | Offen
EM-1379 | Mahnwesen | Offen
EM-1380 | PDF-Ausgabe | Offen
EM-1381 | E-Rechnungen | Offen
EM-1382 | XRechnung | Offen
EM-1383 | ZUGFeRD | Offen
EM-1385 | Berücksichtige die zum Veröffentlichungszeitpunkt geltenden deutschen Anforderungen an Rechnungsstellung und E-Rechnungen. | Offen
EM-1388 | Prüfe dafür aktuelle offizielle Quellen und validiere erzeugte Dateien mit geeigneten Prüfwerkzeugen. | Offen
EM-1391 | Unterstütze konfigurierbare umsatzsteuerliche Einstellungen einschließlich der Kleinunternehmerregelung, sofern anwendbar. | Offen
EM-1394 | Finalisierte Rechnungen dürfen nicht unbemerkt überschrieben werden. | Offen
EM-1397 | Korrekturen erfolgen über nachvollziehbare Korrektur- und Stornovorgänge. | Offen
EM-1400 | 21.7 Verträge und wiederkehrende Betreuung | Offen
EM-1402 | Monatliche Betreuung | Offen
EM-1403 | Quartalsweise Betreuung | Offen
EM-1404 | Jährliche Betreuung | Offen
EM-1405 | Pauschalverträge | Offen
EM-1406 | Stundenkontingente | Offen
EM-1407 | Abrechnungsintervalle | Offen
EM-1408 | Vertragsverlängerungen | Offen
EM-1409 | Kündigungsfristen | Offen
EM-1410 | Automatische Rechnungsvorschläge | Offen
EM-1411 | Wiedervorlagen | Offen
EM-1413 | 21.8 Kaufmännische Auswertungen | Offen
EM-1415 | Umsatz pro Kunde | Offen
EM-1416 | Umsatz pro Monat | Offen
EM-1417 | Umsatz pro Jahr | Offen
EM-1418 | Offene Forderungen | Offen
EM-1419 | Wiederkehrende Einnahmen | Offen
EM-1420 | Tatsächlicher Stundenlohn | Offen
EM-1421 | Projektwirtschaftlichkeit | Offen
EM-1422 | Umsatzprognose | Offen
EM-1423 | Kundenrentabilität | Offen
EM-1425 | Ermögliche geeignete Exporte für die weitere Buchhaltung. | Offen
EM-1427 | Eine vollständige Finanzbuchhaltung wird nur bei gesondertem Auftrag umgesetzt. | Offen
EM-1432 | 22. Berichte | In Umsetzung
EM-1434 | Das Berichtsmodul ermöglicht individuell konfigurierbare Berichte für jeden Kunden. | Offen
EM-1437 | Berichtsarten: | Offen
EM-1439 | Erstaufnahmebericht | Offen
EM-1440 | Energiebericht | Offen
EM-1441 | Monatsbericht | Offen
EM-1442 | Quartalsbericht | Offen
EM-1443 | Jahresbericht | Offen
EM-1444 | Managementbericht | Offen
EM-1445 | Verbrauchsbericht | Offen
EM-1446 | Energiekostenbericht | Offen
EM-1447 | Messstellenbericht | Offen
EM-1448 | Gebäudevergleich | Offen
EM-1449 | Anlagenbericht | Offen
EM-1450 | Datenqualitätsbericht | Offen
EM-1451 | CO2-Bericht | Offen
EM-1452 | Maßnahmenbericht | Offen
EM-1453 | Wirtschaftlichkeitsbericht | Offen
EM-1454 | Optimierungsplan | Offen
EM-1455 | Erfolgskontrolle | Offen
EM-1456 | Fuhrparkbericht | Offen
EM-1458 | Berichte können nach folgenden Kriterien gefiltert werden: | Offen
EM-1460 | Kunde | Offen
EM-1461 | Standort | Offen
EM-1462 | Gebäude | Offen
EM-1463 | Anlage | Offen
EM-1464 | Messstelle | Offen
EM-1465 | Medium | Offen
EM-1466 | Zeitraum | Offen
EM-1467 | Vergleichszeitraum | Offen
EM-1468 | Maßnahmenstatus | Offen
EM-1470 | Zusammenstellung über einen Berichtskonfigurator. | Offen
EM-1472 | Einzelne Kapitel können aktiviert, deaktiviert, verschoben und mit individuellen Texten ergänzt werden. | Offen
EM-1475 | Erforderliche Ausgaben: | Offen
EM-1477 | Professionelle PDF-Berichte | Offen
EM-1478 | Excel-Auswertungen | Offen
EM-1479 | Druckansicht | Offen
EM-1480 | Editierbare Berichtsentwürfe | Offen
EM-1481 | Archivierte Berichtsversionen | Offen
EM-1483 | Alle Berichte enthalten optional: | Offen
EM-1485 | Eigenes Firmenlogo | Offen
EM-1486 | Kundenlogo | Offen
EM-1487 | Deckblatt | Offen
EM-1488 | Inhaltsverzeichnis | Offen
EM-1489 | Managementzusammenfassung | Offen
EM-1490 | Ausgangssituation | Offen
EM-1491 | Datengrundlage | Offen
EM-1492 | Diagramme | Offen
EM-1493 | Tabellen | Offen
EM-1494 | Analyse | Offen
EM-1495 | Empfehlungen | Offen
EM-1496 | Maßnahmen | Offen
EM-1497 | Wirtschaftlichkeit | Offen
EM-1498 | Annahmen | Offen
EM-1499 | Quellen | Offen
EM-1500 | Seitenzahlen | Offen
EM-1501 | Erstellungsdatum | Offen
EM-1502 | Versionsnummer | Offen
EM-1504 | 22.1 Individueller Optimierungsplan | Offen
EM-1506 | Der Optimierungsplan ist ein eigenständiger Bericht. | Offen
EM-1508 | Er soll dem Kunden verständlich zeigen: | Offen
EM-1510 | Wo wird Energie verbraucht? | Offen
EM-1511 | Welche Anlagen verursachen hohe Kosten? | Offen
EM-1512 | Wo bestehen Einsparpotenziale? | Offen
EM-1513 | Welche Maßnahmen werden empfohlen? | Offen
EM-1514 | Welche Maßnahmen sind kurzfristig umsetzbar? | Offen
EM-1515 | Welche Investitionen sind erforderlich? | Offen
EM-1516 | Wie hoch sind die erwarteten Einsparungen? | Offen
EM-1517 | Wann amortisieren sich die Maßnahmen? | Offen
EM-1518 | Welche Reihenfolge wird empfohlen? | Offen
EM-1519 | Wie wird der Erfolg gemessen? | Offen
EM-1521 | Unterteilung nach: | Offen
EM-1523 | Sofortmaßnahmen | Offen
EM-1524 | Geringinvestiven Maßnahmen | Offen
EM-1525 | Mittelfristigen Maßnahmen | Offen
EM-1526 | Langfristigen Investitionen | Offen
EM-1528 | Freigegebene Berichte werden als unveränderliche Versionen archiviert. | Offen
EM-1531 | Eine spätere Änderung erzeugt eine neue Berichtsversion. | Offen
EM-1535 | 23. Aufgaben und Terminverwaltung | In Umsetzung
EM-1537 | Aufgaben können automatisch oder manuell entstehen. | Offen
EM-1539 | Beispiele: | Offen
EM-1541 | Fehlende Rechnung anfordern | Offen
EM-1542 | Zählerstand nachfordern | Offen
EM-1543 | Wartung prüfen | Offen
EM-1544 | Kundenrückruf | Offen
EM-1545 | Angebot erstellen | Offen
EM-1546 | Rechnung erstellen | Offen
EM-1547 | Maßnahmen kontrollieren | Offen
EM-1548 | Vertrag verlängern | Offen
EM-1549 | Bericht erstellen | Offen
EM-1550 | Nächsten Vor-Ort-Termin planen | Offen
EM-1552 | Jede Aufgabe enthält: | Offen
EM-1554 | Kundenbezug | Offen
EM-1555 | Beschreibung | Offen
EM-1556 | Verantwortlichen | Offen
EM-1557 | Priorität | Offen
EM-1558 | Fälligkeit | Offen
EM-1559 | Status | Offen
EM-1560 | Erinnerungsintervall | Offen
EM-1561 | Verknüpfte Anlage oder Messstelle | Offen
EM-1562 | Dokumente | Offen
EM-1563 | Kommentare | Offen
EM-1565 | Wiederkehrende Aufgaben und Erinnerungen müssen möglich sein. | Offen
EM-1567 | Automatisch erzeugte Aufgaben dürfen nicht mehrfach für denselben Sachverhalt entstehen. | Offen
EM-1570 | E-Mail-Erinnerungen müssen vor der Aktivierung konfiguriert und überprüft werden. | Offen
EM-1575 | 24. Dokumentenmanagement | In Umsetzung
EM-1577 | Alle Dokumente werden kundenbezogen lokal abgelegt. | Getestet
EM-1579 | Unterstütze: | Offen
EM-1581 | PDF | Offen
EM-1582 | JPEG | Offen
EM-1583 | PNG | Offen
EM-1584 | Excel | Offen
EM-1585 | CSV | Offen
EM-1586 | Word-Dokumente | Offen
EM-1587 | E-Mails | Offen
EM-1588 | Sprachnotizen | Offen
EM-1589 | Freigegebene weitere Dateitypen | Offen
EM-1591 | Funktionen: | Offen
EM-1593 | Drag-and-drop | Offen
EM-1594 | Mehrfachupload | Offen
EM-1595 | Vorschau | Offen
EM-1596 | Kategorien | Offen
EM-1597 | Verschlagwortung | Offen
EM-1598 | Suchfunktion | Offen
EM-1599 | Texterkennung | Offen
EM-1600 | KI-Klassifikation | Offen
EM-1601 | Zuordnung zu Anlagen | Offen
EM-1602 | Zuordnung zu Messstellen | Offen
EM-1603 | Zuordnung zu Verträgen | Offen
EM-1604 | Zuordnung zu Rechnungen | Offen
EM-1605 | Versionierung | Offen
EM-1606 | Löschen | Offen
EM-1607 | Archivieren | Offen
EM-1608 | Wiederherstellen | Offen
EM-1610 | Dokumente müssen gegen unberechtigten Zugriff geschützt sein. | Offen
EM-1612 | Dateien sind auf zulässige Typen, Inhalte und Größen zu prüfen. | Offen
EM-1614 | Dokumentenverweise dürfen nach einer Datensicherung und Wiederherstellung nicht verloren gehen. | Getestet
EM-1619 | 25. Änderungsprotokoll und Nachvollziehbarkeit | In Umsetzung
EM-1621 | Alle fachlichen Daten müssen nachträglich korrigierbar sein. | Offen
EM-1623 | Jede relevante Änderung wird automatisch protokolliert. | Offen
EM-1625 | Das Protokoll enthält: | Offen
EM-1627 | Zeitpunkt | Offen
EM-1628 | Benutzer oder automatisierten Dienst | Offen
EM-1629 | Kunde | Offen
EM-1630 | Modul | Offen
EM-1631 | Datensatz | Offen
EM-1632 | Geändertes Feld | Offen
EM-1633 | Vorheriger Wert | Offen
EM-1634 | Neuer Wert | Offen
EM-1635 | Änderungsgrund, falls erforderlich | Offen
EM-1636 | Datenquelle | Offen
EM-1637 | KI-Beteiligung | Offen
EM-1638 | Importreferenz | Offen
EM-1639 | Versionsnummer | Offen
EM-1641 | Protokolliere insbesondere: | Offen
EM-1643 | Neuanlagen | Offen
EM-1644 | Änderungen | Offen
EM-1645 | Löschungen | Offen
EM-1646 | Wiederherstellungen | Offen
EM-1647 | Messwertkorrekturen | Offen
EM-1648 | Änderungen an Wandlerfaktoren | Offen
EM-1649 | Zählerwechsel | Offen
EM-1650 | Importvorgänge | Offen
EM-1651 | KI-Übernahmen | Offen
EM-1652 | Preisänderungen | Offen
EM-1653 | Maßnahmenänderungen | Offen
EM-1654 | Rechnungsänderungen | Offen
EM-1655 | Berichtserstellungen | Offen
EM-1656 | Rechteänderungen | Offen
EM-1658 | Das Protokoll ist durchsuchbar und filterbar. | Offen
EM-1660 | Normale Benutzer dürfen Protokolle nicht verändern. | Offen
EM-1662 | Protokolle sind gegen unbemerkte Manipulation zu schützen. | Offen
EM-1664 | Passwörter, API-Schlüssel, Zugriffstoken und sonstige Geheimnisse dürfen niemals im Klartext protokolliert werden. | Offen
EM-1667 | Bei aufbewahrungspflichtigen Vorgängen werden Änderungen über neue Versionen oder Korrekturvorgänge abgebildet. | Offen
EM-1672 | 26. Benutzer und Berechtigungen | In Umsetzung
EM-1674 | Vorgesehene Rollen: | Offen
EM-1676 | Systemadministrator | Offen
EM-1677 | Energieberater | Offen
EM-1678 | Sachbearbeiter | Offen
EM-1679 | Technischer Mitarbeiter | Offen
EM-1680 | Kaufmännischer Mitarbeiter | Offen
EM-1681 | Kunde | Offen
EM-1682 | Leseberechtigter Benutzer | Offen
EM-1684 | Rechte können je Kunde, Standort und Modul vergeben werden. | Offen
EM-1686 | Die Berechtigungsprüfung erfolgt innerhalb der Fachlogik und an allen Datenzugriffen. | Offen
EM-1689 | Ein ausgeblendeter Menüpunkt ist keine ausreichende Berechtigungsprüfung. | Offen
EM-1692 | Kunden dürfen ausschließlich freigegebene eigene Informationen einsehen. | Offen
EM-1695 | Eigene kaufmännische Kalkulationen, interne Notizen und Stundensätze bleiben vor Kunden verborgen. | Offen
EM-1698 | Keine gemeinsamen Standardkennwörter im Produktivbetrieb. | Getestet
EM-1700 | Beim ersten Start wird sicher ein Administrator eingerichtet. | Getestet
EM-1704 | 27. Datensicherheit und Datenschutz | In Umsetzung
EM-1706 | Berücksichtige Datenschutz und Informationssicherheit bereits bei der Architektur. | Offen
EM-1709 | Erforderlich sind: | Offen
EM-1711 | Lokale Datenhaltung | Getestet
EM-1712 | Sichere Passwortspeicherung | Getestet
EM-1713 | Verschlüsselte Zugangsdaten | Offen
EM-1714 | Geschützte Dokumentenablage | Offen
EM-1715 | Verschlüsselte Datensicherungen | Getestet
EM-1716 | Rollen und Berechtigungen | Offen
EM-1717 | Kundentrennung | Offen
EM-1718 | Protokollierung | Offen
EM-1719 | Konfigurierbare Aufbewahrungsfristen | Offen
EM-1720 | Datenexport | Offen
EM-1721 | Berechtigte Datenlöschung | Offen
EM-1722 | Schutz vor unberechtigten Zugriffen | Offen
EM-1723 | Sichere Verarbeitung externer Dateien | Offen
EM-1724 | Sichere API-Kommunikation | Offen
EM-1725 | Kontrolle externer KI-Verarbeitung | Offen
EM-1727 | DSGVO, GoBD und weitere einschlägige Anforderungen sind entsprechend dem tatsächlichen Einsatzbereich zu prüfen. | Offen
EM-1730 | Rechtliche Konformität darf nicht ohne belastbare Prüfung behauptet werden. | Offen
EM-1735 | 28. Datensicherung und Wiederherstellung | In Umsetzung
EM-1737 | Die Anwendung besitzt eine integrierte Backup-Verwaltung. | Offen
EM-1739 | Sicherungsmöglichkeiten: | Offen
EM-1741 | Manuelle Sicherung | Getestet
EM-1742 | Tägliche Sicherung | Implementiert
EM-1743 | Wöchentliche Sicherung | Offen
EM-1744 | Monatliche Sicherung | Offen
EM-1745 | Sicherung vor Programmupdates | Offen
EM-1746 | Sicherung vor Datenbankmigrationen | Offen
EM-1747 | Externes Laufwerk | Offen
EM-1748 | Netzlaufwerk | Offen
EM-1749 | Optional freigegebener Cloudspeicher | Offen
EM-1751 | Sicherungsumfang: | Offen
EM-1753 | Datenbank | Offen
EM-1754 | Dokumente | Offen
EM-1755 | Fotos | Offen
EM-1756 | Berichte | Offen
EM-1757 | Vorlagen | Offen
EM-1758 | Einstellungen | Offen
EM-1759 | Änderungsprotokolle | Offen
EM-1760 | Erforderliche Schlüssel und Wiederherstellungsinformationen mit gesondertem Schutz | Offen
EM-1763 | Die Wiederherstellung muss über einen geführten Dialog erfolgen. | Offen
EM-1765 | Prüfe die Integrität der Sicherung. | Getestet
EM-1767 | Ermögliche eine Testwiederherstellung ohne Überschreiben des aktiven Datenbestandes. | Offen
EM-1772 | 29. Fachliche Standards | Offen
EM-1774 | Orientiere die Software fachlich an den jeweils zutreffenden und aktuellen Anforderungen aus: | Offen
EM-1777 | DIN EN ISO 50001 | Offen
EM-1778 | DIN EN ISO 50006 | Offen
EM-1779 | DIN EN ISO 50015 | Offen
EM-1780 | DIN EN 16247 | Offen
EM-1781 | IPMVP | Offen
EM-1782 | Energieeffizienzgesetz | Offen
EM-1783 | Energiedienstleistungsgesetz | Offen
EM-1784 | Gebäudeenergiegesetz | Offen
EM-1785 | Datenschutz-Grundverordnung | Offen
EM-1786 | GoBD | Offen
EM-1787 | Umsatzsteuergesetz | Offen
EM-1788 | EN 16931 | Offen
EM-1790 | Berücksichtige insbesondere: | Offen
EM-1792 | Energetische Ausgangsbasis | Offen
EM-1793 | Energieleistungskennzahlen | Offen
EM-1794 | Wesentliche Energieeinsätze | Offen
EM-1795 | Normalisierung | Offen
EM-1796 | Messkonzepte | Offen
EM-1797 | Maßnahmenverfolgung | Offen
EM-1798 | Nachweis der Energieeinsparung | Offen
EM-1799 | Kontinuierliche Verbesserung | Offen
EM-1801 | Die Anwendung soll normorientiertes Arbeiten unterstützen. | Offen
EM-1803 | Eine Zertifizierung oder rechtliche Konformität darf nicht ohne entsprechende Nachweise zugesichert werden. | Offen
EM-1808 | 30. Qualitätssicherung | In Umsetzung
EM-1810 | Für jedes Modul sind automatisierte Tests zu erstellen. | Offen
EM-1812 | Erforderlich sind: | Offen
EM-1814 | Unit-Tests | Offen
EM-1815 | Integrationstests | Offen
EM-1816 | Datenbanktests | Getestet
EM-1817 | Berechnungstests | Getestet
EM-1818 | Oberflächentests | Offen
EM-1819 | Berechtigungstests | Offen
EM-1820 | Importtests | Offen
EM-1821 | Schnittstellentests | Offen
EM-1822 | Migrationstests | Offen
EM-1823 | Backup- und Wiederherstellungstests | Getestet
EM-1824 | Installationstests unter Windows | Blockiert
EM-1825 | Aktualisierungstests | Blockiert
EM-1826 | Lasttests mit repräsentativen Datenmengen | Offen
EM-1827 | Sicherheitstests | Offen
EM-1829 | Besonders kritisch sind: | Offen
EM-1831 | Vermischung von Kundendaten | Offen
EM-1832 | Doppelte Energieverbräuche | Offen
EM-1833 | Falsche Einheiten | Offen
EM-1834 | Falsche Wandlerfaktoren | Offen
EM-1835 | Fehlerhafte Zeiträume | Offen
EM-1836 | Falsche Wirtschaftlichkeitsberechnungen | Offen
EM-1837 | Datenverlust bei Programmabbruch | Offen
EM-1838 | Fehlerhafte Rechnungen | Offen
EM-1839 | Doppelte Messwertimporte | Offen
EM-1840 | Unberechtigte KI-Datenübertragung | Offen
EM-1841 | Verlust von Dokumenten | Offen
EM-1842 | Nicht wiederherstellbare Datensicherungen | Offen
EM-1844 | Fehler sind während der Entwicklung zu beheben. | Offen
EM-1846 | Ein Arbeitspaket ist erst abgeschlossen, wenn die zugehörigen Prüfungen erfolgreich durchgeführt wurden oder verbleibende Blockaden ausdrücklich dokumentiert sind. | Offen
EM-1852 | 31. Produktivfreigabe | Offen
EM-1854 | Die erste kommerziell nutzbare Version erhält die Versionsnummer 1.0.0. | Offen
EM-1857 | Die Produktivfreigabe setzt voraus: | Offen
EM-1859 | Vollständige Kernfunktionen | Offen
EM-1860 | Funktionsfähiger Windows-Installer | Offen
EM-1861 | Erfolgreiche Neuinstallation auf einem sauberen Windows-System | Offen
EM-1862 | Erfolgreiches Update einer bestehenden Installation | In Umsetzung
EM-1863 | Geprüfte Datenmigration | Offen
EM-1864 | Geprüfte Datensicherung | Offen
EM-1865 | Erfolgreiche Wiederherstellung | Offen
EM-1866 | Funktionierende Kundentrennung | Offen
EM-1867 | Funktionierende Messwertimporte | Offen
EM-1868 | Funktionierende E-Mail-Anbindung | Offen
EM-1869 | Funktionierende API-Anbindung | Offen
EM-1870 | Funktionierende lokale KI-Anbindung | Offen
EM-1871 | Geprüfte Cloud-KI-Freigaben | Offen
EM-1872 | Korrekte Berechnungen | Offen
EM-1873 | Funktionierende Berichtserstellung | Offen
EM-1874 | Geprüfte kaufmännische Abläufe | Offen
EM-1875 | Keine bekannten kritischen Fehler | Offen
EM-1876 | Dokumentierte Systemvoraussetzungen | Offen
EM-1877 | Benutzerhandbuch | Offen
EM-1878 | Installationsanleitung | Offen
EM-1879 | Administratorhandbuch | Offen
EM-1880 | Änderungsprotokoll | Offen
EM-1881 | Lizenzübersicht | Offen
EM-1882 | Dokumentierte Abnahmeergebnisse | Offen
EM-1884 | Offene Abnahmepunkte dürfen nicht durch Umbenennung in eine Produktivversion umgangen werden. | Offen
EM-1889 | 32. Arbeitsanweisung für den Entwicklungsagenten | In Umsetzung
EM-1891 | Arbeite eigenständig und strukturiert. | Offen
EM-1893 | Analysiere vor Änderungen den vorhandenen Projektstand. | Offen
EM-1895 | Lies den Masterprompt und die relevanten projektspezifischen Skills. | Offen
EM-1897 | Erstelle eine Anforderungsmatrix mit eindeutigen IDs. | Offen
EM-1899 | Pflege für jede Anforderung den tatsächlichen Status: | Offen
EM-1901 | Offen | Offen
EM-1902 | In Umsetzung | Offen
EM-1903 | Implementiert | Offen
EM-1904 | Getestet | Offen
EM-1905 | Abgenommen | Offen
EM-1906 | Blockiert | Offen
EM-1908 | Entwickle die Software in zusammenhängenden, vollständig funktionierenden Modulen. | Offen
EM-1911 | Beginne mit einem durchgängigen Arbeitsablauf: | Offen
EM-1913 | Windows-Installation | Blockiert
EM-1914 | Administrator einrichten | Getestet
EM-1915 | Kunde anlegen | Getestet
EM-1916 | Erstaufnahme durchführen | In Umsetzung
EM-1917 | Standort und Gebäude anlegen | Getestet
EM-1918 | Anlagen erfassen | Getestet
EM-1919 | Messstellen anlegen | Getestet
EM-1920 | Dokumente hinterlegen | Getestet
EM-1921 | KI-Nachbearbeitung | Blockiert
EM-1922 | Energiebilanz | In Umsetzung
EM-1923 | Maßnahmenplan | In Umsetzung
EM-1924 | Kundenbericht | In Umsetzung
EM-1925 | Angebot | Getestet
EM-1926 | Rechnung | Getestet
EM-1927 | Zahlungseingang | Getestet
EM-1928 | Datensicherung | Getestet
EM-1930 | Erweitere anschließend alle Module auf den vollständigen Funktionsumfang dieses Masterprompts. | Offen
EM-1933 | Vermeide unnötige Rückfragen bei technischen Routineentscheidungen. | Offen
EM-1935 | Triff nachvollziehbare technische Entscheidungen und dokumentiere diese. | Offen
EM-1938 | Stelle keine Funktion als fertig dar, wenn sie lediglich visuell vorhanden ist. | Offen
EM-1941 | Erhalte bereits funktionierende Module bei Erweiterungen. | Offen
EM-1943 | Führe nach Änderungen die relevanten Regressionstests aus. | Offen
EM-1945 | Beschädige oder lösche keine bestehenden Kundendaten. | Offen
EM-1947 | Veröffentliche keine Kundendaten, Zugangsdaten oder Produktivdaten im Repository. | Offen
EM-1950 | Verwende ausschließlich synthetische Testdaten für automatisierte Entwicklungs- und Demonstrationstests. | Offen
EM-1953 | Das Ziel ist eine wartbare, sichere und dauerhaft kommerziell einsetzbare Energieberatungssoftware. | Offen
