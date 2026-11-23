# Menhely – kiinduló projekt (ASP.NET Core MVC, .NET 9)

## Indítás

1. Futtasd le a `menhely.sql` scriptet (phpMyAdmin / MySQL Workbench / parancssor).
   Létrejön a `menhely` adatbázis 3 táblával és mintaadatokkal.
2. Ellenőrizd az `appsettings.json` fájlban a `MenhelyDb` connection stringet
   (alapértelmezés: `localhost:3306`, felhasználó `root`, jelszó nélkül – XAMPP).
3. `dotnet run` vagy Visual Studióban F5.

## Ami kész

| Fájl | Tartalom |
|------|----------|
| `Models/Faj.cs`, `Models/Allat.cs`, `Models/Orokbefogadas.cs` | entitás osztályok navigációs tulajdonságokkal (az `Orokbefogadas` validációs annotációkkal) |
| `Data/MenhelyContext.cs` | DbContext, `DbSet`-ek, táblák/oszlopok leképezése az `OnModelCreating`-ben |
| `Program.cs` | DbContext regisztrálva (Pomelo MySQL provider) |
| `Views/Shared/_Layout.cshtml` | menü, `TempData["Uzenet"]` és `TempData["Hiba"]` megjelenítése |
| `Views/Allatok/Index.cshtml` | állatlista – **controller action nincs hozzá** |
| `Views/Allatok/Reszletek.cshtml` | egy állat adatlapja – **controller action nincs hozzá** |
| `Views/Allatok/Orokbefogad.cshtml` | örökbefogadási űrlap – **controller action nincs hozzá** |

A feladatokat a feladatlap tartalmazza.
