# CrazyUniverse Vol.3

WPF rakendus robotite CPU-simulatsioonide käivitamiseks ja võrdlemiseks.

## Funktsioonid

- Vähemalt kolme roboti valimine
- Kolm koormuse taset: Small, Medium, Large
- Sequential - järjestikune arvutamine
- Parallel - paralleelne arvutamine
- Task.Run ja Task.WhenAll kasutamine
- Stopwatch abil tööaja mõõtmine
- CancellationToken abil arvutuste tühistamine
- Iga roboti tulemuse, vea või tühistamise kuvamine
- Kogu tööaja võrdlemine

## Käivitamine

1. Ava Solution2.slnx Visual Studios
2. Vali CrazyUniverse.WPF käivitusprojektiks
3. Käivita F5 abil
4. Vajuta Vol.3 nuppu
5. Vali vähemalt kolm robotit ja koormuse tase
6. Käivita Sequential või Parallel

## Testimine

1. Sequential - robotite arvutused töötavad järjest
2. Parallel - arvutused töötavad paralleelselt
3. Cancel - arvutused tühistatakse
4. Vähem kui kolm robotit - arvutust ei alustata
5. Tulemused - kuvatakse robotite tulemused ja tööajad
6. Võrdlus - paralleelne täitmine on testimisel kiirem

# CrazyUniverse Vol.4

WPF rakendus robotite maailma salvestamiseks ja taastamiseks (JSON, XML, LocalDB).

## Funktsioonid

- Maailma oleku salvestamine ja laadimine DTO mudeli kaudu (`WorldDto`, `RobotDto`)
- Salvestatavad andmed: roboti ID, tüüp, nimi, aku tase, reaktsioonide arv ja rühm
- JSON ja XML failide tugi (`IWorldStorage`)
- LocalDB / ADO.NET tugi (`SqlWorldStorage`) tehingute ja parameetritega SQL-käskudega
- Vigaste failide valideerimine ilma olemasolevat maailma kaotamata
- Sõltuvuste süstimine (`Microsoft.Extensions.DependencyInjection`) `App.xaml.cs` failis

## LocalDB eeldused ja seadistus

1. Veendu, et SQL Server Express LocalDB on paigaldatud (`sqllocaldb info`).
2. Vajadusel käivita instants käsurealt:
   `sqllocaldb start MSSQLLocalDB`
3. Rakendus loob andmebaasi `CrazyUniverseDB` ning tabelid `RobotGroups` ja `Robots` automaatselt esimesel salvestamisel või laadimisel.
4. Ühenduse string (`App.xaml.cs`):
   `Server=(localdb)\MSSQLLocalDB;Database=CrazyUniverseDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;`

## Käivitamine ja testimine

1. Ava `Solution2.slnx` Visual Studios ja vali `CrazyUniverse.WPF` käivitusprojektiks.
2. Käivita rakendus (`F5`).
3. Lisa uus robot või käivita `Crazy Action`, et muuta olekut.
4. Salvesta maailm JSON-i ja XML-i (`Save JSON/XML`).
5. Taaskäivita rakendus ja laadi salvestatud failid (`Load JSON/XML`) - kontrolli ID-de, olekute ja reaktsioonide taastumist.
6. Proovi laadida vigast faili - kuvatakse veateade ja senine maailm jääb alles.
7. Salvesta ja laadi maailm andmebaasist (`Save LocalDB` / `Load LocalDB`).

# Crazy Universe (Vol. 5)

WPF desktop application for managing a simulation of autonomous robots (`CleanerBot`, `ExplorerBot`, `RepairBot`, `GuardBot`) with support for JSON, XML, ADO.NET, and Entity Framework Core persistence.

## Tech Stack
- .NET 8.0 / C# 12
- WPF (MVVM)
- Entity Framework Core 8.0 (SQL Server LocalDB)
- Microsoft.Extensions.DependencyInjection

## Architecture & Refactoring (Vol. 5)

### EF Core & Inheritance Mapping (TPH)
- Configured `CrazyUniverseDbContext` with Table-Per-Hierarchy (TPH) mapping.
- All robot types are stored in a single `Robots` table using a `BotType` discriminator column (`Cleaner`, `Explorer`, `Repair`, `Guard`).
- Initial database schema and snapshot are tracked in `CrazyUniverse.Core/Migrations`.

### SOLID & Dependency Injection
- `IWorldStorage` defines a unified persistence contract implemented by `JsonWorldStorage`, `XmlWorldStorage`, `SqlWorldStorage` (ADO.NET), and `EfWorldStorage` (EF Core).
- `MainViewModel` depends only on `IWorldStorage` and receives the active implementation via constructor injection in `App.xaml.cs`.

### Domain-Driven Design (DDD)
- **Aggregate Root:** `Repository` manages robot groups and enforces domain invariants (maximum 5 robots per group).
- **Value Object:** `RobotStatus` encapsulates battery level (`0-100%`) and reaction counter as an immutable record.
- **Factory:** `RobotFactory` centralizes robot creation and validation.

## How to Run
1. Open the solution in Visual Studio 2022 (with SQL Server Express LocalDB installed) and run `CrazyUniverse.WPF` (`F5`).
2. The database (`CrazyUniverseEfDB`) and its schema are created automatically on first save/load via EF Core migrations.
