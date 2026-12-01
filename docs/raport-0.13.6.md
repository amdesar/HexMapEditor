# HexMapEditor 0.13.6

## 1. Poprawki po odbiorze

- „O programie” jest dostępne w menu Pomoc. Na powitaniu usunięto przycisk oraz jego miejsce w układzie.
- Podpis wagi i udziału jest rysowany na półprzezroczystym pasku wewnątrz kafelka. Pod paskiem widać grafikę, a biała ramka obejmuje cały kwadrat. Wspólny edytor zachowuje przycisk usuwania i dotychczasowe losowanie.
- Menu wyglądu mgły i ograniczenia widoczności korzystają z ciemnego renderera aplikacji. Biały element pochodził z marginesu ikony lub zaznaczenia w domyślnym menu WinForms. Marginesy wyłączono w tych menu obsługujących pojedyncze polecenie.
- Podgląd gumki obejmuje wszystkie zaznaczone warstwy podczas gestu. Dane modelu zmieniają się dopiero po zatwierdzeniu całości, w jednym kroku Undo/Redo. Gdy trwa dokładne wycinanie kreski, pozostałe warstwy nadal używają podglądu aż do zatwierdzenia, anulowania lub błędu. Autozapis pomija niezatwierdzony gest. Kwalifikacja obiektów używa stanu mapy sprzed gestu i kryterium listy „???”, nawet jeśli ten sam gest odsłania mgłę.
- Osadzony preset można zapisać jako nowy. „Domyślny Kopia” dostaje propozycję „Domyślny Kopia 2”, a następnie pierwszy wolny numer, jeśli zajęte są kolejne nazwy. Nazwa jest sprawdzana ponownie przy zapisie. Po kolizji lub anulowaniu pozostaje roboczy preset, aktywna karta i wcześniejszy stan lewego panelu. Karty zamknięte już wcześniej w tej samej procedurze pozostają zamknięte. Zapisy częściowe pozostają dostępne.

## 2. Import z map i raport Library

**Plik → Importuj grafiki z otwartych map** pokazuje aktywną kartę jako początkowy wybór i pozwala dodać pozostałe. Ścieżki i numery odróżniają dokumenty o tej samej nazwie. Cztery zakładki grupują źródła z map, z grafikami obu masek w Terenach. Ikony i obiekty dostępne wyłącznie jako PNG oznaczane są jako „Gotowy obraz”. Parametry istniejącego kadru i efekty tła przechodzą do biblioteki, jeśli mapa je zawiera.

Zapis używa obecnego układu Library. Oryginał lub dostępny obraz pozostaje w katalogu kategorii, a metadane w podfolderze `Metadata`. Zgodność treści, kadru i odpowiednich parametrów powoduje pominięcie pozycji, a odrębne kadry pozostają odrębnymi wpisami. Raport po imporcie pokazuje wynik każdej pozycji. Błąd może zostawić wcześniej zapisany plik źródłowy bez metadanych. Gdy zastane metadane kategorii są nieczytelne, zapis dla tej kategorii jest wstrzymany, ponieważ wykrywanie duplikatów byłoby niepełne. Import nie edytuje dokumentów ani roboczych presetów.

**Biblioteka → Raport odwołań do oryginałów** czyta metadane czterech kategorii w starym i nowym układzie oraz sprawdza starsze katalogi `Sources`. Wynik uwzględnia źródła współdzielone i rozdziela znalezione odwołania, pliki bez znalezionych odwołań oraz przypadki niepewne. Przy ostrzeżeniach niewyjaśnione źródła trafiają do grupy niepewnej. Zakres nie obejmuje map, presetów, kolejki Import ani innych kopii biblioteki. Audyt nie wywołuje porządkowania metadanych i nie wykonuje zapisów. Wynik nie rozstrzyga, czy plik można usunąć.

Map12, format presetu 5 z wagami, układ Library oraz skrypty i mechanizm Setup/aktualizacji zachowano.

## 3. Weryfikacja metod i kontrolek

| Próba | Wynik |
| --- | --- |
| `Run-Patch0136Tests.ps1 -Case graphics` | PASS. Odczyt osadzonej mapy przy pustej próbnej Library, źródła czterech kategorii, maski, dwa kadry jednego obrazu, powtórzenie importu, niezmienione dane mapy i kontrolowany błąd zapisu. |
| `Run-Patch0136Tests.ps1 -Case audit` | PASS. Układ mieszany, współdzielone źródło, `Library/Sources`, nieczytelny wpis i osierocony plik. Porównanie list i treści plików potwierdziło brak zapisów. |
| `Run-Patch0136Tests.ps1 -Case preset` | PASS. Kolizja w ręcznym zapisie i w procedurze zamykania, zachowanie wagi, zwinięcia panelu i aktywnej karty, ponowienie zapisu oraz propozycje z numerami 2 i 3. |
| `Run-Patch0136Tests.ps1 -Case eraser` | PASS. Podgląd przed zwolnieniem przycisku i podczas oczekiwania na obliczenia Rysika, blokada autozapisu, anulowanie, zachowanie kwalifikacji zasłoniętego obiektu i jedno Undo całego gestu. |
| `Run-Patch0136Tests.ps1 -Case controls` | PASS. Cztery przyciski masek korzystają z ciemnego menu bez dodatkowego marginesu. Kafelek z wagą zachowuje pełny obszar grafiki i ramkę. |
| `Run-Patch0135Tests.ps1 -Case eraser` | PASS. Zależna próba ośmiu warstw, widoczności obiektów, historii, anulowania i wymuszonego błędu obliczeń Rysika. |

Renderowanie Rysika porównano kodem tych samych procedur trzech wersji, z tym samym wejściem. Dla próbki 0.13.4, 0.13.5 i 0.13.6 uzyskano po 36 obrazów PNG. Każda odpowiadająca sobie para miała tę samą sumę SHA-256. Próby objęły kliknięcie, odcinek i zakręt przy dwóch szerokościach i powiększeniach 100% oraz 400%, podgląd aktywnej kreski, wynik po zatwierdzeniu i krawędź po wymazaniu. Próbki miały wygładzone krawędzie. Kanciastego śladu nie odtworzono, więc renderer i geometria kresek nie otrzymały poprawki opartej na przypuszczeniu.

Próbę `graphics` powtórzono po poprawieniu danych obróconego kadru i przygotowaniu pustego katalogu docelowego. Porównanie Rysika powtórzono dla końcowego EXE po zmianie podglądu gumki.

## 4. Próby zwykłego EXE i ograniczenia

Uruchomiono końcowe Portable z ZIP z własną Library i dwiema mapami. Obejrzano powitanie bez „O programie”, oba ciemne menu masek, ciągłą ramkę kafelka i grafikę pod etykietą wagi. W oknie importu sprawdzono domyślny wybór aktywnej karty, wybór drugiej, pochodzenie grafik i oznaczenie gotowego obrazu. Zapisano pięć pozycji do czterech kategorii, w tym dwa kadry tego samego źródła, a powtórzona ikona została pominięta. Uruchomiono raport odwołań. Ręczny zapis osadzonego presetu zaproponował „Domyślny Kopia 2” i odrzucił zajętą nazwę z widocznym panelem. Procedura zamykania pokazała tę samą propozycję nazwy.

Podgląd gumki w trakcie gestu, ukrytą warstwę, cofnięcie i wymuszony błąd sprawdzono w próbach celowanych, bez oddzielnego odbioru wizualnego ruchu w Portable. Porównanie Rysika było próbą renderera, bez porównania fizycznych gestów między trzema oknami. Błąd zapisu importu i nieczytelne metadane raportu sprawdzono w testach metod. Nie wykonywano pomiarów mapy 60×60, instalacji Setup ani publicznej aktualizacji.

## 5. Checklista odbioru

1. Otwórz powitanie, a potem Pomoc w edytorze → „O programie” jest tylko w menu edytora.
2. Obejrzyj wariant z jasną i ciemną grafiką oraz menu PPM obu masek → grafika prześwituje pod etykietą, dolna ramka jest ciągła, a menu ma ciemne tło.
3. Przeciągnij gumką po kilku warstwach własnej mapy → efekt widać podczas ruchu, Escape przywraca stan, a po zatwierdzeniu jedno Undo przywraca cały gest. Ukrycie wybranej warstwy wymaga potwierdzenia pokazania i powtórzenia gestu.
4. Zapisz osadzony preset o zajętej nazwie podczas zamykania → program proponuje wolny numer. Wpisanie kolidującej nazwy nie nadpisuje pliku i pozostawia panel oraz robocze zmiany.
5. Zaznacz zasoby z dwóch kart i zaimportuj je dwukrotnie → odrębne kadry pozostają osobne, a ponowiony import pomija identyczne wpisy.
6. Uruchom raport po ręcznym przygotowaniu współdzielonego źródła → raport podaje liczbę odwołań i ostrzeżenia, a pliki biblioteki pozostają bez zmian.

## 6. Paczki i Git

Aplikacja `0.13.6`, FileVersion i ProductVersion `0.13.6.0`. Setup i Portable zbudowano z tej samej kompilacji. ZIP zawiera EXE, znacznik trybu, instrukcję i licencję. Porównanie `fc /b` potwierdziło identyczność głównego EXE i sprawdzonej kopii z ZIP. Artefakty są w ignorowanym `tests/_work/patch-0136-final/packages`.

| Plik | SHA-256 |
| --- | --- |
| `HexMapEditor.exe` | `A9CD9CF7A47231EC99F6A511BB3911DBABF1CEC0D0A3AB23C258427A068B7884` |
| `HexMapEditor-0.13.6-Setup.exe` | `59DCBEEBD0A6B49E4C4755920598613AA1B229970595FADEEB08F1037AB6D9D4` |
| `HexMapEditor-0.13.6-Portable.zip` | `4108B4E53E2BEE68AD62C3172871A94528FA2140D62A5E0CE87C88807E8859F7` |

Punktem wyjścia był czysty `master` na `14fb266`, zgodny z lokalnym `origin/master`. README wskazuje raport i oba załączniki pod dokładnym tagiem `v0.13.6`. Paczki i dane prób nie wchodzą do commita. Identyfikator końcowego commita i aktualny stan Git podano w podsumowaniu wykonania.

## 7. Opis pre-release’u

**HexMapEditor 0.13.6 — import grafik z map i podgląd selektywnej gumki**

Zasoby osadzone w otwartych mapach można dodać do Library, z zachowaniem dostępnych kadrów i efektów. Nowy raport Library pokazuje odnalezione odwołania do plików źródłowych oraz zaznacza niepewne przypadki. Selektywna gumka pokazuje działanie zaznaczonych warstw podczas ruchu i zatwierdza całość jako jeden krok cofania. Osadzony preset proponuje wolną nazwę przy zapisie. Poprawiono też wygląd menu masek i etykiet wag. Mapy nadal używają formatu Map12.
