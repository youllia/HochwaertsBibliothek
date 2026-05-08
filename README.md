# 📚 Hochwärts Bibliothek

> **Bildungsprojekt** | Verkürzte Ausbildung zur Fachinformatikerin Anwendungsentwicklung · BITLC GmbH, Dortmund

> *„nicht nur was für Leseratten und Bücherwürmer – auch Buchstabiereulen und Vorlesebären kommen hier auf ihre Kosten."*

Digitales Buchverwaltungssystem für die **Hochwarte Schule e.V.** — eine Hochschule für IT und Zauberwerk. Die Bibliothekarin Irma Pince benötigte eine moderne Lösung, um den wachsenden Buchbestand, Verleihvorgänge und Mahnungen effizient zu verwalten.

---

## 🔄 Zustandsdiagramm — Lebenszyklus eines Verleihobjekts

```
Neu registriert
      ↓
  Ausleihbar ──────────────────────────────────────────┐
      ↓  (ausgeliehen)                                  │
  Verliehen                                             │
      ↓  (nicht zurück nach 30 Tagen → Mahnung 1, 2)   │
      ↓  (3. Mahnung verschickt)                        │
  Verschollen                                           │
      ↓  (länger als 1 Jahr verschollen)                │
  Abschreibbar (löschbar)                               │
                                                        │
  Verliehen → (zurückgegeben) → Überprüfung             │
                                    ↓  (OK)  ───────────┘
                                    ↓  (zu stark beschädigt)
                                Verkaufbar
```

---

## 💻 Anwendung

### Muss-Kriterien

- Neue Bücher erfassen (Titel, Autor, Erscheinungsjahr, Klappentext, ISBN)
- Bücher per Registrierung in verleihbare Objekte überführen
- Bücher ausleihen, zurückgeben und prüfen
- Beschädigte Bücher als **Verkaufbar** auf der Startseite für alle Nutzer sichtbar
- Schulwappen in der Navigationsleiste
- **CRUD-Funktionalität** für alle Entitäten

### Kann-Kriterien *(optional)*

| Feature | Beschreibung |
|---|---|
| **ASP.NET Identity** | Nutzerregistrierung, persönliche Ausleih-Übersicht, überfällige Bücher farbig hervorgehoben |
| **Häuser-System** | Schüler ordnen sich einem der 4 Häuser zu — Farbschema und Logo passen sich beim Login an |
| **BringBooks SE Import** | Externe Bücherliste (Kobold-Format) einlesen und in den Bestand übernehmen |
| **Sortierung & Filterung** | Nach Titel, Autor, Erscheinungsjahr; alle Werke eines Autors abrufbar |
| **Buchhistorie** | Änderungen mit Zeitstempel speichern und vergleichen |
| **Light / Dark Mode** | Umschaltbares Farbschema |

### 🏠 Die vier Häuser

| Haus | Farbe | Wappentier |
|---|---|---|
| Bücherwurm Valeria | 🟡 Gelb | Bücherwurm |
| Leseratte Robin | 🔴 Rot | Leseratte |
| Vorlesebär Bruno | 🟢 Grün | Bär |
| Buchstabeneule Eleonore | 🔵 Blau | Eule |

---

## 🗄️ Planung & Dokumentation

| Artefakt | Inhalt |
|---|---|
| Pflichtenheft / FCPP | Vollständige Anforderungsdokumentation |
| Klassendiagramm | C#-Modellklassen und Beziehungen |
| Use Case Diagramm | Akteure und Systeminteraktionen |
| Zustandsdiagramm | Lebenszyklus eines Verleihobjekts |
| ER-Diagramm + Tabellenmodell | Datenbankstruktur mit Kardinalitäten |
| Mockups | Startseite, Buch erfassen, Buch überprüfen |
| Testprotokoll | 3 Blackbox-Tests (Soll/Ist-Ergebnis) |
| Benutzerhandbuch | 2–5 Seiten mit Screenshots |
| Präsentation | 15-minütiger Projektvortrag (Wasserfallmodell) |

---

## 🚀 Installation & Start

```bash
# Repository klonen
git clone https://github.com/youllia/HochwaertsBibliothek.git
cd HochwaertsBibliothek

# Abhängigkeiten wiederherstellen
dotnet restore

# Datenbank migrieren
dotnet ef database update

# Anwendung starten
dotnet run --project HochwaertsBib
```

> Voraussetzung: SQL Server läuft lokal. Connection String in `appsettings.json` anpassen.

---

## 📁 Projektstruktur

```
HochwaertsBibliothek/
├── HochwaertsBib/
│   ├── Controllers/        # MVC Controller
│   ├── Models/             # Entitätsklassen & DbContext
│   ├── Views/              # Razor Views
│   └── wwwroot/            # CSS, JS, Assets (inkl. Haus-Themes)
├── HochwaertsBib.sln
└── README.md
```

---

## 👩‍💻 Über das Projekt

Entwickelt im Rahmen der **verkürzten Ausbildung zur Fachinformatikerin Anwendungsentwicklung** bei der **BITLC GmbH, Dortmund** als Gruppenarbeit mit vollständigem Entwicklungszyklus: Anforderungsanalyse → Planung (UML, Mockups) → Datenbankdesign → Implementierung → Test → Präsentation.

**Zeitrahmen:** 02.03.2026 – 05.03.2026 · **Präsentation:** 06.03.2026
