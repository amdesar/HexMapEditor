# HexMapEditor 0.15.0

## 1. Przeciąganie na mapie 60×60

Próba własna zawierała 3600 heksów z regularnym układem terenu i obu masek, 17 instancji, grupę z ramką i ruchomego sojusznika z promieniami odkrywania oraz widzenia równymi 4. Powtarzano tę samą trasę na tym samym stanowisku i ustawieniach jakości. Z próby nie wynika wydajność mapy GM-a z inną gęstością masek, grafikami lub liczbą obiektów.

Pomiar porównuje odstępy po zakończeniu rysowania płótna dla kolejnych położeń obiektu, zmierzony zdarzeniem `Paint` po wywołaniu renderera. Nie obejmuje prezentacji klatki przez kompozytor Windows. Wejście w teście było kontrolowane, a ruch przechodził przez mechanizm przesuwania Ręczką. Widok główny zawierał 977 środków heksów przy zoomie około 61%. Widok kontrolny zawierał 175 przy około 146%. Każda próba główna i próba kontrolna z obiema maskami miała 32 aktualizacje. Dla kontroli z pojedynczymi maskami przy 175 heksach użyto po 4 aktualizacje ze względu na koszt bazy. Przy 3 odstępach p95 jest tu równe maksimum.

| Heksy | Widoczne maski | 0.14.1 mediana / p95 / max (ms) | 0.15.0 mediana / p95 / max (ms) |
| ---: | --- | ---: | ---: |
| 977 | Mgła i ograniczenie | 2206,22 / 4732,48 / 8823,59 | 24,37 / 31,31 / 31,62 |
| 977 | Mgła | 7297,24 / 8456,20 / 9360,70 | 29,09 / 31,42 / 31,75 |
| 977 | Ograniczenie | 4836,85 / 4956,30 / 4976,71 | 29,24 / 32,25 / 32,26 |
| 977 | Obie wyłączone | 29,68 / 36,15 / 41,98 | 30,19 / 32,43 / 33,68 |
| 175 | Mgła i ograniczenie | 10 771,22 / 11 156,98 / 11 780,88 | 30,18 / 32,86 / 33,53 |
| 175 | Mgła | 40 001,01 / 41 079,29 / 41 079,29 | 30,65 / 31,60 / 31,60 |
| 175 | Ograniczenie | 22 697,37 / 22 779,54 / 22 779,54 | 15,76 / 31,87 / 31,87 |
| 175 | Obie wyłączone | 30,06 / 39,59 / 44,58 | 30,53 / 32,63 / 32,72 |

W odrębnym pomiarze do bitmapy mediana warstwy obiektów spadła z 2055,93 do 0,75 ms, a wszystkich warstw z 2085,89 do 11,89 ms. Rysowanie warstw z pominięciem obiektów wyniosło około 11 ms. W głównej próbie bazowej mediana obsługi ruchu wynosiła około 0,55 ms. Koszt pochodził przede wszystkim z odejmowania wielokątów obu masek z obszaru widoczności obramowań. Obszar ten był budowany na nowo dla całej mapy przy każdym odrysowaniu, nawet gdy używano go tylko dla kilku obramowań.

Renderer wyznacza ten sam widoczny obszar w sąsiedztwie każdego faktycznie wyświetlanego obramowania lub zaznaczenia. Przeciąganie nadal przechodzi wszystkie odebrane odcinki trasy. Odkryty heks trafia do historii gestu raz i jest aktualizowany od razu. Próby potwierdziły tę samą pozycję końcową i identyczny wynik maski przed i po dla każdej porównywanej trasy. Undo i Redo przywracały pozycję i zakrycie heksów. Sprawdzono zgodność obszarów wycinanych wokół obiektów także w Flat Top.

W zwykłym EXE z Portable przeciągnięto Ręczką sojusznika przy włączonych obu maskach. Po zapisaniu kopii odczytano nowe współrzędne (1786,60, 1100,80) po ruchu z (1454,92, 1260,00) oraz 59 różnic w stanie mgły. Fizyczna próba wykorzystała widok całej mapy przy 30%. Pomiary 977 i 175 heksów wykonano oddzielnie w kontrolowanym oknie.

## 2. Prawy panel i Rysik

- **Panel.** Bazowy kod odrysowywał odsłonięty pas płótna i oba elementy uchwytu podczas ruchu, a resztę pozostawiał kolejce rysowania. Poprawka po zmianie geometrii wykonuje odrysowanie całego poddrzewa szczegółów w tym samym kroku i przycina płótno do granicy nakładki. Osadzony edytor WPF korzysta z osobnego okna potomnego, a Obiekt i Grupa nadal z dotychczasowego układu WinForms.
- **Próba kontrolek.** Heks, Obiekt i Grupa przeszły zwężanie i poszerzanie krokami od pojedynczych pikseli po duże skoki, ograniczenie do minimum oraz zakończenie gestu bez skoku po puszczeniu. Na końcowym buildzie podczas wywołań ruchu zarejestrowano zdarzenia odrysowania nagłówka i uchwytu we wszystkich trzech widokach. Fokus WPF i treść opisu zostały zachowane. W zwykłym EXE sprawdzono fizyczne ruchy w obu kierunkach dla heksa, obiektu i grupy oraz stan po odsłonięciu płótna. Zwykła próba bazowa heksa również zakończyła się prawidłowym obrazem. Narzędzie pokazuje stan po puszczeniu przycisku. Smugi, znikanie tytułu i zasłanianie treści w trakcie rzeczywistego trzymania myszy nadal wymagają oceny na żywo.
- **Rysik.** W 0.14.0 i 0.14.1 na tej samej mapie, przy zoomie 30% i rozmiarze 10, porównano kliknięcie i ten sam ukośny gest. Ślad po puszczeniu miał okrągłe odbicie i zaokrąglone końce w obu wersjach. Test renderera z próbkowanym łukiem i ostrym zakrętem porównał podgląd z ukończonym kształtem oraz sprawdził okrągłe wycięcie Gumką. Wynikowe PNG z 0.14.1 i 0.15.0 są bajtowo identyczne. Kod Rysika pozostał bez zmian. Fizyczny łuk, szybki zakręt oraz obraz podczas trzymania myszy pozostają do odbioru.

## 3. Eksport i dokumenty

Wspólne okno wyniku pokazuje wyróżnioną nazwę, pełną ścieżkę w kopiowalnym polu oraz rozmiar zapisanego pliku w bajtach. Wyśrodkowano przyciski pliku, folderu i zamknięcia w tej kolejności. Długa ścieżka pozostaje w polu o stałej szerokości. ZIP nadal podaje bilans i `Grafiki.txt`. W finale w zwykłym EXE zapisano ZIP na mapie 60×60. Okno pokazało 139 263 B, co potwierdzono z pliku, oraz dwa użyte obrazy fabryczne.

Na bazowej próbce PDF sekcja A10 i etykieta „Opis” zostały na końcu pierwszej strony, a pojedyncza linia opisu trafiła na drugą. W 0.15.0 każda sekcja, która zmieści się na pustej stronie, jest przenoszona w całości, gdy na bieżącej brakuje miejsca. Długi opis zachowuje podział na strony. Tytuł ma osobny odstęp i separator. DOCX wiąże tytuł, nagłówek sekcji i etykietę „Opis” z bezpośrednio następującą treścią za pomocą natywnych właściwości akapitów. Długie opisy mogą się łamać. TXT otrzymał separator także między tytułem a pierwszą sekcją.

## 4. Zgodność i Setup

- Writerami 0.13.4, 0.13.5, 0.13.6 i 0.14.1 utworzono osobne pliki z grafikami, opisem z obrazem, rysunkiem, obiektem, obiema maskami i wagami tam, gdzie istniały. Każdy odczytano i zapisano jako inną kopię. Odczytane modele i sumy wejściowych plików potwierdziły zgodność. Zachowano Map12 i preset 5 z wagami.
- W odizolowanym teście zainstalowano kod Setup 0.13.6, umieszczono w osobnej Library preset i grafikę terenu w tamtejszym układzie, a potem wykonano bezpośrednie przejście do Setup 0.15.0 z takim samym izolowanym identyfikatorem instalacji. Pliki danych, biblioteka i mapa zachowały bajty przed pierwszym startem edytora. Zakres instalacji i ścieżka zostały zachowane. Zwykły EXE 0.15.0 otworzył mapę i pokazał dotychczasowy preset jako zgodny z biblioteką. Błąd pomocniczego writera w pierwszej próbie wynikał z brakującego folderu starej kategorii grafik. Próbę powtórzono od świeżego izolowanego Setup.
- To próba lokalnego instalatora. Wykrywanie wydania, pobieranie i weryfikacja nowego załącznika przez klienta 0.13.6 pozostają do odbioru po publikacji.

## 5. Checklista odbioru

| Obszar | Czynność i oczekiwany wynik | Status |
| --- | --- | --- |
| Przeciąganie | Ręczką przesuń sojusznika na 60×60 przy dwóch maskach, każdej osobno i obu ukrytych. Powtórz po zbliżeniu. Pole widzenia śledzi obiekt, mgła zostaje odkryta na trasie, Undo i Redo odtwarzają oba stany. | Pomiary i Undo/Redo w kontrolowanym oknie. Rzeczywisty ruch i zapis z obiema maskami w zwykłym EXE. |
| Panel | Zwężaj i rozszerzaj Heks, Obiekt i Grupę. Zatrzymaj ruch z przyciskiem nadal wciśniętym. Odsłonięty pas ma być czysty, tytuł i treść widoczne, po puszczeniu brak skoku. Sprawdź minimum i fokus opisu. | Kontrolki i zdarzenia Paint PASS. Wszystkie trzy widoki po fizycznym geście PASS. Obraz w trakcie gestu do odbioru. |
| Rysik | Przy rozmiarze 10 zrób punkt, powolny łuk i szybki zakręt. Rozróżnij kąt toru od kanciastego obrysu. Sprawdź Gumkę oraz zapis obrazu. | Punkt i linia w obu starszych EXE porównane. Test kształtu i wycięcia PASS. Fizyczny łuk i szybki zakręt do odbioru. |
| Wynik eksportu | Wyeksportuj ZIP i inny format w głęboki katalog. Skopiuj ścieżkę. Sprawdź rozmiar, kolejność i kolory akcji oraz brak potwierdzenia po anulowaniu. | ZIP i rozmiar sprawdzone w EXE. Kontrolki i długa ścieżka PASS. Zapis pozostałych formatów i błędy sprawdzone w teście eksportów. |
| Dokumenty | Wyeksportuj wiele krótkich wpisów i długi opis. A10 z pojedynczą linią opisu przechodzi razem, a długi opis płynnie łamie się dalej. Odczytaj polskie nazwy, tabelę, listę i obraz. | PDF PASS na dziesięciu granicach strony i w próbce długiej. Ekstrakcja polskiego tekstu i podgląd Poppler PASS. DOCX sprawdzony z natywnymi znacznikami, fizyczne łamanie w Wordzie do odbioru. |
| Format i Library | Otwórz oryginały z 0.13.4, 0.13.6 i 0.14.1 oraz zapisz nowe kopie. Porównaj rysunek, opisy, grafikę, maski i wagi. | Automatycznie PASS, także z 0.13.5. Po izolowanym Setup otwarto oryginał 0.13.6 w zwykłym EXE. |
| Upgrade | Na odizolowanej wersji 0.13.6 uruchom docelowy Setup. Zachowaj katalogi i dane bez instalacji pośredniej. Po publikacji osobno przetestuj aktualizację online. | Izolowany Setup PASS. Publiczna aktualizacja do odbioru. |

## 6. Paczki i Git

FileVersion i ProductVersion aplikacji oraz Setup to 0.15.0.0. Paczki powstały z jednej kompilacji w `tests/_work/patch-0150-release/packages`. `fc.exe /b` potwierdził zgodność głównego EXE i sprawdzonej kopii z Portable. ZIP zawiera cztery pliki: EXE, znacznik trybu, instrukcję Portable i licencję.

| Plik | SHA-256 |
| --- | --- |
| `HexMapEditor.exe` | `2503C43B7F892C008D65B78C2B339E55E3D7E9BBBCF2467CB36002C76C9F39F8` |
| `HexMapEditor-0.15.0-Setup.exe` | `E11CC543249A2CD557E8A7544E59CC12B399BE099DF6E6CCD84E0C44DC6022B1` |
| `HexMapEditor-0.15.0-Portable.zip` | `EE7DE3C83D18B298EE8C1E896CCCF47F01640059C1F36BEEA6CD1C323690520D` |

Baza `44b46cd` była czysta i zgodna z `origin/master`. Commity robocze obejmują wydajność (`a38db86`), panel (`1eaeed0`) i eksport (`c3a18c6`). Osobny commit wydaniowy dołącza wersję, sprawdzone EXE, raport i końcowe próby. Dane i paczki pozostały w ignorowanym `tests/_work`.

## 7. Opis pre-release’u

**HexMapEditor 0.15.0 — przeciąganie obiektów i czytelniejszy eksport**

Przeciąganie obiektów na większych mapach z mgłą i ograniczeniem widoczności jest szybsze dzięki obliczaniu obrysów w sąsiedztwie obiektu. Prawy panel odrysowuje szczegóły wraz ze zmianą szerokości. Okno eksportu pokazuje pełną ścieżkę i rozmiar pliku, a raporty PDF i DOCX lepiej utrzymują nagłówki przy treści.

Mapy nadal używają formatu Map12. Do `v0.15.0` dołącz `HexMapEditor-0.15.0-Setup.exe` i `HexMapEditor-0.15.0-Portable.zip`. Po publikacji sprawdź oba pobrania z README i osobno przejście online z 0.13.6.
