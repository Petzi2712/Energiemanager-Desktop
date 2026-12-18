# SysDatIQ für den Microsoft Store

Die native WPF-Anwendung läuft lokal auf Windows 11 x64. Der Microsoft Store signiert das MSIX nach erfolgreicher Zertifizierung und stellt es zur Installation bereit. Das bisherige MSI erhält dadurch keine Signatur. [Microsoft beschreibt die Anforderungen an die Signierung hier](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-package-requirements#code-signing-for-microsoft-store-submissions).

## Vom Herausgeber benötigt

1. [Microsoft-Entwicklerkonto einrichten](https://learn.microsoft.com/de-de/windows/apps/publish/partner-center/open-a-developer-account) und die Identitätsprüfung bei Microsoft abschließen. Für die Veröffentlichung unter einem Firmennamen die Bedingungen des Unternehmenskontos prüfen.
2. Im [Partner Center](https://aka.ms/submitwindowsapp) eine Windows-App für MSIX anlegen und den gewünschten Anzeigenamen reservieren, etwa **SysDatIQ Energiemanager**, sofern verfügbar.
3. Unter **Produktverwaltung → Produktidentität** die [drei Paketfelder](https://learn.microsoft.com/de-de/windows/apps/publish/view-app-identity-details) ablesen. Für den Build genügen diese drei Werte und der reservierte Anzeigename.

| Feld | Buildoption |
|---|---|
| Package/Identity/Name | --name |
| Package/Identity/Publisher einschließlich CN= | --publisher |
| Package/Properties/PublisherDisplayName | --publisher-display-name |
| Reservierter App-Name | --display-name |

Kennwörter, Kontozugänge, Ausweisdokumente und private Schlüssel gehören weder ins Repository noch in die Buildparameter.

## Paket erstellen

Im Projektverzeichnis mit .NET 10 SDK, Python 3 und MakeAppx.exe aus dem Windows SDK im Suchpfad ausführen. Alternativ unterstützt das Skript auch makemsix aus dem Microsoft MSIX SDK mit aktivierter Paketierung und Schemavalidierung. Mit `--tool` lässt sich der Pfad zur ausführbaren Datei angeben.

```powershell
python Store/build.py --check
```

Der Test baut mit synthetischer Identität. Er prüft die Paketdateien und die SHA-256-Blöcke der AppxBlockMap und entfernt das temporäre Paket. Zur echten Einreichung die Angaben des Herausgebers verwenden.

```powershell
python Store/build.py --name "PAKETNAME" --publisher "CN=HERAUSGEBER" --publisher-display-name "HERAUSGEBERNAME" --display-name "RESERVIERTER APP-NAME"
```

Das erzeugte `SysDatIQ-1.3.0.0-PartnerCenter.msix` dient ausschließlich der Einreichung im Partner Center. Die Anwendung ist weiterhin im Teststand 0.3. Die [Store-Paketversion](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-package-requirements#package-version-numbering) muss mit einer positiven Zahl beginnen und auf 0 enden. Bei einer Aktualisierung die Paketversion in build.py erhöhen und die Produktidentität beibehalten.

## Geschlossener Test

- Paket im Partner Center hochladen. Für einen internen Test die Verfügbarkeit auf die private Testgruppe beschränken und vor dem Absenden die Zielgruppe prüfen. Store-Eintrag, Datenschutzerklärung, Altersfreigabe und Zertifizierungshinweise vervollständigen. Es wurde keine Veröffentlichung ausgelöst.
- Begründung für `runFullTrust` zur Prüfung durch den Herausgeber. SysDatIQ ist eine klassische WPF-Desktopanwendung mit lokaler SQLite-Datenbank. Sie nutzt Windows-Dateidialoge für Belegimport, CSV und Sicherungen sowie die Windows-Druckfunktion. Sie läuft als angemeldeter Benutzer ohne erhöhte Rechte.
- Prüfanleitung für die Zertifizierung. Beim ersten Start ein lokales Testkonto mit mindestens zwölf Zeichen im Kennwort einrichten. Eine Testfirma anlegen, Standort und Messstelle erfassen, zwei aufsteigende Zählerstände mit verschiedenen Zeitpunkten eingeben und die Energieanalyse öffnen. Es werden keine vorgegebenen Zugangsdaten benötigt. Der optionale lokale Ollama-Dienst ist für diesen Ablauf entbehrlich.
- Nach Freigabe mit dem zugelassenen Microsoft-Konto aus dem Store installieren. Auf einem Windows-11-Testgerät mit aktivem Smart App Control den Start, Datenerhalt nach einem Store-Update, Sicherung und Wiederherstellung prüfen. Nur synthetische Daten verwenden.

Die Store-Fassung hat einen eigenen Datenordner SysDatIQ-Store. Sie übernimmt keine vorhandene MSI-Datenbank. Vor dem Entfernen der App außerhalb des App-Ordners sichern. Windows kann beim Deinstallieren die App-Daten löschen. Der Microsoft Store verwaltet Updates dieser Variante. Der GitHub-MSI-Updater bleibt auf die separate MSI-Fassung beschränkt.
