# HexMapEditor 0.15.1

## 1. Szczegóły, klawiatura i panel

- Zwykłe etykiety WinForms traciły kontrast po wyłączeniu całego widoku szczegółów. Zamaskowany obiekt i grupa pokazują przygaszone etykiety oraz „???” zamiast wartości. Po zamaskowaniu znikają miniatura, stan i informacja o nakładce. Częściowo zamaskowana grupa pokazuje wyłącznie nazwy i ustawienia odsłoniętych członków. Progi i zasady zaznaczania pozostają takie jak w 0.15.0. W zwykłym EXE sprawdzono pojedynczy obiekt i zmianę widoku grupy z częściowej na pełną maskę, a następnie z powrotem bez zamykania panelu.
- W 0.15.0 wpisanie 60 w Kolumnach i naciśnięcie Tab przenosiło fokus na Nazwę. Pole liczbowe zatwierdzało tekst i chowało wewnętrzny edytor, zanim WinForms wybrał kolejny element. Teraz opuszczenie wewnętrznego pola zatwierdza wartość, a wejście klawiaturą ustawia fokus edycji po zakończeniu przejścia. Kolejność parametrów Pędzla odpowiada ułożeniu po lewej. W prostokącie Tab wcześniej omijał Obrót na rzecz Wypełnienia. W zwykłym EXE sprawdzono Nazwę, Kolumny z wartością 60 i Wiersze, oba promienie obiektu z przystankiem na przełączniku pola widzenia, omijanie wyłączonego promienia, prostokąt, trójkąt, kwadrat oraz HEX → R → G → B w osobnym wyborze koloru i edytorze gradientu. Sprawdzono także kierunek odwrotny. Celowana próba historii potwierdziła lokalne cofanie i walidację.
- Przycisk „Powiększ opis” stoi za polem rozmiaru czcionki. Wiersze działań grupy otrzymały tę samą stałą wysokość co „Usuń obiekt”. Przełączniki członków pozostają po prawej. Test kontrolowany zarejestrował odrysowanie nagłówka i uchwytu podczas ruchu, ograniczenie do minimum oraz utrzymanie fokusu WPF. We wszystkich trzech widokach wykonano fizyczny ruch w obu kierunkach w zwykłym EXE. Po puszczeniu sprawdzono miniaturę heksa, nagłówki, krawędzie przycisków i odsłaniane płótno. Narzędzie wykonuje przeciągnięcie od punktu do punktu i pokazuje stan po puszczeniu. Chwilowe zasłanianie miniatury i zachowanie w trakcie zatrzymania z wciśniętym przyciskiem nadal wymagają obserwacji.

## 2. Pomiary powitania

Ta sama próbna mapa 60×60 i ta sama odizolowana Library. Dla każdej akcji wykonano trzy osobne uruchomienia procesu i po trzy otwarcia w procesie. Otwarcie w działającym edytorze ponownie czyta ten sam plik po zamknięciu jego karty, z drugą kartą pozostawioną w tle. „Gotowy” oznacza widoczny formularz z fokusem w polu Nazwa albo widoczny edytor po pierwszym odrysowaniu mapy i zakończeniu przejścia z powitania. Pomiary uruchamiają kliknięcie rzeczywistej kontrolki w kompilacji testowej. Czas WPF obejmuje konstrukcję hosta, a odcinek od kliknięcia do kolejki obejmuje także walidację i odczyt pliku mapy. Rysowanie zmierzono dodatkowo bezpośrednio w obsłudze Paint.

Mediany w milisekundach. Drugi pomiar bazy wykonano bezpośrednio po końcowym kandydacie, ponieważ czasy między zakończeniem budowy okna a Paint wzrosły także w ścieżkach bez zmienionego kodu.

| Zdarzenie | 0.15.0, pierwszy pomiar | 0.15.1 | 0.15.0, powtórzenie |
| --- | ---: | ---: | ---: |
| Start procesu → powitanie, próby MRU | 307,11 | 326,88 | 320,80 |
| Nowy projekt → gotowy dialog, pierwsze kliknięcie | 70,44 | 78,04 | 77,30 |
| Nowy projekt, kolejne kliknięcia | 31,24 | 62,95 | 64,09 |
| MRU → gotowy edytor, pierwsze kliknięcie | 697,21 | 752,68 | 757,18 |
| MRU, kolejny powrót z edytora | 487,89 | 593,50 | 620,78 |
| Ponowny odczyt tego samego pliku w otwartym edytorze | 296,86 | 312,21 | 312,90 |

Przy pierwszym MRU w powtórzonej bazie i w 0.15.1 mediana konstrukcji hosta opisu na powitaniu wyniosła odpowiednio 212,0 i 222,2 ms. Kliknięcie i odczyt mapy do zakolejkowania przejścia zajęły 201,0 i 204,6 ms. Budowa okna i jego powłoki zajęła 152,0 i 153,6 ms, wczytanie Library 73,4 i 72,8 ms, a zakończenie konstrukcji 116,3 i 112,0 ms. Od końca konstrukcji do pierwszego odrysowania upłynęło 197,2 i 194,4 ms, z czego samo rysowanie zajęło 45,7 i 45,2 ms.

Porównanie z powtórzoną bazą daje zbliżony czas startu i wejścia z powitania. Rozrzut między seriami jest większy od zaobserwowanej różnicy między wersjami. Wynik nie uzasadnia deklarowania przyspieszenia.

0.15.0 wykonywał dopasowanie i odświeżenie zarówno w konstruktorze, jak i przy pokazywaniu okna. W przejściu z powitania 0.15.1 wykonuje je raz po ustaleniu geometrii widocznego okna. WPF ma nadal tę samą inicjalizację przed pętlą komunikatów. Nie uruchomiono dodatkowego edytora ani odczytu mapy na powitaniu. Po pierwszym przebiegu rozszerzono pomiar o sam czas Paint i ponowiono oba wydania. Końcowy pomiar 0.15.1 wykonano po ustaleniu kolejności pól Pędzla.

## 3. Eksport i metadane zapisu

- Wspólny dialog pokazuje rozmiar rzeczywistego pliku w B, KB, MB lub GB. Jednostki zmieniają się co 1024, także gdy zaokrąglenie wyświetliłoby 1024 w niższej jednostce. Liczba ma maksymalnie jedno miejsce po przecinku w zapisie polskim. ZIP zachowuje rozmiar archiwum. Zapis TXT w zwykłym Portable dał 227 792 B, wyświetlone jako **222,5 KB**.
- PDF, DOCX i TXT pokazują pod tytułem wersję ostatniego zapisu oraz wersję eksportera. „Jeszcze niezapisana” dotyczy dokumentu bez pierwszego zapisu. „Nieznana” dotyczy zapisanego pliku bez poprawnej metadanej. Zwykły zapis i udany autozapis aktualizują model otwartej mapy po faktycznym zapisie pliku. Raport TXT z Portable pokazał 0.15.0 jako ostatni zapis mapy i 0.15.1 jako eksportera. Bezpośrednio po eksporcie porównano SHA-256 mapy z wejściem i potwierdzono identyczność. Próba zapisu osobnej kopii potwierdziła 0.15.1 na obu liniach kolejnych raportów. Celowany test autozapisu przeszedł.
- Testy sprawdziły polskie znaki przez ekstrakcję tekstu PDF i podgląd Popplera. W dziesięciu próbkach nagłówek A10 pozostał przy opisie, długi opis przechodził na kolejną stronę. Test dokumentów sprawdził też obrazy, listy, tabele, separatory i natywne znaczniki akapitów DOCX. Nie wykonywano osobnego łamania stron w Wordzie.

## 4. Regresja map i Rysik

- Profil 977 heksów, 32 położenia Rączki, obie maski włączone. Odstępy po odrysowaniu płótna w 0.15.0 miały medianę **23,24 ms**, p95 **31,53 ms** i maksimum **32,65 ms**. W 0.15.1 wyniki to **23,33 ms**, **31,13 ms** i **31,89 ms**. Powtórzenie wykonano kolejno bez równoległego pakowania, ponieważ pierwsza równoległa próba miała p95 42,90 ms. Pozycja, wynik mgły i Undo/Redo były zgodne. Fizyczne przeciągnięcie sojusznika w Portable przy obu maskach także przeszło, z cofnięciem i ponowieniem ruchu. Pomiar Paint nie obejmuje prezentacji przez kompozytor Windows.

- Mapy zapisane oryginalnymi writerami 0.13.4, 0.13.5, 0.13.6, 0.14.1 i 0.15.0 otwarto, zapisano w osobnych kopiach i odczytano ponownie. Zweryfikowano grafiki, rysunek, opisy z obrazami, obiekty, obie maski i wagi. Formaty Map12, preset 5 z wagami i Library pozostają zachowane.
- Test renderera kształtu obejmuje łuk, ostry zakręt, okrągły punkt, podgląd i dokładne wycięcie Gumką. Prosty fizyczny gest w Portable przy rozmiarze 10 i zoomie 30% miał zaokrąglone końce po puszczeniu. Narzędzie nie odtwarza pojedynczego zakrzywionego gestu o kontrolowanym tempie. Zgłoszenie pozostaje otwarte, bez zmian renderera. Eksport obrazu z rysunkiem sprawdzono w istniejącej próbie celowanej.
- Odrębne obserwacje z odbioru 60×60 do dalszej diagnozy obejmują działanie wiadra, zoom i promienie 20. Nie blokują tego wydania.

## 5. Checklista odbioru

| Obszar | Czynność i wynik oczekiwany | Status |
| --- | --- | --- |
| Zamaskowany obiekt i grupa | Otwórz szczegóły, zasłoń i odsłoń obiekt oraz członków grupy. Zamaskowana nazwa, stan i rozmiar nie są ujawniane. Po odsłonięciu wracają. | Automatycznie i w zwykłym EXE. |
| Nowy projekt | Nazwa → Kolumny, wpisz 60, następnie Tab i dwukrotnie Shift+Tab. Fokus przechodzi przez Wiersze i wraca z zachowaną wartością 60. | Zwykły EXE przed i po, również test kontrolek. |
| Promienie | Przejdź między dostępnymi promieniami przez przełącznik pola widzenia. Ukryte pola nie uczestniczą w tabulacji. | Oba widoczne i selektywnie wyłączony promień w zwykłym EXE oraz w teście. |
| Pędzel | Sprawdź Tab i Shift+Tab dla prostokąta, trójkąta i dwóch parametrów. Kolejność odpowiada układowi. | Wszystkie trzy przypadki w zwykłym EXE i w teście. |
| Kolory | Przejdź przez HEX i R/G/B w osobnym wyborze koloru i osadzonym wybieraku gradientu. | W obu kierunkach w zwykłym EXE oraz w teście. |
| Powitanie | Otwórz Nowy projekt i mapę z MRU, a potem ten sam plik w otwartym edytorze. | Pomiary przed i po w teście. MRU i dialog sprawdzone w zwykłym EXE. |
| Prawy panel | Zwężaj i rozszerzaj Heks, Obiekt i Grupę. Przycisk opisu jest obok rozmiaru czcionki, działania grupy mają równe wiersze. Zatrzymaj ruch z przyciskiem nadal wciśniętym i sprawdź miniaturę, nagłówki oraz krawędzie. | Test odrysowania podczas ruchu i fokus WPF. Zwykły EXE po puszczeniu. Obserwacja przy wciśniętym przycisku do odbioru. |
| Rysik | Przy rozmiarze 10 porównaj kontur i tor wolnego łuku oraz szybkiego zakrętu podczas ruchu i po puszczeniu. Następnie sprawdź Gumkę i eksport. | Test renderera i prosta w zwykłym EXE. Fizyczny łuk i zakręt do odbioru. |
| Rozmiar eksportu | Wyeksportuj plik mniejszy i większy od 1 MiB. Zweryfikuj rozmiar oraz skopiuj ścieżkę. | Progi i obliczenia w teście, 222,5 KB w zwykłym EXE. |
| Wersje raportu | Wyeksportuj starszą mapę bez zapisu, zapisz kopię i wyeksportuj znów. Sprawdź również brak metadanej i mapę przed pierwszym zapisem. | Automatycznie PDF/DOCX/TXT. Starszy zapis w TXT ze zwykłego EXE. |
| 60×60 | Przesuń sojusznika z dwiema maskami, cofnij i ponów. Pozycja, mgła i widzenie mają odpowiadać gestowi. | Pomiar Paint, kontrola danych, fizyczny ruch i Undo/Redo w Portable. |
| Zgodność i paczki | Otwórz starsze pliki i zapisz kopie. Porównaj SHA-256 paczek. | Celowany test zgodności, końcowe Portable i zgodność bajtów. |

## 6. Paczki i Git

FileVersion i ProductVersion głównego EXE i Setup to `0.15.1.0`. Setup oraz Portable zbudowano z tej samej kompilacji. ZIP zawiera EXE, znacznik trybu, instrukcję i licencję. Porównanie binarne potwierdziło zgodność głównego EXE ze sprawdzonym Portable. Setup zbudowano bez zmiany mechanizmu instalacji. W tej łatce do próby w zwykłym EXE użyto Portable.

| Plik | SHA-256 |
| --- | --- |
| `HexMapEditor.exe` | `CDF3C50C8F5A321731A36CD2FCCAFDECCE65163F53A76A59D90284F305DD305C` |
| `HexMapEditor-0.15.1-Setup.exe` | `CC1676AF8DFCBB7DC85559318E3D274F2F8E97078271B4C103FCB8EB5CD36AF9` |
| `HexMapEditor-0.15.1-Portable.zip` | `60170965AA34BD097900983BDF2E7959839045D5BA8D2079CCEDEA145FDFA3F8` |

Paczki i logi są w ignorowanym `tests/_work/patch-0151-ready`. Baza `1439078` była czysta i zgodna z lokalnym `origin/master`. Zmiany wydania mieszczą się w jednym lokalnym commicie.

## 7. Opis pre-release’u

**HexMapEditor 0.15.1 — nawigacja, szczegóły i raporty**

Tab i Shift+Tab działają w polach liczbowych bez przeskakiwania fokusu. Prawy panel wyraźniej pokazuje zamaskowane obiekty i grupy. Okno eksportu podaje czytelny rozmiar pliku, a raporty PDF, DOCX i TXT pokazują wersję ostatniego zapisu oraz wersję eksportera. Mapy zachowują format Map12.

Do tagu `v0.15.1` dołącz `HexMapEditor-0.15.1-Setup.exe` i `HexMapEditor-0.15.1-Portable.zip`. Po publikacji sprawdź oba odnośniki README i porównaj SHA-256.
