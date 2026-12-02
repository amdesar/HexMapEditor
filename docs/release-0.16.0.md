# GitHub Release 0.16.0

- **Tytuł** — HexMapEditor 0.16.0 — wydanie stabilizacyjne
- **Tag** — `v0.16.0`
- **Commit docelowy** — commit przygotowania E4 otrzymany poleceniem `git log -1 --format=%H -- docs/raport-0.16.0.md`. Binarium pochodzi z `0b5e1d69390bcc33e8701ec95dd54cea2341e63b`.
- **Załączniki** — dwa pliki z tabeli poniżej. Przed publikacją wykonaj odbiór produkcyjnego Setup z [checklisty raportu](raport-0.16.0.md#5-ograniczenia-i-checklista-ręcznego-odbioru). Po publikacji sprawdź oba odnośniki README bez logowania i przeprowadź osobną próbę aktualizacji online.

---

### HexMapEditor 0.16.0

Wydanie stabilizacyjne po sprawdzeniu zapisu i odczytu map, edycji z historią Undo/Redo, masek, interfejsu i eksportu. Zachowuje format Map12 i preset 5 z wagami. Mapy zapisane przez 0.16.0 stanowią punkt odniesienia dla zgodności odczytu w przyszłych wersjach. W repozytorium są dwie mapy referencyjne, oczekiwane dane i sumy kontrolne.

**Znane ograniczenia.** Przy zmianie szerokości prawego panelu mogą wystąpić chwilowe artefakty w Heksie i Grupie. Przy niektórych ruchach ślad Rysika bywa kanciasty, a dół etykiety „Obiekt ukryty przez mgłę” może wyglądać na przycięty. Zgodność całej macierzy map sprzed 0.16.0 pozostaje poza zakresem kampanii.

**Windows.** Wymagany jest pełny .NET Framework 4.8 lub 4.8.1. Wersję Portable rozpakuj w całości do zapisywalnego folderu. Setup oraz program nie mają podpisu Authenticode.

| Paczka | SHA-256 |
|---|---|
| `HexMapEditor-0.16.0-Setup.exe` | `854968F8022FBA4611035FA0C82AD50853995207E14A08B9216F8AD0F8F591B4` |
| `HexMapEditor-0.16.0-Portable.zip` | `369C396B2BB6CA6C69B178272C768C352112DD22277C65E179842880012CC952` |
