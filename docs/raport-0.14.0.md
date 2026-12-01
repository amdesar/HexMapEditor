# HexMapEditor 0.14.0

## 1. Zakres

- **Gumka.** PPM na przycisku otwiera konfigurację. PPM na płótnie stosuje bieżący zakres w całym dokumencie. Przy samym Rysiku działa dotychczasowe czyszczenie, a pozostałe niepuste zakresy wymagają jednego potwierdzenia, jeśli operacja coś zmienia. Zasłonięte obiekty zachowują kwalifikację ze stanu sprzed operacji. Całe czyszczenie jest jednym wpisem Undo/Redo.
- **Library.** Presety trafiają do `Library/Presets`, a oryginały grafik terenów do `Library/Terrains`. JSON-y terenu są w `Terrains/Metadata`. Odczyt znajduje też poprawne wpisy w starszych folderach. Porządkowanie zachowuje bajty metadanych i sprawdza ponowny odczyt wraz z oryginałem przed usunięciem poprzedniego wpisu. Przy kolizji pozostaje starsza pozycja i zachowana jest jej ścieżka dostępu. Rozbieżne wpisy o tym samym ID są zgłaszane. Nieznane pliki i starsze `Sources` pozostają na miejscu. W razie niepewności co do pozostałych odwołań stara kopia oryginału jest zachowywana.
- **Raport odwołań.** Czyta nową i starszą strukturę, rozpoznaje współdzielone źródła i zgłasza niepełny odczyt. Sam raport nie porządkuje katalogu.
- **Import z otwartych map.** Ciemne zakładki, tabela i obszary puste. Kolumna „W bibliotece” pokazuje Tak, Nie lub Nie można sprawdzić. Domyślne ukrywanie identycznych wpisów działa według treści i dostępnych informacji o kadrze. Identyczność gotowego PNG rozpoznaje jego hash, w tym dla fabrycznych grafik. Ukrycie zaznaczonej pozycji usuwa ją z bieżącego wyboru.
- **Mapa i paczki.** Eksport `.hexmap` korzysta ze wspólnego zapisu Map12. Eksporty ZIP obejmują wykorzystane grafiki, z opcjonalną kopią mapy. Niewylosowane warianty i nieużyte pozycje presetów pozostają poza paczką. Maski trafiają do Terenów. Źródła z aktywnej Library są używane tylko po ustaleniu powiązania z użytym obrazem. Różne kadry mogą używać jednego pliku źródłowego. Gotowe PNG i braki pełnych źródeł są wykazane w podsumowaniu. ZIP zawiera obrazy do ręcznego importu i `Grafiki.txt`.
- **Obraz.** Renderer ma trzy kadry i przełącznik tła. Uwzględnia bieżącą widoczność warstw. Z wyłączonym tłem puste obszary są przezroczyste w PNG, a w JPEG mają neutralne tło. Render korzysta z transformacji geometrii mapy na docelową rozdzielczość.
- **Informacje o heksach.** PDF, DOCX i TXT mają ten sam wybór pól. Współrzędne są stałe, a sekcja powstaje po znalezieniu przynajmniej jednej wybranej informacji. Obiekty są przypisywane według środka na mapie. Zestawienie zawiera także dane zasłonięte w edytorze. Tekstowy PDF i edytowalny DOCX zachowują formatowanie, tabele, listy i obrazy opisów. TXT zapisuje tekst i akapity w UTF-8.

Zapis eksportu powstaje tymczasowo obok wskazanego celu i jest publikowany po powodzeniu. Otwarty plik projektu jest chroniony przed eksportem w to samo miejsce. Map12, preset 5 z wagami, Setup i aktualizator zachowują dotychczasowe mechanizmy.

## 2. Próby automatyczne

| Przypadek `Run-Patch0140Tests.ps1 -Case …` | Wynik |
| --- | --- |
| `library` | PASS. Przeniesienie ważonego presetu, stary katalog grafik z płaskimi i zagnieżdżonymi metadanymi, wspólne źródło dwóch kadrów, `Sources`, zachowanie obcego pliku, kolizja i ponowne wczytanie. Kontrola identyczności fabrycznej grafiki i stanu niepełnego sprawdzenia. Porównano treść biblioteki przed i po audycie. |
| `eraser` | PASS. Cały dokument, rozpoznanie zamaskowanego obiektu przed zdjęciem mgły, obiekt poza mapą z blokadą ruchu, zachowane tło, jeden krok Undo/Redo i pusty zakres bez akcji. |
| `compat` | PASS. Trzy osobne mapy zapisano kompilacjami writerów z commitów 0.13.4, 0.13.5 i 0.13.6. Każda zawierała teren z grafiką, ikonę, tło, obiekt, maski i opis z obrazem. Odczytane wagi wynosiły odpowiednio 1, 39 i 39. Zapisane kopie ponownie odczytano, a sumy oryginałów się nie zmieniły. |
| `exports` | PASS. Kopia Map12, oba ZIP-y, pominięcie niewylosowanego wariantu, deduplikacja, oznaczenie gotowych PNG, PDF z warstwą tekstową, DOCX z natywnymi elementami i TXT UTF-8. Dziesięć opisów dało dziesięć sekcji na siatce 10×10. Odczyt trzech rzeczywistych kadrów PNG i JPEG z neutralnym tłem. Symulowana odmowa zastąpienia i błąd zapisu zostawiły poprzedni plik oraz brak częściowego wyniku. |

Próbę zgodności rozszerzono po sprawdzeniu zakresu dawnych próbek. Nowe próbki są zapisywane przez oryginalny kod poprzednich wydań, przed wczytaniem w 0.14.0. Próbę eksportów powtórzono po poprawce łamania nagłówków i obrysów tabel w PDF oraz po uzupełnieniu asercji przezroczystości dla kadrów. Pierwszy wybór piksela w teście trafiał w widoczny obiekt przy krawędzi kadru.

### Obrazy 200×200

Domyślna średnica heksa 32 px, kadr „Tylko mapa”, włączone tło. Mapa miała malowany teren, grafikę terenu, ikonę, instancje obiektów, rysunek, mgłę, ograniczenie widoczności i tło. Każdy pomiar obejmuje render i zapis jednego pliku. Podana pamięć to szczyt zestawu roboczego całego procesu testowego do końca zapisu. Potem otwarto obraz z dysku i odczytano piksel oraz wymiary.

| Orientacja i format | Piksele | Czas | Bajty | Szczyt RAM |
| --- | ---: | ---: | ---: | ---: |
| Pointy Top PNG | 5557 × 4809 | 5,137 s | 5 514 124 | 339,0 MiB |
| Pointy Top JPEG | 5557 × 4809 | 4,921 s | 7 338 980 | 313,5 MiB |
| Flat Top PNG | 4809 × 5557 | 6,700 s | 2 955 569 | 339,1 MiB |
| Flat Top JPEG | 4809 × 5557 | 6,450 s | 7 366 066 | 313,5 MiB |

Przyjęty limit to 16 384 px na jeden bok i 48 Mi pikseli łącznie. Wymiary są sprawdzane przed alokacją, również dla obwiedni wychodzącej daleko poza mapę. Przy przekroczeniu komunikat proponuje niższą skalę lub mniejszy kadr. Limit rozmiaru dotyczy eksportowanego obrazu, a nie mapy w edytorze.

## 3. Ręczna próba zwykłego EXE i ograniczenia

W końcowym Portable otwarto własną mapę 10×10. Sprawdzono ciemne zakładki i tabelę importu. Po zatwierdzeniu próbny teren pojawił się w `Terrains` i zniknął z domyślnie filtrowanej listy. Wyłączenie filtra pokazało status „Tak”. Zaznaczenie tej pozycji i ponowne włączenie filtra wyzerowało licznik i wyłączyło przycisk Importuj.

Menu Plik pokazało pięć poleceń eksportu. Z jego dialogu zapisano PDF w testowym `Library/Exports/Text`. Czytnik Chromium wyświetlił polskie nazwy, formatowanie tekstu, obraz i tabelę. Z zapisanego pliku wyodrębniono i znaleziono frazę „Żółw błotny” w warstwie tekstowej oraz potwierdzono osadzony obraz. Computer Use zatrzymał próbę fizycznego Ctrl+F, ponieważ nie mógł zweryfikować adresu lokalnego PDF. Przy ponowieniu czytnik otworzył ten sam plik przez tymczasowy serwer nasłuchujący wyłącznie na `127.0.0.1`, lecz przy Ctrl+F narzędzie zgłosiło tę samą blokadę. Serwer po próbie wyłączono. DOCX otwarto biblioteką obsługującą dokumenty Worda, dodano akapit, a kopia zapisała się z obrazem i tabelą.

PDF jest tworzony w aplikacji przez osadzony PDFsharp GDI 1.50.5147 (MIT). Eksport nie wymaga Worda ani drukarki. DOCX zawiera natywny tekst i obrazy OpenXML. Układ stron PDF i DOCX może różnić się od edytora, zwłaszcza w bardzo wąskich tabelach. TXT pomija opisy składające się wyłącznie z obrazów.

Czytnikiem użytym do próby był Chrome for Testing 159.0.8154.6 z istniejącego cache Playwrighta. Plik `chrome.exe` znajdował się przed pracą w `%LOCALAPPDATA%\ms-playwright\chromium-1255\chrome-win64`. Uruchomiono go bez instalowania, z oddzielnym profilem w `tests/_work/patch-0140-pdf-viewer/profile`. Taki plik w cache może działać bez pozycji na liście aplikacji Windows. Pochodzenie wcześniejszego zapełnienia cache nie zostało ustalone. Przeglądarka służyła wyłącznie do próby i nie jest składnikiem ani wymaganiem HexMapEditor.

Przez interfejs nie wykonano pełnej sekwencji czyszczenia i cofania ani wszystkich zapisów eksportu. Wyniki odpowiednich prób sterowanych są w sekcji 2. Setup skompilowano i sprawdzono jego metadane. Instalacja, publiczna aktualizacja i pełna kampania pozostają poza przeprowadzonymi próbami.

## 4. Checklista odbioru

| Zmiana | Kroki | Wynik oczekiwany | Status |
| --- | --- | --- | --- |
| PPM Gumki | Na własnej mapie wybierz kilka warstw, kliknij PPM na płótnie, anuluj, a potem powtórz i potwierdź. | Anulowanie zachowuje stan, potwierdzenie czyści wybrane warstwy w całym dokumencie. | Logika PASS, próba komunikatu w EXE do odbioru. |
| Kwalifikacja i historia | Zaznacz Obiekty i Mgłę. Dodaj zamaskowany oraz widoczny zablokowany obiekt. Potwierdź czyszczenie, użyj Undo i Redo. | Obiekt zamaskowany przed akcją pozostaje, widoczny znika. Jeden krok historii. | PASS w próbie sterowanej. |
| Ukryte warstwy i zakres domyślny | Ukryj wybraną warstwę, kliknij PPM na płótnie. Sprawdź również sam Rysik. | Warstwę trzeba najpierw pokazać i ponowić akcję. Przy samym Rysiku działanie pozostaje dotychczasowe. | Do odbioru w EXE. |
| Presety i grafiki terenu | Otwórz kopię Library ze starszym i nowym układem. Zrestartuj i sprawdź polecenia otwarcia folderów. | Presety mają stabilne ID, wagi i kolejność. Grafiki mają działające kadry, a kolizja pozostawia starszą ścieżkę. | Odczyt, przeniesienie i kolizja PASS. Polecenia folderów do odbioru. |
| Audyt | Uruchom raport przy współdzielonym źródle w mieszanym układzie i porównaj pliki. | Odwołania są widoczne, a raport niczego nie zapisuje. | PASS w próbie sterowanej. |
| Import | Zaznacz posiadany kadr przy wyłączonym filtrze, po czym włącz filtr. Sprawdź obok wpis o innym kadrze. | Identyczny wpis znika razem z zaznaczeniem. Inny kadr pozostaje. | Ręczny filtr PASS. Porównanie i niepełny katalog PASS w testach. |
| Mapa | Wyeksportuj kopię, zachowując otwartą kartę, i ponownie otwórz kopię. | Map12 odczytuje się samodzielnie. Ścieżka karty i dirty nie zmieniają się. | Kopia i odczyt PASS w testach. |
| Mapa + grafiki ZIP | Rozpakuj paczkę z dwoma kadrami jednego źródła i niewylosowanym wariantem. | Jest jedna mapa. W kategorii występuje jeden plik wspólnego źródła, a niewylosowany wariant jest pominięty. | Zawartość ZIP PASS w testach. |
| Grafiki ZIP | Porównaj paczkę z poprzednią. | Zestaw obrazów jest ten sam, bez pliku mapy. Gotowe PNG są opisane. | Zawartość ZIP PASS w testach. |
| Obraz mapy | Eksportuj „Tylko mapa”, „Mapa i elementy poza nią” i „Bieżący widok” z różnym położeniem kamery. | Kadry odpowiadają obwiedni, rozszerzonej obwiedni i płótnu. Brak kontrolek i wskaźników edycji. | Trzy zapisane i odczytane kadry PASS w testach. |
| Tło i budżet | Eksportuj PNG i JPEG bez tła. Spróbuj dużej skali z odległym obiektem. | Przezroczyste puste piksele PNG, neutralne w JPEG. Przekroczony budżet daje komunikat przed alokacją. | PASS w testach. |
| 200×200 | Zapisz przy 32 px w obu orientacjach jako PNG i JPEG. | Każdy eksport kończy się jednym odczytywalnym plikiem o podanych wymiarach. | Cztery zapisy i odczyty PASS. |
| PDF | Zapisz heks z polską nazwą, tekstem i obrazem. Wyszukaj „Żółw błotny”. | Tekst można wyszukać, obraz i formatowanie są widoczne. | Ręczny zapis i wygląd PASS, wyodrębnienie frazy PASS. Ctrl+F do odbioru. |
| DOCX | Otwórz plik z opisem, tabelą i obrazem. Zmień akapit i zapisz kopię. | Akapity są edytowalne, a obraz i tabela pozostają. | Odczyt i zapis edytowanej kopii PASS w teście. |
| TXT i wybór pól | Wybierz same opisy dla dziesięciu opisanych heksów z mapy 10×10. | Dziesięć sekcji, polskie litery, akapity i brak obrazów. | PASS w testach. |
| Starsze mapy | Otwórz osobne pliki z 0.13.4, 0.13.5 i 0.13.6, zapisz kopie, odczytaj ponownie. | Grafiki, opisy, obiekty, maski i obecne wagi zachowane. Oryginały bez zmian. | PASS z trzema historycznymi writerami. |
| Błąd i odmowa zapisu | Anuluj dialog. Wybierz zajęty plik i odmów nadpisania. Spróbuj zapisu do niedostępnego miejsca. | Cel i mapa pozostają bez zmian, bez udawanego pliku końcowego. | Ochrona dysku PASS w teście. Osobne próby okien do odbioru. |
| Aktualizacja | Po publikacji uruchom aktualizację z poprzedniego Setup i porównaj pobrane paczki. | Wersja 0.14.0 i zachowana Library. Portable udostępnia właściwy ZIP. | Do odbioru po publikacji. |

## 5. Wydanie i Git

Wersja aplikacji `0.14.0`, FileVersion i ProductVersion `0.14.0.0`. Setup oraz Portable korzystają z jednego EXE. Portable zawiera EXE, znacznik trybu, instrukcję i licencję. Porównanie `fc /b` potwierdziło identyczność głównego EXE ze sprawdzoną kopią z ZIP. Artefakty są w ignorowanym `tests/_work/patch-0140-final/packages`.

| Plik | SHA-256 |
| --- | --- |
| Główny EXE i kopia z Portable | `7A3D89DE77257296E222E50A0B17B9B558991FDF6D3D6D392C0D95D08901267E` |
| `HexMapEditor-0.14.0-Setup.exe` | `C3B72631B8AE9874085DC2C28F7AD485D5B66761D91D52D59DB4B0A817EE4507` |
| `HexMapEditor-0.14.0-Portable.zip` | `8ECC49AC00F53F3C07BDC3EBBC1F0E260A1F5B5A373B1D2C145473F06851D530` |

Baza `4d2b845` pokrywała się z lokalnym `origin/master`. Indeks i katalog roboczy na starcie były czyste. README wskazuje dokładny tag `v0.14.0` i nazwy obu paczek. Dane prób oraz paczki pozostają poza lokalnym commitem. Identyfikator i status po commicie podano w podsumowaniu pracy.

## 6. Opis pre-release’u

**HexMapEditor 0.14.0 — eksport map, grafik i informacji o heksach**

Z menu Plik można zapisać osobną kopię mapy, ZIP z faktycznie użytymi grafikami, obraz PNG/JPEG oraz informacje o heksach w PDF, DOCX i TXT. Presety i grafiki terenów mają prostszy układ folderów, z obsługą istniejącej Library. Import z otwartych map pokazuje dostępność w bibliotece i domyślnie pomija już posiadane grafiki. PPM Gumki na płótnie czyści jej zakres w całym projekcie jako jeden krok cofania. Mapy pozostają w formacie Map12.
