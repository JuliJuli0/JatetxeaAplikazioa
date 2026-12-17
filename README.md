# Jatetxea aplikazioa

Errezetak eta sukaldariak kudeatzeko aplikazioa, .NET MAUI eta C# erabilita egina.

## Ezaugarriak

### Errezetak

- Errezetak gehitu, editatu eta ezabatu.
- Bilaketa izenaren, sukaldariaren, osagaiaren edo sukaldaritza motaren arabera.
- Prestaketa-denboraren araberako iragazkia.
- Errezeta bakoitzak sukaldaria, mota, zailtasuna, denbora, balorazioa (0-10), osagaiak (kantitate eta unitatearekin) eta prestaketa-argibideak ditu.

### Sukaldariak

- Sukaldariak gehitu, editatu, bilatu eta ezabatu (ezabatzean, haien errezetak ere ezabatzen dira).
- Sukaldari bakoitzaren errezetak ikusi, eta klik bikoitzez errezetara joan.

## Teknologiak

| Osagaia | Bertsioa |
|---|---|
| .NET / .NET MAUI | 10 |
| Hizkuntza | C# |
| Datu-basea | SQLite (sqlite-net-pcl) |
| Garapen-ingurunea | Visual Studio (.NET MAUI lan-kargarekin) |

## Exekutatzeko

1. Klonatu biltegia:
   ```bash
   git clone https://github.com/JuliJuli0/JatetxeaAplikazioa.git
   ```
2. Ireki `JatetxeaAplikazioa.slnx` Visual Studion.
3. Aukeratu **Windows Machine** eta sakatu `F5`.

Lehen aldiz exekutatzean, datu-basea adibide-datuekin sortzen da automatikoki.

## Proiektuaren egitura

```
JatetxeaAplikazioa/
├── Modeloak/      Datu-ereduak (Errezeta, Sukaldaria, Osagaia...)
├── Zerbitzuak/    SQLite datu-basearen kudeaketa
├── Resources/     Estiloak, letra-tipoak eta irudiak
├── Platforms/     Plataformaren konfigurazioa
└── AppShell.xaml  Nabigazio-menua
```
