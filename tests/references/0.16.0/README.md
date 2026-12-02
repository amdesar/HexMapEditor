# Mapy referencyjne 0.16.0

Obie mapy zapisano końcową aplikacją 0.16.0 (FileVersion i ProductVersion `0.16.0.0`), z kodu w commicie `0b5e1d69390bcc33e8701ec95dd54cea2341e63b`. SHA-256 EXE to `6E32E87B202A64D3AA629A11168C7F476BC4C85C3A9DFFBB92FF4B6380050792`. Oba oryginały są Map12 i zawierają `LastSavedAppVersion: 0.16.0`. Dane testowe są syntetyczne lub pochodzą z fabrycznych zasobów aplikacji.

| Plik | Oczekiwany wynik po otwarciu |
|---|---|
| [flat-basic.hexmap](maps/flat-basic.hexmap) | Flat Top 15×10. Tylko C3 ma teren Woda. |
| [pointy-complex.hexmap](maps/pointy-complex.hexmap) | Pointy Top 9×8 z teksturą i źródłem terenu, tłem z rozmyciem 4 oraz ikoną Miasto w A1. Nazwa A1 to „Żółw”, a opis zawiera sformatowane „Zażółć gęślą jaźń” i osadzony obraz. Jedna kreska z trzema punktami. Dwa obiekty w grupie, jeden dziedziczy stan, rozmiar, odkrywanie mgły i pole widzenia. Mapa zawiera obie maski. Aktywny preset „Paleta E1” jest w formacie 5. Wagi terenu to 7/3, mgły 11/7, ograniczenia widoczności 13/3. |

1. Sprawdź [manifest SHA-256](SHA256SUMS). Pracuj na kopiach map w `tests/_work` i zapisuj wynik pod inną nazwą. Zostaw źródłowe pliki w stanie zapisanym przez 0.16.0.
2. Do próby samodzielności użyj świeżego Portable z pustą Library. Otwórz obie kopie. Wygląd i dane mają wrócić z pliku mapy. Przy braku lokalnego presetu aplikacja korzysta z jego osadzonej kopii.
3. Do próby z odpowiadającą Library rozpakuj osobny Portable pod `tests/_work`. Skopiuj do niego zawartość załączonego katalogu [Library](Library) z zachowaniem drzewa. Zawiera plik presetu i syntetyczną grafikę terenu z metadanymi. Kopia uzupełni zasoby fabryczne przy starcie. Po otwarciu złożonej mapy wybór presetu „Paleta E1” powinien pokazać „Paleta zgodna z zapisanym presetem”.
4. Przykład automatycznego sprawdzenia odczytu i zapisu kopii z katalogu repozytorium. `ApplicationExe` wskazuje EXE w `tests/_work`, a `Work` oznacza nowy katalog.

```powershell
& .\tests\Run-StabilizationE4.ps1 `
    -ApplicationExe .\tests\_work\portable\HexMapEditor.exe `
    -FlatMap .\tests\references\0.16.0\maps\flat-basic.hexmap `
    -PointyMap .\tests\references\0.16.0\maps\pointy-complex.hexmap `
    -Work .\tests\_work\reference-0160-check
```

W kolejnych wersjach zachowaj ten zestaw jako wejście testu odczytu i dopasuj sam runner, jeśli zmieni się wewnętrzne API lub model. Kryterium dotyczy otwierania tych map przez nowsze wersje.
