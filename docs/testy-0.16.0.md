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

## E2 — edycja, maski, historia i wydajność

### E2-01 — Zabezpieczenie checkpointu

- **Build i wejście** — HEAD `f3c60f5` (0.15.1). Trzy nowe pliki wskazane w E1, brak innych pozycji w statusie i brak diffu indeksu.
- **Oczekiwanie i wynik — PASS.** Sprawdzono pliki i zapisano wynik E1 w osobnym lokalnym commicie `55f80ed`. Kod i binaria identyczne z bazą. Próby E1 pozostają zaliczone bez powtórzeń. E2 używa nowych map w `tests/_work`; oryginał E1-04b pozostaje na miejscu.
- **Dowód** — `git show --stat 55f80ed`, `git diff f3c60f5 -- src HexMapEditor.exe`.

### E2-02 — Kontrolowany ruch Rączką i pomiar 60×60

- **Build i wejście** — kod `f3c60f5`, runner `tests/Run-Patch0150Tests.ps1 -Case drag -View wide`, katalog z markerem Portable. Tym samym profilem raport 0.15.1 mierzył 977 środków heksów. Sprawdzono założenia przed użyciem. Asercje E2 dodatkowo porównują oba stany maski i cały przebieg mgły, bez zmiany kodu produkcyjnego.
- **Kroki** — 60×60 Pointy Top, zoom 0,61, płótno w oknie o ustawionym `ClientSize=1240×880`, 977 środków heksów w obszarze płótna, 16 dodatkowych instancji z grupą kontrolną, promienie odkrywania i pola widzenia po 4. 32 pozycje, zegar próby 16 ms. Pozycja początkowa to środek pola (30,30) w indeksach od zera. Przesunięcia w jednostkach mapy dla t=n/32: x=160t+12 sin(10t), y=140t+100 sin(5t), przeliczane na całe piksele wejścia.
- **Oczekiwanie** — flagi Widoku sterują tym, które maski zasłaniają obraz. Przy każdej konfiguracji ruch zapisuje odkrycie wzdłuż całej trasy również przy ukrytej mgle, a pole widzenia przenosi się za obiektem bez modyfikowania bazy ograniczenia. Undo i Redo przywracają obie współrzędne, mgłę i wynikowe pole widzenia. Porównano też regułę zasłonięcia każdego heksa w czterech konfiguracjach z zapisanym stanem i obliczonym zasięgiem.
- **Wynik — PASS, automat z WinForms.** 32 zmiany pozycji odrysowane w każdym wariancie. Identyczny ślad odkrywania `source-aed1f`; asercje trasy, pozycji, mgły, pola widzenia, bazowego ograniczenia i Undo/Redo przeszły. Daty pomiaru 02.12.2026. Odstępy końca `Paint` płótna dla dwóch kolejnych widocznych pozycji, bez pomiaru prezentacji kompozytora.

| Mgła w Widoku | Ograniczenie w Widoku | Próbki | Mediana | p95 | Maksimum |
|---|---|---:|---:|---:|---:|
| Wł. | Wł. | 31 | 23,23 ms | 32,00 ms | 32,42 ms |
| Wł. | Wył. | 31 | 29,25 ms | 32,33 ms | 32,61 ms |
| Wył. | Wł. | 31 | 29,93 ms | 41,91 ms | 45,60 ms |
| Wył. | Wył. | 31 | 29,93 ms | 46,51 ms | 46,91 ms |

- **Wniosek** — główna próba jest zbliżona do wcześniejszych 23,33 / 31,13 / 31,89 ms tego profilu 0.15.1. Krótkie próby kontrolne służą ocenie funkcji i nie izolują kosztu danej maski. Nie odtworzono podstawy do optymalizacji.
- **Dowód** — `tests/_work/patch-0150-drag-a12821549cda4ffbb24b020d46b226ce/results.log`. Gest w zwykłym EXE ma osobny wynik.

### E2-03 — Fizyczne przeciągnięcie w zwykłym Portable

- **Build i wejście** — 0.15.1.0, kod `f3c60f5`, SHA-256 `4E7F2477DDAD91AE0CB1AAD927895FE7D2CC4CA463DE8BAF8E5A7967DDA10928`, kopia wcześniej zbudowanego EXE E1 w osobnym Portable z własną Library. Mapa 60×60 Pointy Top z profilu, Widok z obiema maskami, zoom dopasowania 30%. Osobna próba funkcji, bez porównywania jej czasu z automatem.
- **Pierwsza próba — NIE WYKONANO dla sojusznika.** Dwaj gracze kontrolni mieli wspólny punkt początkowy. Rączka przesunęła wierzchnią instancję `static-10`. Zapis własnej mapy potwierdził ruch tej instancji bez odsłaniania mgły. W osobnej mapie pominięto tylko nakładającą się instancję i powtórzono gest.
- **Oczekiwanie i wynik drugiej próby — PASS.** Gest myszy na zwykłym EXE przesunął sojusznika od (1454,92; 1260) do (2005,50; 1183,71). Odsłonięty pas pozostał na trasie, a pole widzenia przeniosło się w obszar celu. Ctrl+Z przywróciło widok początkowy, Ctrl+Y ponownie pokazało trasę i pole widzenia w celu. Zapis potwierdził zmianę położenia tylko `mover`, 79 pól z usuniętą mgłą i niezmienioną bazę ograniczenia. Ocena obrazu przed i po akcji, bez pomiaru czasu klatek podczas trzymania myszy.
- **Dowód** — `tests/_work/stabilizacja-0160-e2-portable/drag-verify.log`, `drag-ally-input.hexmap`, `E2 Sojusznik 60x60.hexmap`.

### E2-04a — Kontrola runnera edycji

- **Build i wejście** — kod `f3c60f5`, nowa mapa 10×8 z barierą terenu i trzema instancjami, izolowany Portable. Przeszło siedem asercji operacji oraz siedem porównań stanów po Undo.
- **Wynik — NIE WYKONANO do końca.** Przy sprawdzeniu dirty po ostatnim Undo runner odczytywał właściwość jak pole i zakończył się `NullReferenceException`, przed Redo i zapisem kopii. Poprawiono odczyt właściwości w runnerze. Oczekiwanie pozostaje to samo. Zachowano wszystkie migawki i plik wejściowy z próby.
- **Dowód** — `tests/_work/stabilizacja-0160-e2-edits-9897c4c23f904ab59dd0198057c0c5ea/results.log`. Błąd runnera bez zapisu wyniku do mapy.

### E2-04b — Edycja heksów, obiektów i grup oraz historia

- **Build i wejście** — `f3c60f5`, `tests/Run-StabilizationE2.ps1 -Case edits`. Mapa 10×8 Pointy Top z własną Library, pionową granicą terenu i trzema obiektami. Oczekiwania wynikają z bieżącego zakresu, utrzymanej granicy terenu wiadra oraz zasad grupy i usuwania wystąpienia z 0.10.0.
- **Oczekiwanie i wynik — PASS, automat z WinForms.** Zaznaczenie heksa, zmiana nazwy, pojedynczy stempel i wiadro. Żaden heks za granicą i żaden o innym terenie nie został pomalowany przez wiadro. Prostokąt zaznaczył dwa obiekty bez modyfikacji danych. Po zgrupowaniu Rączka przesunęła obie instancje o (40; 18) w jednostkach mapy, trzecia pozostała w miejscu. Rozwiązanie grupy zachowało instancje. Anulowane usunięcie nic nie zmieniło, potwierdzone usunęło tylko wskazaną instancję.
- **Historia i odczyt — PASS.** Siedem kroków Undo i siedem Redo porównano po kolei z migawkami heksów, obiektów, grup i rysunku. Cofnięcie do wejścia wyczyściło dirty; ponowienie je przywróciło. „Zapisz jako” i ponowny odczyt kopii zachowały końcowy stan Map12 i wersję zapisu 0.15.1. SHA-256 wejścia przed i po to `d6737436fbaa585e3eef2a73e5d91a72c3e9e673709ad191525bb3960670e1fb`. Test porównuje dane, a nie serializację sesji Undo.
- **Dowód** — `tests/_work/stabilizacja-0160-e2-edits-0f14395bde4a432385a42c3fb770ecd9/results.log`, migawki 00–07, undo/redo i `copy-read.json`.

### E2-05 — Rysik, Gumka, historia i zapis rysunku

- **Build i wejście** — `f3c60f5`, `tests/Run-StabilizationE2.ps1 -Case ink`. Osobna mapa 10×8, domyślna Gumka z zakresem tylko Rysik.
- **Oczekiwanie i wynik — PASS, automat z WinForms i rendererem.** Gest Rysika wytworzył jedną kreskę. Poprzeczny gest Gumki wyciął środek, oba końce pozostały widoczne. Po zakończeniu dokładnego przeliczenia porównano migawki po dwóch Undo i dwóch Redo. Kopia Map12 zachowała geometrię, a odczyt i ponowne wyrenderowanie dały ten sam zakres wycięcia. SHA-256 źródła przed i po to `375cd65d9da8037a624b99a053e228ee55fdcbbe2b124dddc9990188c30f4cb5`.
- **Dowód** — `tests/_work/stabilizacja-0160-e2-ink-167749a60c8e4e16b112bc647bb864af/results.log`, `stroke.png`, `erased.png`, `copy-render.png` i migawki. To próba funkcji, bez ponownego odbioru kanciastości kreski.

### E2-06 — Rysik i Gumka w zwykłym Portable

- **Build i wejście** — ten sam EXE co w E2-03, osobna kopia pustej mapy 10×8 z E2-05. Zoom 204%, grubość Rysika 10 i Gumki 40, zakres tylko Rysik.
- **Oczekiwanie i wynik — PASS.** Gest myszy utworzył kreskę, poprzeczny gest Gumki wyciął jej środek. Undo odtworzyło pełną kreskę, Redo ponownie pokazało przerwę. Ctrl+S zapisał na kopii Map12 jedną powierzchnię rysunku i wersję 0.15.1. Ponowny odczyt i sprawdzenie pikseli wykonano w E2-05. Odbiór dotyczy działania gestów, historii i zapisu rysunku.
- **Dowód** — obserwacja okna przed i po gestach oraz `tests/_work/stabilizacja-0160-e2-portable/ink-verify.log` i `E2 Rysik Gumka.hexmap`. Otwieranie tej mapy przez systemowy dialog przerwano, gdy narzędzie nie potwierdziło fokusu pola nazwy. Własną kopię otwarto przez argument EXE i wykonano gesty w edytorze.

## Raport E2 i checkpoint

**E2 — PASS.** Siedem kolejnych operacji mapy i osobny scenariusz rysunku przeszły dokładne porównania Undo/Redo i odczyt kopii. Wynik czterech kombinacji masek jest spójny z trasą, zapisaną mgłą i bieżącym polem widzenia. W zwykłym EXE osobno potwierdzono gest sojusznika z obiema maskami oraz gesty Rysika i Gumki. Wszystkie próby wykonano na Windows x64, linia builda systemu 26300, na osobnych mapach i Library w `tests/_work`. Pomiar nie obejmuje prezentacji przez kompozytor ani mapy z sesji użytkownika. Nie stwierdzono utraty danych ani podstawy do zmiany kodu produkcyjnego. Map12, presety i dystrybucja bez zmian.

- **Ostatnia ukończona próba** — E2-06. Próby przerwane wymagające ponowienia — brak. Próbę Rączki powtórzono po usunięciu pokrywającej się instancji z nowej próbki. Próbę edycji powtórzono po poprawieniu technicznego odczytu dirty przez runner. Zachowano obie pierwsze próby. Kopię testową Portable zamknięto po zapisie.
- **Dane i Git** — oryginał E1-04b nadal ma SHA-256 `C583EE9CD529AEB04F7B73393579F1C0ADE85AAE1A409C0F3DACB1163FEC90E7`. HEAD `55f80ed` zabezpiecza E1. Kod i EXE odpowiadają `f3c60f5`. Lokalny `master` wyprzedza `origin/master` o commit E1. W drzewie roboczym pozostały dziennik E2, dodatkowe asercje i izolacja runnera profilu 60×60 oraz dwa pliki runnera E2. Indeks jest czysty. Mapy i logi są w ignorowanym `tests/_work`.
- **Następny krok po poleceniu użytkownika** — przed E3 odczytać checkpoint, sprawdzić Git i dobrać krótkie scenariusze interfejsu oraz eksportu. E2 nie wymaga utrzymania żadnego okna ani powtórzenia zaliczonych prób. E3, Setup i paczki nie zostały rozpoczęte.
