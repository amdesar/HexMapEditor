# HexMapEditor 0.14.1

## 1. Zmiany

- **Narzędzia.** Rysik zaczyna od 10, Gumka od 40. Każde pole ma własną wartość sesyjną i lokalne Undo. Kolory Rysika i wskaźnika są dostępne przy Rysiku. Aktywny Pędzel zachowuje ustawienia kształtu na pustej palecie i po utracie materiału. Warunek malowania nadal wymaga materiału.
- **Zmiana rozmiaru mapy.** Na bazie `eb1ceda` przy dodaniu jednego wiersza u góry i jednej kolumny z lewej test zmierzył przesunięcie zachowanego heksa o (48,4974, 42,0000) jednostek świata. Kreska pozostała w miejscu. Poprawka wyznacza przesunięcie wynikające z geometrii i parzystości siatki i stosuje je także do punktów, powierzchni oraz wycięć Gumki. Undo i Redo obejmują siatkę i rysunek jednym krokiem. Kreski poza mapą również są przesuwane.
- **Eksport.** `Library/Exports/Maps` przyjmuje kopię `.hexmap` oraz ZIP z mapą. `Exports/Images` przyjmuje PNG, JPEG i ZIP z samymi grafikami. PDF, DOCX i TXT otwierają dialog w `Exports/Text`. Można zapisać gdzie indziej. Po sukcesie wspólne okno otwiera rzeczywisty plik lub jego folder na żądanie. ZIP pokazuje bilans i zapisuje szczegóły w `Grafiki.txt`. Zasób fabryczny wymaga zgodności identyfikatora wpisu i treści PNG z generowanym zestawem. Zmodyfikowany obraz o tym samym ID nadal wymaga rozpoznania własnego źródła lub oznaczenia gotowego PNG.
- **Obraz mapy.** Skala startowa to mniejsza z 256 px i maksimum danego kadru. Okno pokazuje wymiary, limit, powód ograniczenia przy starcie i akcję „Ustaw maksymalną”. Po zmianie kadru lub formatu przelicza limit i sygnalizuje zbyt dużą wartość. PNG i JPEG korzystają z tych samych sprawdzonych limitów. Oryginały tekstur terenu i masek są kadrowane do rozdzielczości wyjściowej heksa w pamięci podręcznej eksportu. Tło bez rozmycia jest rysowane prosto ze źródła, z ustalonym kadrem, nasyceniem i kryciem. Zamierzone rozmycie nadal używa dotychczasowego bufora do 2048 px. Ikony i obiekty używają dostępnych obrazów zapisanych w mapie. Rysunek jest renderowany z geometrii. Trzy kadry, flagi Widoku i obsługa przezroczystości mają dotychczasową semantykę.
- **Informacje o heksach.** Nagłówek zawiera koordynat i wybraną nazwę, pod nim są krótkie pola i blok opisu. Separatory rozdzielają sekcje. PDF przelicza wysokość nagłówka i pierwszej treści przed złamaniem strony, DOCX używa natywnego powiązania nagłówka z następnym akapitem. Nazwę grafiki zastępuje słowo „grafika”, gdy brak czytelnej nazwy. Zachowano tabele, listy, formatowanie, obrazy, wybór pól, kolejność i ostrzeżenie o danych niewidocznych na mapie. TXT zachowuje znaki i akapity w UTF-8.
- **Obrazy w opisie.** Jeden lokalny PNG lub JPEG upuszczony na pole opisu trafia do istniejącego mechanizmu osadzania, z tymi samymi limitami i lokalną historią. W obrębie pola formularz oddaje obsługę plików edytorowi opisu. Upuszczanie map na pozostałe części okna nie zmieniło ścieżki.

Format mapy pozostaje Map12, a preset 5 zachowuje wagi. Zmiana wersji i pakowanie korzystają z istniejącego Setup i aktualizatora.

## 2. Skala, ostrość i pomiary

Przy zoomie 100% promień heksa to 28 logicznych px płótna. Zmierzona geometria krawędzi odpowiada 48,4974 × 56 px dla Pointy Top oraz 56 × 48,4974 px dla Flat Top. Średnica w eksporcie jest dłuższym wymiarem, więc 256 px odpowiada około **4,57×** skali geometrii edytora. Krótszy wymiar ma wtedy około 221,7 px przed zaokrągleniem obrazu. Skala monitora nie wchodzi do tego przeliczenia.

Porównano ten sam fragment z teksturą 1024 px, ikoną, obiektem i kreską w plikach z 0.14.0 i 0.14.1 przy 32, 64, 128 i 256 px. W skali 1:1 każdy piksel próbki zajmował jeden piksel przygotowanego wycinka. Dodatkowe wycinki powiększono do 500% i 1000% metodą najbliższego sąsiada, aby zobaczyć zapisane piksele, i interpolacją biliniową, aby pokazać rozmycie w odczycie. Drobne pasy tekstury w 32 i 64 px były w starym pliku zniekształcone przez aliasing drugiego próbkowania. W nowym pliku zlewają się w uśredniony kolor przy zbyt małym rozmiarze i wracają przy większej skali. Ikona, obiekt i kreska zyskują czytelność przy rosnącej rozdzielczości. Wielokrotne powiększenie ujawnia granice pikseli lub interpolację czytnika. Oryginalny plik nie zyskuje od tego szczegółów.

Budżet pozostaje 16 384 px na bok i 48 Mi pikseli. Obliczenie przed alokacją odrzuca zbyt duży kadr oraz rozmiar większy od limitu. Dodatkowy cache tekstur eksportu ma cel 32 MiB i może przechować jedną większą płytkę przy najwyższej dopuszczalnej skali. Eksport zapisuje jeden plik.

| Próbka, kadr „Tylko mapa” | px na heks | Wymiary | Render i zapis | Bajty | Szczyt procesu |
| --- | ---: | --- | ---: | ---: | ---: |
| 6×6 Pointy Top PNG | 32 | 181 × 153 | 0,04 s | 8197 | 93,5 MiB |
| 6×6 Pointy Top PNG | 64 | 361 × 305 | 0,02 s | 18766 | 94,7 MiB |
| 6×6 Pointy Top PNG | 128 | 721 × 609 | 0,03 s | 38524 | 96,9 MiB |
| 6×6 Pointy Top PNG | 256 | 1442 × 1217 | 0,05 s | 107695 | 103,6 MiB |
| 60×60 Pointy Top PNG | 145 | 7598 × 6562 | 0,86 s | 3624343 | 288,8 MiB |
| 200×200 Pointy Top PNG | 43 | 7467 × 6461 | 4,26 s | 5599498 | 305,6 MiB |
| 200×200 Pointy Top JPEG | 43 | 7467 × 6461 | 3,90 s | 9316954 | 259,6 MiB |
| 200×200 Flat Top PNG | 43 | 6461 × 7467 | 15,98 s | 4023591 | 305,6 MiB |
| 200×200 Flat Top JPEG | 43 | 6461 × 7467 | 15,54 s | 9410175 | 259,6 MiB |

Próbki zawierały teksturę, ikonę, obiekt, kreskę, mgłę i ograniczenie widoczności. Zapisane pliki ponownie otwarto, sprawdzając wymiary i piksel mapy. Pamięć to szczyt zestawu roboczego całego procesu do końca zapisu. Czas zależy od warstw i maszyny. To pomiary eksportu, bez pomiarów płynności edytora na 60×60.

## 3. Próby automatyczne i kontrola dokumentów

| Próba | Wynik |
| --- | --- |
| `Run-Patch0141Tests.ps1 -Case tools` | PASS. Rozmiary 10 i 40, odrębna historia, kolory oraz przełączenie pełnego i pustego presetu przez kontrolkę. Przy Pędzlu, Mgle i Ograniczeniu sprawdzono niezmienione położenie listy. |
| `-Case resize` | PASS. 34 zmiany po czterech krawędziach obu orientacji, w tym dodanie i usunięcie 1 lub 2 pól oraz równoczesna zmiana kilku krawędzi. Sprawdzono fazę gradientu, szerokość, otwór, kreskę poza mapą, Undo/Redo i odczyt zapisanych kopii. |
| `-Case archive` | PASS. Fabryczny obraz z przemianowanym wpisem, podmieniony obraz pod fabrycznym ID, dwa kadry jednego oryginału, liczniki i treść `Grafiki.txt`. |
| `-Case report` | PASS. 42 sekcje, wybór pól i długi opis z listą, tabelą i obrazem. DOCX zawiera natywne akapity, listę, tabelę, reguły utrzymania nagłówka i osadzony obraz. TXT zachowuje tekst i separatory. PDF ma cztery strony, przeszukiwalną warstwę tekstową z polskimi znakami oraz osadzony obraz. Sprawdzono ekstrakcję przez pypdf i łamanie stron w renderze Poppler. |
| `-Case drop` | PASS. Zdarzenie WPF z danymi FileDrop przyjęło PNG, odrzuciło `.hexmap`, a uszkodzony PNG nie zmienił opisu. Lokalny Undo i Redo odtworzyły tekst i obraz. Odczyt Map12 uwzględnił osadzony obraz. |
| `-Case scales`, `60` i cztery przypadki `200-…` | PASS według pomiarów wyżej. W 60×60 i 200×200 potwierdzono poprawność najwyższej skali i odmowę dla wartości o 1 px wyższej. |
| `Run-Patch0140Tests.ps1 -Case exports` | PASS. Trzy kadry, flagi Widoku i odczyt obrazu, samodzielna kopia mapy, ZIP-y, raporty i zachowanie dotychczasowego pliku po błędzie zapisu. |
| `Run-Patch0140Tests.ps1 -Case compat` | PASS. Osobne oryginalne mapy zapisane writerami 0.13.4, 0.13.5 i 0.13.6. Sprawdzono odczyt, kopię i ponowny odczyt wraz z grafikami, obrazem w opisie, maskami, obiektami i wagami. |

Próby narzędzi powtórzono po zauważeniu przyciętej dolnej ramki pola Gumki. W teście opisu poprawiono przygotowanie zaznaczenia i załadowanie tekstu, a następnie sprawdzono zdarzenie WPF oraz faktyczną historię opisu w oknie edytora.

## 4. Próby w zwykłym EXE

- Na kandydacie Portable otwarto własną mapę, sprawdzono obie wartości początkowe i widoczność kolorów. Z dialogu zapisano PNG 2328 × 1985 przy 256 px na heks. Potwierdzono domyślny `Exports/Images`, poprawną nazwę i trzy przyciski potwierdzenia.
- Na końcowym EXE z ZIP sprawdzono pełną ramkę rozmiaru Gumki. Na tej samej mapie dodano wiersz nad siatką, sprawdzono przesunięcie kreski wraz z zachowanymi heksami i cofnięto zmianę jednym Undo. Wyeksportowano ZIP z mapą do `Exports/Maps`. Okno podało 3 oryginały, 2 gotowe obrazy i 0 braków. „Otwórz folder” wyświetlił rzeczywisty folder z ZIP.
- Fizyczny gest przeciągnięcia z Eksploratora do innego okna pozostaje do sprawdzenia. Użyte narzędzie wykonuje przeciągnięcie w obrębie jednego okna. Sprawdzenie PDF obejmowało warstwę tekstową i render stron. Nie naciskano Ctrl+F w zewnętrznym czytniku. Nie przeprowadzano publicznej aktualizacji ani prób na instalacji lub Library użytkownika.

## 5. Checklista odbioru

| Zmiana | Czynność i oczekiwany wynik | Status |
| --- | --- | --- |
| Rysik i Gumka | Ustaw 18 i 51. Przełącz narzędzia i cofnij po jednej wartości. Kolory są widoczne wyłącznie przy Rysiku. | Kontrolki PASS, wartości domyślne i kolory w EXE PASS. |
| Pędzel i presety | Przejdź między pełnym i pustym presetem. Pole presetów pozostaje na miejscu, a pusty preset nie pozwala malować. | Kontrolki PASS. Fizyczne przewijanie listy pozostaje do odbioru. |
| Zmiana siatki | Dodaj wiersz u góry, potem dodaj lub usuń kolumny. Rysunek wskazuje zachowane heksy. Undo przywraca całość. | Automatycznie PASS w obu orientacjach. Ręcznie PASS dla wiersza u góry. |
| Katalogi i okno wyniku | Zapisz kopię, oba ZIP-y, obraz i raport. Sprawdź podpowiadany folder, kolejność przycisków i otwarcie wybranej lokalizacji. | Ręcznie PASS dla PNG, ZIP z mapą i otwarcia folderu. Pozostałe interakcje i zapis poza Library do odbioru. |
| Fabryczne grafiki w ZIP | Spakuj użyty fabryczny obraz i zmodyfikowany odpowiednik. Pierwszy ma opis „Grafika fabryczna (PNG)”. Drugi nie dziedziczy tej klasyfikacji. | Automatycznie PASS. |
| Obrazy | Porównaj trzy kadry i przełącz tło. Ustaw maksymalną skalę. Na 200×200 otrzymasz jeden plik w dopuszczalnej skali. | Automatycznie PASS. Ręcznie sprawdzono pojedynczą skalę startową 256 px i zapis PNG. |
| Raporty | Wyeksportuj krótkie wpisy i długi opis. Odczytaj polskie znaki we wszystkich formatach i znajdź nazwę przez Ctrl+F w PDF. | Treść i struktura PASS. Render PDF obejrzany. Ctrl+F w czytniku do odbioru. |
| Obraz w opisie | Przeciągnij PNG/JPEG z Eksploratora na tekst. Cofnij i ponów, zapisz i odczytaj mapę. Upuszczenie `.hexmap` poza opisem otwiera mapę. | Zdarzenie i ponowny odczyt PASS. Fizyczny gest do odbioru. |
| Zgodność i publikacja | Odczytaj trzy starsze próbki. Po opublikowaniu wydania pobierz Setup oraz ZIP z odznak README i sprawdź aktualizację online. | Mapy PASS automatycznie. Pobranie i aktualizacja do odbioru po publikacji. |

## 6. Paczki i Git

Wersja aplikacji 0.14.1. FileVersion i ProductVersion EXE oraz Setup to 0.14.1.0. Paczki są w `tests/_work/patch-0141-release/packages`. Portable zawiera EXE, `deployment.mode`, licencję i instrukcję. Kompilator Inno pobrał EXE z tej samej kompilacji. Porównanie `fc /b` potwierdziło identyczność głównego EXE i sprawdzonej kopii Portable.

| Plik | SHA-256 |
| --- | --- |
| `HexMapEditor.exe` | `DBDD13192D097AD74EA04453960371D98B4EA8B9D2C0AAD3459A403013D2A293` |
| `HexMapEditor-0.14.1-Setup.exe` | `1075367C3E7028A2D726058CD0BF22B520F17984FE883E22307B06C7C16B37B3` |
| `HexMapEditor-0.14.1-Portable.zip` | `F33EC594F6E958C23464BC720E1EF631A0542A3F64C591650D05C309BBF82FA8` |

Baza `eb1ceda` była czysta i zgodna z lokalnym `origin/master`. Zmiany wydaniowe są w jednym lokalnym commicie na `master`. Paczki i dane prób pozostały w ignorowanym `tests/_work`.

## 7. Opis pre-release’u

**HexMapEditor 0.14.1 — rysunek i eksport map**

Rysik i Gumka mają osobne rozmiary, a rysunek przesuwa się wraz z zachowanymi heksami przy zmianie rozmiaru mapy. Eksport podpowiada folder i dostępną rozdzielczość oraz pozwala otworzyć zapisany plik. Raporty PDF, DOCX i TXT zyskały wyraźne sekcje, a obrazy można upuszczać bezpośrednio na opis heksa.

Mapy nadal używają formatu Map12. Do testowego wydania `v0.14.1` dołącz `HexMapEditor-0.14.1-Setup.exe` i `HexMapEditor-0.14.1-Portable.zip`. Po publikacji sprawdź oba pobrania z README bez logowania.
