# Kampania stabilizacyjna HexMapEditor 0.16.0

## Plan i zasady

| Etap | Zakres | Status |
| --- | --- | --- |
| E1 | Baza `f3c60f5` (0.15.1), próba dymna w zwykłym EXE i bezpieczeństwo zapisu danych | PASS |
| E2 | Edycja mapy, maski, Undo/Redo i wydajność | NIE WYKONANO |
| E3 | Interfejs i eksport | NIE WYKONANO |
| E4 | Izolowany Setup, dystrybucja, końcowe próbki zgodności, paczki, SHA-256, raport techniczny i opis GitHub Releases. Aktualizacja online jest odrębną próbą. | NIE WYKONANO |

Każdy etap uruchamia się po odrębnej decyzji użytkownika. W E1 pracujemy na bazie 0.15.1. Dane, duże próbki, kopie EXE i surowe logi trafiają do ignorowanego `tests/_work`. Próby korzystają z własnej mapy oraz odizolowanej Library. Zachowujemy zmiany użytkownika, jego instalację i dane. Przez całą kampanię obowiązuje zakres autoryzowany dla danego etapu, bez resetu, pushu, tagowania i publikacji. Paczki 0.16.0 należą do E4.

### Ręczny odbiór 0.15.1

- Maskowanie wygląda poprawnie. W etykiecie „Obiekt ukryty przez mgłę” dół liter wygląda na przycięty, szczególnie „y”.
- Tabulator działa zgodnie z oczekiwaniem. PDF wygląda lepiej. DOCX i TXT pozostają poza tym wynikiem odbioru.
- W widokach Heks i Grupa podczas zmiany szerokości nadal pojawiają się chwilowe artefakty przy prawej krawędzi. Użytkownik może normalnie pracować.
- Rysik nadal bywa kanciasty, a użytkownik akceptuje obecny efekt. Zgłoszenie pozostaje otwarte.
- Powyższe obserwacje, optymalizacja powitania i wydajność mapy 200×200 pozostają poza E1.

### Zgodność map

Obowiązkowa zgodność w następnych wydaniach zaczyna się od map zapisanych przez 0.16.0. Przyszłe wersje mają je otwierać z zachowaniem danych. Zgodność 0.16.0 z mapami przyszłych wersji jest poza tym zobowiązaniem. Mapy sprzed 0.16.0 pozostają poza obowiązkową macierzą i kryteriami wydania. E1 nie odtwarza starych kompilacji, nie poszukuje archiwalnych map ani nie naprawia problemów dotyczących wyłącznie ich plików. Ewentualny odczyt starszej mapy odnotowujemy jako pojedynczy wynik dodatkowy. Map12, preset 5 i kod odczytu pozostają zachowane.

Mapy E1 zapisane przez 0.15.1 są próbkami bazy. E4 ma utworzyć i ponownie otworzyć reprezentatywne mapy zapisane końcowym buildem 0.16.0. Oryginały, SHA-256, commit, instrukcję odtworzenia Library i listę oczekiwanych danych trzeba zachować w miejscu dostępnym dla przyszłych prób. Odczyt map, lokalny Setup oraz pobranie i aktualizacja online mają odrębne wyniki.

### Ocena testów E1–E4

- Przed użyciem istniejącej próby sprawdzamy tylko jej dane wejściowe, kroki, oczekiwania i podstawę wersji bądź decyzji. Źródłem wymagań są najnowsze jawne uzgodnienia, odpowiednie raporty odbioru i bieżący zakres kompatybilności.
- Jeśli decyzja zastąpiła regułę, wpisujemy **NIEAKTUALNY** z podstawą. Nadal przydatny test aktualizujemy w commicie odrębnym od zmian aplikacji, z zachowaniem pozostałych asercji.
- Obowiązujące niespełnione wymaganie to **FAIL** z krokami odtworzenia. Nierozstrzygnięte sprzeczne źródła to **DO UZGODNIENIA**. W takim razie zostawiamy test i aplikację bez zmian, a pozostałe niezależne próby kontynuujemy.
- Gdy wystąpi utrata danych lub problem z zapisem, zatrzymujemy daną ścieżkę, zachowujemy próbkę i podajemy kroki, powtarzalność oraz wpływ na dane. Zachowujemy również pierwotny wynik testu.

### Pomiary E1–E4

- Kolejność to scenariusz powtarzalny, pomiar przed zmianą, diagnoza, celowana poprawka, ponowny pomiar i regresja funkcjonalna. E1 nie wprowadza optymalizacji z wyprzedzeniem. Każdą późniejszą poprawkę mierzymy i zapisujemy osobno.
- Przed i po stosujemy tę samą mapę, Library, akcję, trasę, widok, zoom, maski, promienie, stanowisko, ustawienia i typ kompilacji. Pomiar odbywa się poza pakowaniem. Przy starcie rozróżniamy pierwszy proces i następne otwarcia.
- Zapisujemy commit, liczbę powtórzeń, jednostki, początek i koniec pomiaru oraz surowe wyniki lub ścieżkę do logu. Dla przeciągania podajemy medianę, p95 i maksimum odstępów Paint oraz liczbę próbek. Paint opisuje odrysowanie płótna. Sprawdzamy pozycję, mgłę, pole widzenia i Undo/Redo. Jeśli badamy powitanie, podajemy medianę i zakres od kliknięcia do gotowego dialogu lub edytora.
- Zestawienie ma kolumny scenariusz, przed, po, różnica, zgodność wyniku i wniosek. Różnicę w granicach rozrzutu zapisujemy jako „brak wiarygodnej poprawy”. Brak pomiaru oznaczamy jawnie. Powitanie i mapa 200×200 wymagają odrębnej decyzji o optymalizacji.

## Dziennik E1

Każda próba ma identyfikator, commit lub build, dane, kroki, wynik oczekiwany, wynik faktyczny, status i dowód. Statusy prób to **PASS**, **FAIL**, **BLOKADA**, **NIE WYKONANO**, **NIEAKTUALNY** i **DO UZGODNIENIA**. Punkt wznowienia obejmuje ostatnią ukończoną próbę, próby przerwane, stan Git oraz dokładną następną czynność. Środowisko odtwarzamy z tych zapisów. Od początku powtarzamy wyłącznie przerwany scenariusz.

### E1-01 — Stan repozytorium

- **Commit i wejście** — `f3c60f5`, lokalne repozytorium na `master`.
- **Kroki i oczekiwanie** — sprawdzić HEAD, status, diff indeksu i drzewa roboczego. Zachować zmiany zastane i ustalić bazę.
- **Wynik — PASS.** HEAD odpowiada `f3c60f5`. Indeks i katalog roboczy zastano czyste, lokalny `origin/master` wskazywał ten sam stan. W sprawdzanych lokalizacjach nie znaleziono `AGENTS.md`.

### E1-02 — Build i start Portable

- **Commit i wejście** — `f3c60f5`, `Build.ps1`, zapasowy katalog `tests/_work/stabilizacja-0160-e1/Portable` z jawnym znacznikiem `HexMapEditor-portable-v1`. Stanowisko Windows x64, kompilacja systemu 26300.9974, .NET Framework Full `Release=534296`, kompilator `csc.exe` 14.8.10001.0.
- **Kroki i oczekiwanie** — zbudować zwykły EXE do katalogu prób i uruchomić go w trybie Portable. Sprawdzić wersję, pustą listę ostatnich projektów i przejście do edytora. Library i MRU mają powstać przy kopii.
- **Wynik — PASS.** Zwykły EXE pokazał powitanie 0.15.1 bez ostatnich projektów. Po utworzeniu własnej mapy pojawiło się płótno 15×10. Aktywne ścieżki w zapisach prób to `Portable/Library` oraz `Portable/recent-projects.json`. Jawny tryb Portable wyznacza je na podstawie katalogu EXE, bez korzystania z konfiguracji instalacji.
- **Dowód** — `tests/_work/stabilizacja-0160-e1/build.log` i obserwacja okna Portable. FileVersion i ProductVersion to `0.15.1.0`. SHA-256 przebudowanego EXE to `4E7F2477DDAD91AE0CB1AAD927895FE7D2CC4CA463DE8BAF8E5A7967DDA10928`.

### E1-03 — Nowa mapa, „Zapisz jako” i ponowny odczyt w zwykłym EXE

- **Commit i wejście** — build E1-02. Własny projekt `Portable/Library/Hexmaps/E1 Próba dymna.hexmap`, 15×10 Pointy Top. Cel zapisu `Kopie/E1 Kopia dymna.hexmap`.
- **Kroki i oczekiwanie** — utworzyć mapę z powitania, zamknąć kartę, otworzyć oryginał przez MRU, użyć „Zapisz jako” do innego katalogu, zamknąć kartę kopii i ponownie otworzyć kopię przez MRU. Po zapisie pliki mają mieć osobne ścieżki, oryginał identyczne bajty, a kopia otwierać się z 150 polami.
- **Wynik — PASS.** Oba pliki pojawiły się osobno w lokalnym MRU z wersją 0.15.1. Każdy po zamknięciu karty otworzył się ponownie w zwykłym EXE. Rozmiar siatki i wersja Map12 zachowane. SHA-256 oryginału przed oraz po operacji to `20CDAB4A6B50C9FA2E1D1FE2B85A80FA12854FA15C4054527DC11AAE9340E62C`.
- **Dowód** — obserwacja okien, `tests/_work/stabilizacja-0160-e1/smoke-original.sha256` i `smoke-verification.log` w tym samym katalogu. Ścieżki obu plików w MRU są pod `tests/_work`.

### E1-04a — Kontrola przygotowania złożonej próbki

- **Commit i wejście** — `f3c60f5` i pierwsza kompilacja runnera E1. Ręcznie ustawiono kąt kadru Flat Top na 17° przy skali 1 i grafice 96×64.
- **Kroki i oczekiwanie** — pierwszy zapis kontrolnej mapy. Taki kadr wychodzi poza PNG. Obrót w edytorze normalnie podnosi minimalne powiększenie, więc poprawnie przygotowana próbka powinna użyć tej samej drogi.
- **Wynik — PASS walidacji.** Writer odmówił przed utworzeniem mapy z komunikatem „Kadr wykracza poza źródło”. Pierwsze porównanie danych nie rozpoczęło się. Wejście, kompilację i log zachowano w katalogu `tests/_work/stabilizacja-0160-e1-model-686728f8be9f4d01b4b6bc5ea3ed6040`. Zmiana dotyczy tylko przygotowania nowej próbki. Próba E1-04b używa produkcyjnego obrotu z korektą powiększenia, bez zmiany asercji.

### E1-04b — Porównanie danych przed zapisem i po dwóch odczytach

- **Commit i wejście** — `f3c60f5`, kompilacja runnera `tests/Run-StabilizationE1.ps1`. Własna mapa 9×8 Pointy Top z grafiką terenu 96×64 przyciętą dla obu orientacji, ikoną, tłem z efektami, osadzonym obrazem w sformatowanej notatce, kreską, dwiema instancjami w grupie, mgłą i ograniczeniem widoczności. Preset 5 ma wagi terenu 7 i 3. W pulach masek zapisano odpowiednio 11 i 7 oraz 13 i 3. Jeden członek dziedziczy stan, rozmiar, odkrywanie mgły i pole widzenia.
- **Kroki i oczekiwanie** — zarejestrować stan modelu przed zapisem, utworzyć oryginał przez produkcyjną ścieżkę nowego projektu, odczytać go, użyć produkcyjnej ścieżki „Zapisz jako” do innego katalogu i ponownie odczytać. Odrzucić nadpisanie oryginału, a następnie zasymulować błąd wskazując nieistniejący katalog docelowy. Porównać dane i odciski plików.
- **Wynik — PASS.** Przy każdym odczycie zgodne były heksy, bajty grafik i kadry, tło, opis z obrazem, rysunek, obiekty i grupa, właściwości wynikowe, stany masek, obliczony zasięg pola widzenia, preset i wagi. Odmowa i błąd nie zmieniły obu zachowanych plików. SHA-256 źródła przed i po zapisie kopii to `C583EE9CD529AEB04F7B73393579F1C0ADE85AAE1A409C0F3DACB1163FEC90E7`. Niezmieniona merytorycznie kopia uzyskała ten sam SHA-256.
- **Dowód** — `tests/_work/stabilizacja-0160-e1-model-72f4cf0476424e99b19bf8d0dd50edf2` zawiera `expected.json`, `first-read.json`, `copy-read.json`, obie mapy, sumę wejściową, `results.log` i `isolation.log`. Runner przed zapisem sprawdził tryb Portable i obie ścieżki danych. Kontrola plików potwierdziła lokalny MRU oraz osobny preset 5 z wagami 7 i 3 w izolowanej Library. To próba automatyczna zapisu i odczytu, bez testowania narzędzi edycji mapy.

### E1-05 — Konflikt i rewizja autozapisu

- **Commit i wejście** — `f3c60f5`, istniejący `tests/Run-Patch0111Tests.ps1 -Case autosave`. Runner kompiluje bieżący kod i tworzy własne pliki oraz presety pod `tests/_work`. Sprawdzono użyte wejście, symulowane tyknięcia zegara, zewnętrzną zmianę pliku i asercje ochrony rewizji.
- **Podstawa oczekiwania** — uzgodnienie wspólnego terminu z [raportu 0.11.1](raport-0.11.1.md), podtrzymane w bieżącym zakresie. Starszy opis resetowania terminu na zapis w historycznej sekcji specyfikacji dotyczy wcześniejszego etapu. Nie zmieniano testu.
- **Kroki i oczekiwanie** — utworzyć zmienione karty, zmienić jeden plik w sposób symulujący zewnętrzny zapis, uruchomić kontrolowany cykl z kartą bez ścieżki, następnie zasymulować zmianę rewizji przed publikacją migawki. Oczekiwano zapisu pozostałych kwalifikujących się kart, zachowania konfliktowego pliku, pominięcia karty bez ścieżki i odrzucenia nieaktualnej migawki.
- **Wynik — PASS.** Wszystkie asercje przeszły. Konflikt zachował stan niezapisania i nie nadpisał treści na dysku. Pozostałe karty zostały zapisane w tym samym cyklu. Karta bez pliku oraz nowsza rewizja zostały zachowane.
- **Dowód** — `tests/_work/patch-0111-autosave-9ab59797f8904f199c2a483615252c44/results.log`. Próba automatyczna zegara i modelu, bez czekania na pięciominutowy cykl w zwykłym EXE.

## Raport E1 i checkpoint

**E1 — PASS.** Nie stwierdzono utraty danych w wykonanych próbach. Otwarte obserwacje użytkownika pozostają opisane w sekcji odbioru 0.15.1. Próby objęły świeży EXE, jedną złożoną mapę i wymienione zabezpieczenia zapisu. Brak testu awarii zasilania oraz nowych pomiarów wydajności. Wyniki 0.15.1 w [raporcie wydania](raport-0.15.1.md) pozostają dostępne jako wcześniejsze pomiary bazy. E1 nie tworzy próbek zgodności 0.16.0, paczek ani wyniku Setup lub aktualizacji online.

- **Ostatnia ukończona próba** — E1-05. Próby przerwane wymagające ponowienia — brak. Nie ma zależności od otwartych okien.
- **Git** — `master` na `f3c60f5`, zgodny z lokalnym `origin/master`. Nowe pliki robocze to dziennik i dwa pliki runnera E1. Kod aplikacji, główny EXE i pakowanie bez zmian. `tests/_work` jest ignorowany.
- **Następny krok po decyzji użytkownika** — przed E2 odczytać ten checkpoint i sprawdzić, czy HEAD nadal jest `f3c60f5`. Wybrać pierwszy scenariusz E2 i zweryfikować jego aktualne oczekiwania. Jeśli zaczynamy od edycji warstw, otworzyć osobną roboczą kopię mapy E1-04b w izolowanym Portable, zachowując oryginał i zapisane SHA-256. Dla próby wydajności użyć osobnej powtarzalnej mapy 60×60 i zanotować jej stan przed zmianą kodu.
