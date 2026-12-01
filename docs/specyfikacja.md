# Specyfikacja użytkowa — HexMapEditor
Wersja 2.11. Stan decyzji 26 listopada 2026.
Istniejący projekt HexMapEditor-Codex. Bieżący przyrost 0.12.3. Karty i robocze presety opisuje sekcja 54, reguły zapisu i zamykania sekcja 55, a instalację i dystrybucję sekcje 56–59.

## 1. Cel i zasady odczytywania wymagań
Budujemy uniwersalny, jednoosobowy edytor map heksagonalnych na Windows. Pierwsze zastosowanie to kampania RPG, w tym mapy kosmosu, kontynentów i powierzchni planet. Treści użytkownika nie ograniczamy do konkretnego świata ani systemu RPG. Nie implementujemy reguł podróży, dni, encounterów, kart postaci ani modułu walki.
Ten dokument określa zachowanie produktu, nie języki, frameworki, format wewnętrzny ani bibliotekę renderowania. Wykonawca ma dobrać i krótko uzasadnić technologie. Wymagania początkowe opisywały nowy prototyp; obecnie rozwijamy istniejącą aplikację Windows Forms / GDI+ bez rozpoczynania od nowa. Funkcje docelowe nie są automatycznie funkcjami ukończonego przyrostu.
Sekcje 2–15 opisują zakres docelowy. Sekcja 16 wyznacza pierwszy przyrost. Całości nie należy wykonywać jednym wielkim zadaniem. Funkcje odłożone oznaczono wprost. Przykładowe nazwy i treści nie są gotowymi pakietami do dołączenia.

## 2. Samodzielny program offline
Gotowy program uruchamia się na komputerze bez internetu. Nie wymaga konta, serwera sieciowego, abonamentu, API ani pobierania dodatkowej zawartości przy zwykłym uruchamianiu. Możliwy instalator lub wersja przenośna — wybór należy do wykonawcy. Uruchamianie ma być wygodne, przez dwuklik, bez ręcznego wpisywania komend i uruchamiania serwera.
Internet podczas tworzenia aplikacji, pobierania narzędzi i budowania jest dopuszczalny. Nie mylić trybu offline produktu z odcięciem internetu środowisku programistycznemu. Wszystkie elementy potrzebne do działania danej dostarczonej wersji muszą być dostępne lokalnie.
Interfejs, pomoc dla użytkownika i komunikacja z użytkownikiem po polsku. Nazwy wewnętrzne kodu dobiera wykonawca. Aplikację obsługuje jedna osoba; obraz można pokazywać na Discordzie przez udostępnianie okna.

## 3. Siatka, współrzędne i stan początkowy
Liczba kolumn i wierszy jest niezależna, od 1 do 200 w każdej osi. Dopuszczalne m.in. 1×1, 10×1, 20×30, 60×60 i 200×200. Wartości muszą być całkowite. Żadna oś nie może być zerowa, ujemna ani przekraczać 200.
Nowa mapa domyślnie: 15 kolumn × 10 wierszy; nazwa „Nowa mapa”. Każde otwarcie dialogu Nowa mapa proponuje te wymiary, bez dziedziczenia wymiarów poprzedniej mapy. Przy obu osiach widoczny zakres 1–200. Przy starcie i utworzeniu mapy pokaż całość wyśrodkowaną z marginesem, uwzględniając lewy panel. Prawy panel jest nakładką celowo pomijaną przy Dopasuj.
Obsługiwane dwie orientacje heksów: wierzchołkiem do góry i płaskim bokiem do góry. Można wybrać orientację nowej mapy i zmienić ją później. Zmiana zachowuje logiczne przypisanie danych do pól. Nie zakładać, że zmiana orientacji zachowa identyczne geometryczne sąsiedztwo: zastosować spójne, udokumentowane mapowanie.
Każdy heks ma współrzędne, np. E15, AE3. Konwencję techniczną i identyfikatory ustala wykonawca, ale muszą być stabilne i jednoznaczne.
Tryby etykiet przełączane w kolejności: Osie → W polach → Brak. Domyślnie Osie dla nowych map. Osie: przynajmniej litery nad mapą i liczby po lewej, zgodnie z pozycjami pól. W polach: etykieta blisko dołu heksu, nie na środku. Przy oddaleniu wolno ograniczać etykiety dla czytelności. Tryb Brak usuwa tylko napisy na mapie, nie dostępność współrzędnych w panelu i pasku stanu.

## 4. Nawigacja i płynność
Kółko myszy przybliża i oddala mapę względem kursora. Zoom nie zmienia danych ani wymiarów mapy. Można przesuwać widok. Przytrzymanie środkowego przycisku myszy pozwala przesuwać mapę niezależnie od aktywnego narzędzia.
Wskaźnik procentowy pokazuje skalę względem bazowego rozmiaru rysowania; tooltip wyjaśnia znaczenie. Kliknięcie ustawia 100%, zachowując środek bieżącego widoku. Przycisk Dopasuj pokazuje całą mapę z marginesem i centruje ją. Nie potrzeba osobnych przycisków plus/minus ani dublującego resetu kamery.
Przełączenie orientacji i dopasowanie kamery mają pojawić się razem, bez widocznej klatki ze zmienioną orientacją i starym dopasowaniem. Nie wymagamy ozdobnej animacji.
Celem jest wygodna, płynna praca; nie wymagamy konkretnej liczby FPS. Typowe mapy są mniejsze od maksimum. Widok całej bardzo dużej mapy może być mniej płynny, lecz zwykły przybliżony widok powinien działać sprawnie. Nie wolno przedstawiać czasu pojedynczego obliczenia jako dowodu płynności całej aplikacji.

## 5. Layout
Estetyka: ciemny, czytelny interfejs, bez przeładowania.
Górny pasek ma trzy grupy: po lewej Nowa/Otwórz/Zapisz/Zapisz jako/Undo/Redo; w środku nazwa mapy i gwiazdka przy niezapisanych zmianach; po prawej wymiary/orientacja/etykiety/procent zoomu/Dopasuj/Biblioteka. W węższym oknie całe grupy mogą przejść do kolejnego rzędu. Przyciski nie mogą być ucinane; teksty „Zapisz *” i wymiary nie zawijają się wewnątrz przycisku. Długą nazwę można skrócić z pełnym tooltipem. Zapisz ma wyróżniać niezapisane zmiany, a po zapisie być spokojniejszy wizualnie.
Lewy panel, względnie wąski: Przybornik, Teren, Ikony, Obiekty. Przycisk zwija go do wąskiego paska służącego wyłącznie ponownemu rozwinięciu. Nie zamieniamy panelu w miniaturowy zestaw ikon narzędzi. Długie sekcje przewijają się niezależnie, szczególnie Teren; zapewnić dostępność przy niskim oknie.
Zwinięcie/rozwinięcie lewego panelu nie zmienia skali ani pozycji mapy na ekranie; może tylko odsłonić lub zasłonić obszar. Nie uruchamia Dopasuj.
Prawy panel jest wyraźnie szerszy od lewego, do wygodnego czytania. Nie narzucamy pikseli ani proporcji. Jest ukryty bez zaznaczenia, pokazuje szczegóły klikniętego heksu lub obiektu, ma przycisk zamknięcia. Nakłada się na mapę bez jej skalowania, przesuwania czy ponownego dopasowania.
Dolny pasek: współrzędne pod kursorem, widoczne/wszystkie pola, orientacja oraz rzetelnie opisane informacje wydajnościowe, jeśli są mierzone.

## 6. Heks i jego dane
Heks posiada typ terenu, wygląd wypełnienia, opcjonalną nazwę własną i opis, stan mgły oraz przypisane ikony. Treść jest dowolna. Nie narzucamy kategorii planet, miast, gór itp.
Wypełnienie to ALBO kolor, ALBO grafika. Grafika zastępuje widoczne wypełnienie kolorem. To nie wyklucza oddzielnych ikon ani tła całej mapy.
Typ terenu to co innego niż nazwa własna i opis. Zmiana terenu nie wykonuje zamiany słów w notatce. Przykład: zmiana Gór na Wodę nie usuwa nazwy „Przełęcz Cieni” ani wpisanego opisu.
Opcjonalne, czysto informacyjne pole trudności terenu pozostaje do rozważenia, poza pierwszą wersją. Nie liczymy na jego podstawie czasu ani kosztu podróży.

## 7. Narzędzia
Wybór terenu i wybór narzędzia są niezależne. Zmiana terenu nie aktywuje Pędzla i nie wyłącza Wiadra.
Zaznacz: kliknięcie wybiera heks i pokazuje panel; przeciągnięcie przesuwa widok bez przypadkowego zaznaczania. Próg odróżnienia dobiera wykonawca.
Rączka: przesuwa widok bez wybierania pól.
Pędzel: maluje aktywnym terenem kliknięciem i przeciąganiem. Jedno ciągłe pociągnięcie jest jedną operacją Undo.
Wiadro: wypełnia spójny obszar sąsiadujących heksów tego samego logicznego typu terenu. Nie zmienia oddzielonych obszarów na całej mapie. Zastępuje typ i wypełnienie, zachowując nazwę własną, opis, mgłę, niezależne ikony i obiekty. Jedno użycie to jedna operacja Undo. Kolor sam w sobie nie definiuje tożsamości typu.
Pędzel i Mgła mają proste rozmiary: 1 pole; pole i pierwszy pierścień (7); pole i dwa pierścienie (19); pole i trzy pierścienie (37). To zakres heksowej odległości, niezależny od zoomu; na brzegach uwzględnia tylko istniejące pola. Podgląd zakresu przed kliknięciem nie zmienia danych.
Reset: czerwony akcent, kosz, nazwa „Reset”. Usuwa nazwę, opis, przypisane ikony i indywidualne wypełnienie, przywracając neutralny teren; usuwa też mgłę, odkrywając pole. Nie usuwa heksu, współrzędnych, tła mapy ani niezależnego obiektu nad polem. Domyślnie działa pojedynczym kliknięciem. Opcjonalne „Reset przeciąganiem” włącza ciągłe resetowanie; jedno przeciągnięcie to jedna operacja. Bez powiększonego pędzla resetowania. Undo przywraca całą zawartość, także mgłę.

## 8. Mgła wojny
Stan zakrycia jest zapisywany dla heksów, ale nie niszczy ich danych. Mgła całkowicie zakrywa wygląd: różne zakryte pola wyglądają jednakowo, bez ujawniania koloru, grafiki i przypisanych ikon.
Narzędzie ma jawne tryby Zakryj/Odkryj, kliknięcie i przeciąganie. Zakrywanie nie odkrywa zakrytego pola przez ponowne dotknięcie. Odkrycie pozostaje do czasu ponownego ręcznego zakrycia. Jedno pociągnięcie to jeden krok Undo.
Kliknięcie zakrytego heksu pokazuje współrzędne, lecz nazwę, opis i typ zastępuje „???”, bez próbki ujawniającej wygląd. To maskowanie interfejsu, nie szyfrowanie pliku. Edycja ukrytej treści wymaga świadomego odkrycia.
W panelu jest przełącznik Zakryty/Odkryty, również dla zakrytego pola. Obie drogi sterowania muszą używać tego samego stanu.
Automatyczne odkrywanie przez obiekty oraz oświetlenie nie należą do bieżącego zakresu. Zachowanie swobodnych obiektów względem mgły wymaga rozstrzygnięcia przed ich wspólnym wdrożeniem; nie zakładać automatycznie, że statek drużyny ma być niewidoczny.

## 9. Teren i zestawy terenów
Sekcja nazywa się Teren. Pozycje mają nazwę, próbkę koloru lub grafiki, edycję i usunięcie. Edycja nazwy/wyglądu typu NIE zmienia wcześniej pomalowanych pól. Usunięcie pozycji z listy również ich nie zmienia i nie usuwa użytych plików. Dane historycznie zastosowanego wyglądu muszą pozostać odtwarzalne.
Czytelne okno edycji terenu: nazwa, wybór koloru lub grafiki, podgląd, Zastosuj i Anuluj. Nie wymagać od użytkownika zgadywania, że musi zamknąć picker kliknięciem poza nim, aby znaleźć drugi zapis. Anuluj nie zmienia danych.
Zestawy terenów są trwałymi kolekcjami używanymi w wielu mapach. Dostarczamy tylko Domyślny, z neutralną bazą: Teren neutralny, Woda, Równina, Góry, Pustynia, Czerń/Pustka. Inne zestawy tworzy i nazywa użytkownik.
Można zapisać bieżącą paletę jako nowy zestaw, świadomie aktualizować zapisany zestaw, wybrać zestaw przy tworzeniu mapy i przełączać podczas pracy. Przełączanie nie przemalowuje mapy. Robocze kopie w projekcie są odseparowane od biblioteki. Powrót do wcześniejszej roboczej palety nie gubi jej niezapisanych do biblioteki zmian. Projekt odtwarza potrzebne palety i powiązania po otwarciu. Format przechowywania dobiera wykonawca.

## 10. Biblioteka i przygotowanie grafik
Biblioteka znajduje się w podfolderze Library obok gotowego programu, na tym samym dysku. W development jest w głównym folderze projektu. Nie w Dokumentach ani w bazie przeglądarki. Nie dodajemy teraz wyboru innej lokalizacji.
Kategorie co najmniej: tła całej mapy, grafiki heksów, ikony, obiekty. Nie narzucamy angielskich nazw folderów. Przycisk Biblioteka otwiera folder w Eksploratorze. Po imporcie zasoby pozostają do ponownego używania także przy innych mapach.
Program sprawdza zapis do folderu; brak uprawnień daje czytelny błąd, nie ciche przeniesienie danych ani wymaganie uruchamiania jako administrator. Dystrybucję należy dopasować do pracy w zapisywalnym folderze użytkownika. Aktualizacja, budowanie i deinstalacja nie mogą bez ostrzeżenia usuwać własnej biblioteki.
Import przez przyciski odpowiednich kategorii. PNG preferowany; JPG również obsługiwany. Zachowujemy przezroczystość PNG. Nie wymagamy od użytkownika przygotowania dokładnych wymiarów i proporcji.
Okno podobne do kadrowania awatara: przesuwanie, przybliżanie, oddalanie i wybór fragmentu; podgląd heksu lub ikony, zatwierdzenie/anulowanie. Obraz heksu prezentowany w sześciokątnym kształcie. Rozdzielczość, maskowanie i sposób przechowywania ustala wykonawca.
Ikona może mieć przezroczyste albo celowo zachowane tło. Nie usuwać tła automatycznie. PÓŹNIEJ: opcjonalne lokalne usuwanie tła, nieograniczone wyłącznie do jednego koloru. Dobór narzędzia, modelu, warunków rozpowszechniania i rozmiaru pozostawić na ten etap; podstawowy import ma działać bez tej funkcji. Jakość ważniejsza od minimalnego czasu; nie obiecywać idealnych wyników.

## 11. Ikony i obiekty
Ikona jest przypisana do heksu. Obiekt ma niezależne położenie i może swobodnie leżeć również na granicy pól. Nie zastępować obiektu ręcznym przestawianiem ikony między heksami.
Panel ikon: dwa rzędy ulubionych i dwa ostatnich; orientacyjnie 5–6 ikon w rzędzie, do dopasowania wizualnego. Limit ulubionych odpowiada pojemności dwóch rzędów. Nie usuwać ulubionych przez samo zwężenie okna. Pełna biblioteka w osobnym oknie z miniaturami, wyszukiwaniem po nazwie i zarządzaniem ulubionymi. Zestawy ulubionych nie należą do pierwszej implementacji.
Obiekt: własna grafika, nazwa, opis, położenie, opcjonalna informacja o właścicielu. Kliknięcie używa tego samego prawego panelu co heks. Bez systemu statystyk konkretnego RPG.
Obszar kontaktu obiektu jest kołem wokół jego środka, z określonym promieniem. Podświetlamy wszystkie heksy dotykane przez ten obszar, także przy styku z krawędzią. Nie tylko pole pod środkiem, nie prostokąt obrazu. Promień i jego kontrolkę projektuje wykonawca. Podgląd/podświetlenie nie zmienia właściwego wypełnienia. Po odejściu obiektu pole wygląda jak wcześniej.
Pozycje i kontakt są niezależne od zoomu. Przed wdrożeniem ustalić i przetestować zachowanie obiektów przy zmianie orientacji i przycinaniu mapy; rozszerzenie nie może zostawiać obiektu nad inną treścią przez przypadkowy błąd przeliczenia.

## 12. Rozszerzanie i zmniejszanie mapy
Dodawanie i usuwanie wierszy/kolumn z KAŻDEJ strony: góra, dół, lewo, prawo. Chodzi o zmianę istniejącej mapy, nie tworzenie nowej.
Formularz każdorazowo startuje od czterech zer. Wartości odnoszą się do bieżącego stanu: +2 dodaje dwa z danej strony, −2 usuwa dwa, 0 nic nie zmienia. Ponowne otwarcie po Zastosuj lub Anuluj znów zeruje formularz. Podgląd obecnego i wynikowego rozmiaru, czytelny kierunkowy układ i informacja „+ dodaje, − usuwa”. Dopiero zatwierdzenie modyfikuje mapę.
Końcowy rozmiar w każdej osi musi wynosić 1–200. Przykład: mapa 10×1 nie może stracić jedynego wiersza. Nie przyjmować zera, ujemnych wartości wynikowych ani przekroczenia maksimum; blokować z wyjaśnieniem.
Rozszerzanie zachowuje treść, względny układ i sąsiedztwo starych pól. Dotyczy to także dodania pojedynczego wiersza/kolumny od góry lub lewej: naprzemienne przesunięcia heksów nie mogą rozsypać starego obszaru. Współrzędne wyświetlane mogą się przeliczyć; tożsamość i dane nie mogą się zgubić. Mechanizm geometryczny dobiera wykonawca.
Nowe pola mają stan domyślny. Usuwanie ostrzega o stronie, zakresie i utracie danych, wymaga potwierdzenia. Anulowanie nic nie zmienia. Cała zmiana wymiarów to jeden krok Undo, przywracający także usunięte opisy, grafiki i mgłę. Zmiana orientacji jest zapisywana i oznacza projekt jako zmieniony, ale nie musi należeć do Undo/Redo.

## 13. Notatki jako czytelna strona
Prawy panel domyślnie pokazuje tytuł i treść do czytania, nie stale aktywne pola formularza. Ołówek uruchamia edycję; nazwa i opis mogą mieć osobne wejścia. Zastosuj/Anuluj. Nie gubić po cichu roboczej treści przy zmianie zaznaczenia czy zamykaniu panelu — zapewnić jawne rozstrzygnięcie.
Prosty edytor: pogrubienie, kursywa, podkreślenie, akapity i wcięcia, listy punktowane/numerowane, kilka rozmiarów lub nagłówków, separator. Bez tabel, osadzanych obrazów i rozbudowanego zarządzania linkami w pierwszej wersji.
Wklejanie z Worda zachowuje obsługiwane proste formatowanie, m.in. wielkość tekstu, pogrubienie, kursywę i podkreślenie. Nie obiecujemy identycznego odtworzenia dowolnego dokumentu. Wklejana treść nie może uruchamiać kodu ani niejawnie pobierać zasobów z sieci. Notatki muszą mieć trwały zapis formatowania i możliwość wyprowadzenia zwykłego tekstu do eksportu. Dobór reprezentacji i edytora należy do wykonawcy.

## 14. Zapis, eksport i ochrona danych
Edytowalny plik projektu ma odtwarzać całą mapę do dalszej pracy, nie tylko obraz. Wczytanie przywraca wymiary, orientację, dane heksów, nazwy, opisy i formatowanie, wypełnienia, ikony, mgłę, obiekty i potrzebne palety. Format, rozszerzenie i biblioteki nie są narzucone; struktura ma być udokumentowana i wersjonowana.
Wariant lekki: dane i odwołania do lokalnej biblioteki, bez duplikowania obrazów.
Wariant przenośny: komplet danych i wszystkich UŻYTYCH obrazów, do otwarcia na innym komputerze bez osobnego kompletowania grafik. Nie musi zawierać całej nieużytej biblioteki. Brakujące zasoby i kolizje mają być obsługiwane czytelnie, bez cichego nadpisywania.
Zapisz aktualizuje bieżący plik; przy braku ścieżki pyta o nią. Zapisz jako zawsze pyta, a po sukcesie nowy plik jest bieżący. Zapis nie zeruje Undo. Nieudany zapis nie może niszczyć istniejącego poprawnego pliku. Nie nadpisywać po cichu nieobsługiwanej nowszej wersji.
Osobny eksport obrazu CAŁEJ mapy: co najmniej PNG i JPG, wybór rozsądnej rozdzielczości i bezpieczne limity; nie tylko screenshot widocznego fragmentu. Inne formaty graficzne opcjonalne według uzasadnionej propozycji.
Osobny eksport tekstowy: uporządkowane współrzędne, nazwy i opisy heksów, np. kolumna A, potem B. TXT i/lub czytelny format tekstowy dobiera wykonawca. Eksport obrazu i tekstu nie zastępuje pliku edytowalnego. Przed implementacją ustalić uwzględnianie zakrytych danych w eksportach; nie ujawniać ich przypadkiem.
Przed nową mapą, otwarciem innej i zamknięciem (X, Alt+F4) ostrzegać o niezapisanych zmianach: Zapisz/Odrzuć/Anuluj. Błąd zapisu i anulowanie wyboru pliku pozostawiają aplikację otwartą. Gwiazdka i wyróżnienie Zapisz odpowiadają faktycznym różnicom względem zapisanego stanu, także po Undo.

## 15. Historia i sprawdzanie
Undo/Redo do 300 operacji w bieżącej sesji projektu, bez niepotrzebnego kopiowania całej mapy dla małych zmian. Historia nie jest zapisywana do pliku. Nowy projekt lub wczytanie pliku zaczynają nową historię. Zapisz i Zapisz jako jej nie czyszczą. Zamknięcie programu kończy historię sesji. Skróty w edytorze tekstu nie powinny omyłkowo cofać działań mapy.
Sprawdzać funkcje podczas ich dodawania, nie dopiero na końcu. Kluczowe scenariusze: zapis/odczyt rzeczywistej treści; limity wymiarów; geometria rozszerzania z każdej strony w obu orientacjach; reset i mgła; brak retroaktywnych zmian terenów; spójny flood fill; cofanie operacji grupowych; panele bez przeskoków kamery; brak ucinania kontrolek; samodzielne uruchamianie. Raportować tylko wykonane testy, oddzielać testy automatyczne od oceny UI. Nie obiecywać pełnej odporności na każdą awarię.

## 16. Pierwszy przyrost — nie cały zakres naraz
Najpierw przeczytać dokument i krótko uzasadnić wybór technologii. Pytania tylko o sprawy blokujące; nie prowadzić wielu rund ogólnego planowania.
Pierwszy działający fragment: okno desktopowe z układem stanowiącym bazę opisanego layoutu; nowa mapa 15×10 z wyborem wymiarów i orientacji; pan i zoom; wybór pola; prosta nazwa i zwykły opis; malowanie kolorem; edytowalny zapis i odczyt; wygodny sposób uruchomienia do testu. Panele powinny od początku respektować brak przesuwania/skalowania przy otwieraniu i zamykaniu. Puste przyszłe sekcje nie mogą udawać gotowych funkcji.
Pozostałe wymagania pozostają wiążącym planem docelowym, lecz wchodzą w kolejnych małych przyrostach. Nie trzeba w pierwszym zadaniu wdrażać formatowania, wszystkich narzędzi, zestawów, bibliotek obrazów i eksportów. Zapis rozwijać razem z nowymi danymi, zachowując kompatybilność własnych wcześniejszych wersji.
Po każdym przyroście: wykonać build/testy, uruchomić jeśli możliwe, podać rzeczywiste wyniki i krótką checklistę użytkownika, następnie zatrzymać się do oceny. Zachowywać punkty powrotu kodu przed większymi zmianami. Nigdy nie usuwać biblioteki użytkownika jako części porządkowania projektu.

## 17. Ustalenia dla prototypu 0.1.1
Poniższe ustalenia zostały przyjęte dla pakietu poprawek 0.1.1 i mają pierwszeństwo przed sprzecznymi opisami wcześniejszych sekcji:

- Numer aplikacji (0.1.0, 0.1.1 itd.) jest niezależny od wersji formatu mapy. 0.1.0 oznacza pierwszy prototyp, 0.1.x kolejne pakiety poprawek, 0.2.0 większy przyrost, a 1.0.0 przyszłą wersję do normalnego użytkowania.
- Heksy nie mogą tworzyć narastającego skosu. Dla orientacji wierzchołkiem do góry stosuj naprzemienne przesunięcie co drugiego wiersza; dla płaskiego boku do góry — co drugiej kolumny. Logiczna kolejność wierszy i kolumn oraz dane pól pozostają bez zmian.
- Orientację i tryb etykiet zmieniają przyciski cykliczne na pasku. Etykiety przechodzą Osie → W polach → Brak → Osie. Tryb etykiet jest zapisywany w projekcie; brak tego pola w starszym pliku oznacza Osie. Pozostaje częścią formatu mapy 1, dopóki zmiana struktury tego nie wymaga.
- Zmiana orientacji i przeliczenie Dopasuj są wykonywane przed jednym odświeżeniem widoku. Zamknięcie prawego panelu usuwa zaznaczenie; ponowne kliknięcie zaznaczonego heksu je przełącza. Zoom, Dopasuj, zapis i odświeżanie nie otwierają panelu ponownie.
- Prawy panel nakłada się bez zewnętrznych szczelin od paska narzędzi do paska stanu i dochodzi do prawej krawędzi obszaru roboczego. Informacja o terenie jest wyświetlana w jednej linii. Pełne formatowanie notatek pozostaje poza tym przyrostem.
- Jeśli liczba faktycznie widocznych heksów nie jest mierzona, pasek stanu pokazuje uczciwe „Łącznie heksów: X”.
- Rozszerzeniem projektu jest `.hexmap` (JSON w środku). Nie dopisuje się go ponownie, jeśli użytkownik już je podał.
- Ograniczenia z pakietu 0.1.1 nie rozszerzają zakresu funkcji 0.1.0 o wiadro, mgłę, zestawy terenów, grafikę, obiekty ani eksport.

## 18. Ustalenia dla aktualizacji technicznej 0.1.3

Te decyzje mają pierwszeństwo przed sprzecznymi opisami wcześniejszych sekcji. Wersja aplikacji wynosi 0.1.3, a format mapy nadal 1. Zachowujemy C# / Windows Forms / GDI+, działanie offline i poprawki historii malowania z 0.1.2.

- Zapisz jako ustala końcową ścieżkę po dopisaniu `.hexmap`, a dopiero potem wyświetla jedno potwierdzenie nadpisania istniejącego pliku. Dotyczy to także `mapa.txt` → `mapa.txt.hexmap`. Rozszerzenie jest rozpoznawane bez rozróżniania wielkości liter. Odmowa/anulowanie nie zmieniają celu, bieżącej ścieżki ani stanu zapisu. Zwykłe Zapisz do bieżącego pliku nie pyta ponownie. Zachowujemy bezpieczny zapis i obsługę błędów.
- Biblioteka jest wyznaczana względem uruchomionego EXE, bez zależności od bieżącego katalogu roboczego. Tworzymy brakujące `Library/Backgrounds`, `Terrains`, `Icons`, `Objects`, `Hexmaps`, `Exports/Images` i `Exports/Text`, zachowując istniejącą zawartość. Niepowodzenie daje czytelny komunikat, bez cichej zmiany lokalizacji.
- Dla niezapisanego projektu dialog zapisu proponuje `Library/Hexmaps`; Zapisz jako otwartego projektu proponuje katalog bieżącego pliku. Użytkownik może wybrać inny katalog. Nie migrujemy wcześniejszych map ani nie usuwamy `bin`.
- Nowa mapa zawsze proponuje 15×10, pokazuje zakres 1–200 przy obu polach i domyślnie używa `Axes`. Nie dodajemy nazwy projektu ani presetów do dialogu w tym przyroście.
- Widoczne nazwy orientacji to Pointy Top (wierzchołek na górze) oraz Flat Top (pozioma krawędź na górze). Przycisk, dialog, status i rysunek muszą być spójne. Identyfikatory danych pozostają `PointyTop` i `FlatTop`; geometria pozostaje bez zmian.
- Prawy panel jest nakładką celowo pomijaną przy Dopasuj. Lewy panel jest już prawidłowo uwzględniany i zachowujemy to zachowanie. Otwarcie lub zamknięcie paneli nie dopasowuje kamery.
- Zmiana orientacji jest zapisywana i oznacza projekt jako zmieniony; nie musi należeć do Undo/Redo. Historia malowania nie przywraca starszej nazwy, opisu ani `NotesFormat`.
- Niewielka tolerancja trafiania przy zewnętrznym brzegu heksu jest obecnie akceptowana i nie jest zadaniem do poprawienia w 0.1.3.
- Testy metod nie zastępują testów rzeczywistego dialogu Windows. Bieżące miejsce pracy testów określa sekcja 19; sprzątamy tylko własne dane.
- Zakres 0.2.0 pozostaje odłożony: formatowane notatki i rozbudowana historia tekstu, nazwa projektu i drugi rząd paska, Wiadro, presety i edycja terenów, zmiana rozmiaru mapy, ikony, większa przebudowa paneli, własne ostrzeżenia i pasek tytułu. Katalogi zasobów nie oznaczają gotowego importu ani eksportu. Optymalizacji nie wdrażamy na podstawie przypuszczeń.

## 19. Mała łatka 0.1.4

Te decyzje mają pierwszeństwo przed sprzecznymi opisami wcześniejszych sekcji. Wersja aplikacji: 0.1.4; format mapy nadal 1. Nie dodajemy funkcji edytora z 0.2.0.

- Obsługa płótna wymaga własnego początku gestu na płótnie. Zdarzenia przycisku użytego w dialogu nie mogą malować, zaznaczać ani przesuwać nowo otwartej mapy. Po dialogu wymagane są zwolnienie przycisków i nowy gest. Nie wyłączamy otwierania dwuklikiem i nie opieramy ochrony wyłącznie na czasie. Zachowujemy narzędzie i czyścimy stan gestów oraz przechwycenie; zasada dotyczy Otwórz, Nowa mapa, zapisu i ostrzeżeń.
- Nowa mapa zachowuje 15×10, zakresy 1–200, Axes i angielskie nazwy orientacji. Wiersze formularza mają kolejność: etykieta Kolumny/Wiersze, pole liczbowe, osobny zakres `(1–200)` kursywą po prawej, z odstępem i bez obcinania.
- Źródła i skrypty testów pozostają śledzone w `tests/`. Wszystkie tworzone przez nie artefakty trafiają do oddzielnych przebiegów w `/tests/_work/`, ignorowanego i odtwarzanego przez skrypty. Nie używamy systemowego TEMP, innych folderów ani użytkowego Library do własnych map kontrolnych; nie zmieniamy globalnych TEMP/TMP. Docelowa paczka użytkownika nie zawiera `tests/`.
- Wolno usunąć wyłącznie sprawdzone stare artefakty i znane mapy kontrolne z głównego `bin`; pusty, niepotrzebny `bin` również można usunąć. Nie usuwamy danych o nieustalonym pochodzeniu ani głównego EXE. Sprzątanie nie jest częścią startu aplikacji.
- Główne `/Library/`, `/tests/_work/` i `/bin/` są ignorowane. Biblioteka jest tworzona przez aplikację w strukturze ustalonej dla 0.1.3, bez usuwania istniejących danych. Jej śledzenie w Git kończymy bez przepisywania historii i bez usuwania lokalnych zasobów. Lokalizacja map i zachowanie Zapisz/Zapisz jako pozostają bez zmian.

## 20. Rozbudowa 0.2.0

Ta sekcja opisuje zaakceptowany przyrost i ma pierwszeństwo przed sprzecznymi wcześniejszymi ustaleniami. Aplikacja 0.2.0, zapis mapy w formacie 2, odczyt formatu 1. Sekcje o szerszym zakresie docelowym (grafiki, obiekty, mgła, eksport itd.) pozostają planem późniejszych przyrostów; ich brak nie jest błędem 0.2.0.

### Interfejs i nazwa

Pierwszy rząd paska: operacje plikowe i historia mapy po lewej, ustawienia widoku i zmiana rozmiaru po prawej. Drugi, zwarty rząd zawiera wyśrodkowaną, nieedytowalną nazwę projektu. Nie ma pola edycji nazwy mapy na głównym pasku. Nowa mapa otrzymuje nazwę początkową (domyślnie Nowa mapa), każdorazowo 15×10, osobne kursywą `(zakres: 1–200)` na prawo od obu pól, orientację i wybór działającego presetu. Etykiety bez selektora, zawsze domyślnie Axes. Dialog zachowuje szerokość 420; nie poszerzamy go z powodu zakresów.

Do pierwszego zapisu wyświetlamy nazwę początkową i proponujemy ją jako nazwę pliku. Po udanym zapisie lub otwarciu źródłem nazwy jest nazwa pliku z usuniętym wyłącznie końcowym `.hexmap` (bez rozróżniania wielkości liter). `mapa.txt.hexmap` daje `mapa.txt`. Wewnętrzne `Name` nie nadpisuje tej nazwy. Zapisz zachowuje ścieżkę; Zapisz jako aktualizuje nazwę/ścieżkę wyłącznie po sukcesie. Anulowanie/błąd niczego tu nie zmieniają; ponowne otwarcie respektuje zmianę nazwy pliku w Eksploratorze.

Przyciski plikowe i Biblioteka mają ikonę i polski tekst; historia mapy same zakrzywione strzałki; orientacja heks i Pointy Top / Flat Top; etykiety ikonę i krótki tryb; zoom procent; Dopasuj ikonę i tekst. Ikony narzędzi mają polskie podpowiedzi, nazwy dostępne i czytelny stan aktywny także przez ramkę. Własne symbole rysujemy w GDI+, bez emoji i pobierania zasobów. Reszta interfejsu pozostaje polska. Systemowy pasek tytułu i ostrzeżenia pozostają systemowe.

Paleta jest dwukolumnowa, narzędzia mają całe ramki. Zwinięty lewy panel to wąski pasek rozwijania na całej wysokości mapy. Dopasuj uwzględnia bieżącą szerokość lewego panelu. Prawy panel pozostaje nakładką, z marginesami i przewijaniem; jego otwieranie/zamykanie nie zmienia kamery, a Dopasuj celowo nie odejmuje szerokości nakładki. Układ ma mieścić się przy minimalnym rozmiarze okna 1180×680. Niewielka dotychczasowa tolerancja trafiania przy zewnętrznym brzegu heksu pozostaje zaakceptowana.

### Dokument i edytor

Zachowujemy C# / Windows Forms / GDI+, offline i lokalne pliki. Formatowany edytor to WPF RichTextBox / FlowDocument osadzony przez ElementHost z istniejącego pełnego .NET Framework, bez pobierania nowej biblioteki, płatnego komponentu lub usługi. Weryfikacja lokalna przed integracją obejmuje rzeczywiste Table/Row/Cell, listę numerowaną i zapis/odczyt RTF; natywne Undo nie stanowi podstawy historii produktu.

Opis obsługuje rozmiar czcionki, pogrubienie/kursywę/podkreślenie/przekreślenie, akapity, cztery podstawowe wyrównania, listy punktowane i numerowane. Wstawianie tabeli pyta o liczbę wierszy/kolumn. Można edytować komórki, dodawać/usunąć wiersz lub kolumnę przy bieżącej komórce i usunąć tabelę. To struktura dokumentu, nie tekst z tabulatorami.

Wklej korzysta z RTF lub zwykłego tekstu. Przed importerem usuwa grupy obiektów/obrazów, metadane i instrukcje pól, zachowując tekst wynikowy pól; po imporcie dokument ogranicza się do obsługiwanego modelu. Nie ładuje aktywnego XAML, HTML, pakietów, obiektów ani zasobów internetowych. W razie nieudanej konwersji używa tekstu Unicode, a przy jego braku zgłasza błąd bez zmiany opisu. Oddzielne Sam tekst wkleja bez formatowania. Nie zapewniamy pełnego układu Worda: nieobsługiwane obrazy, obiekty, scalenia tabel, kroje/kolory tekstu i zaawansowany układ są upraszczane. Zachowujemy możliwy do odczytania tekst. Próba syntetycznego RTF nie jest testem Worda.

Zapis opisu jest zamkniętym modelem JSON: akapit, run/break, lista/element, tabela/wiersz/komórka, obsługiwane właściwości stylu. Brak wykonywalnych odwołań. Limit 2 Mi znaków JSON, 20 000 elementów i głębokość 32; wymiary pojedynczej tabeli do 100×100 w ramach wspólnego limitu dokumentu. Odrzucenie zbyt dużej/niepoprawnej edycji przywraca poprzednią treść z komunikatem.

### Oddzielne historie

Historia nazwy i historia opisu (łącznie ze stylem, listami i tabelami) są wielopoziomowe i przypisane do stabilnego ID heksu oraz pola. Ctrl+Z/Ctrl+Y przy aktywnym edytorze dotyczą wyłącznie jego historii; poza edytorami historii mapy. Górne przyciski dotyczą zawsze mapy, panel ma własne przyciski tekstu. Nie używamy dwustanowego Undo natywnego TextBox jako historii produktu.

Przejścia między heksami nie mieszają historii, a powrót w sesji ją zachowuje. Nowa/Otwórz i restart zerują ją; zapis jej nie zeruje ani nie utrwala. Nowa edycja po Undo usuwa odpowiednie Redo. Pisanie grupujemy przy przerwie poniżej 750 ms, najwyżej przez 5 s, z przerwaniem po nawigacji/zmianie pola. Formatowanie, tabele i wklejanie opisu mają osobne operacje. Limit 100 kroków na pole i 32 MiB dodatkowych migawek Undo/Redo łącznie, z pominięciem bieżącej treści dokumentów; przekroczenie usuwa najstarsze dostępne kroki i w razie potrzeby Redo. Przy pisaniu porównujemy stan pojedynczego heksu, nie serializujemy całej dużej mapy.

Historia mapy do 300 operacji obejmuje malowanie, Wiadro, aktualizację konkretnej wersji terenu na mapie i zmianę rozmiaru. Małe operacje przywracają wyłącznie właściwości terenu, nigdy własną nazwę/opis/NotesFormat. Zmiana orientacji jest zapisywana i oznacza zmianę, ale pozostaje poza Undo/Redo. Edycja samych palet też nie jest cofaniem mapy. Zapis/Undo/Redo tekstu i mapy aktualizują oznaczenie niezapisanych zmian względem zapisanego stanu, a nie liczby wykonanych operacji.

### Tereny i presety

Selektor zestawu zastępuje dawny selektor pojedynczych terenów; kafelki wybierają teren. Dostępne tworzenie/wybieranie zestawów, zmiana nazwy i jawny zapis lokalny, dodawanie/edycja/usuwanie terenów z nazwą i kolorem. Zestaw domyślny odpowiada dotychczasowym sześciu terenom i jest odtwarzany z kodu. Pliki `Library/Terrains/*.terrainset.json` mają `PresetFormatVersion: 1`, stabilne ID zestawu i listę definicji. Edycje roboczych palet są też przechowywane w projekcie; Zapisz zestaw utrwala je w bibliotece.

Definicja ma stabilny `TerrainId`, niezmienny `VariantId`, rosnącą `Revision` i rozszerzalne `FillKind` (obecnie wyłącznie color). Zmiana nazwy/koloru tworzy nowy wariant. Właściwości tego samego wariantu muszą być spójne w pliku. Tożsamość nie opiera się na nazwie ani kolorze.

Zmiana zestawu, usunięcie terenu i domyślna edycja nie przemalowują istniejących heksów. Przełącznik Zastosuj do bieżącej mapy zawsze startuje wyłączony. Po włączeniu aktualizacja obejmuje tylko heksy bieżącej mapy używające dokładnie edytowanego starego VariantId i stanowi jeden wpis Undo. Inne warianty, pliki, własne nazwy i opisy pozostają nietknięte. Undo tej operacji dotyczy heksów, nie cofa palety. Mapa przechowuje własny wygląd i dane terenów, więc usunięcie lokalnego presetu nie odbiera jej czytelności.

### Wiadro i rozmiar

Wiadro od klikniętego heksu wypełnia jedynie spójny obszar tego samego VariantId, z sześcioma sąsiadami według orientacji i parzystości siatki. Stosujemy iteracyjną kolejkę, nie rekurencję. Nazwy/opisy pozostają; całe wypełnienie to jedna operacja Undo. Pusta operacja nie tworzy historii, nie usuwa Redo i nie zmienia stanu zapisu. Ochrona gestów z 0.1.4 działa również dla Wiadra i wszystkich nowych dialogów modalnych.

Zmiana rozmiaru wybiera górę/dół/lewo/prawo, dodawanie/usuwanie i liczbę. Wynikowe osie 1–200. Zachowane heksy pozostają tymi samymi obiektami i ID, ze wszystkimi danymi; indeksy są przeliczane. Nowe heksy mają nową tożsamość i kanoniczny neutralny teren, bez skopiowanych notatek/historii. RowParity/ColumnParity są korygowane przy przesunięciu od góry/lewej, zachowując względny układ i sąsiedztwo w obu orientacjach.

Podgląd usuwania liczy usuwane heksy i zawierające dane. Za dane uznajemy teren inny niż kanoniczny stan neutralny, własną nazwę, zwykły lub formatowany opis. Usuwanie takich pól wymaga ostrzeżenia tekstowego z obiema liczbami i potwierdzenia, domyślnie odmowa. Anulowanie nie zmienia mapy ani historii. Cały rozmiar jest jednym Undo/Redo, odtwarza usunięte heksy i wymiary. Historia malowania używa ID, a historia tekstu nadal dotyczy właściwego heksu; późniejsze notatki zachowanych heksów nie są cofane wraz z rozmiarem.

### Zgodność i granice przyrostu

Format 2 dodaje ID heksów, utrwalone wersje terenów, palety projektu, parzystości początku i strukturalne opisy `richDocument1`; czytelny Description pozostaje obok. Format 1 jest migrowany bez zmiany zwykłych opisów. Znane dawne pary terenu/koloru otrzymują domyślne ID, pozostałe deterministyczny wariant legacy z pary; format 1 nie pozwala odzyskać nieistniejącej informacji o historycznym pochodzeniu. Po otwarciu starej mapy informujemy o formacie 2 i braku odczytu przez 0.1.x. Zapisz jako umożliwia zachowanie oryginału.

Limit całego pliku 128 MiB dotyczy zarówno zapisu, jak odczytu, aby nie zapisać mapy, której aplikacja potem nie odczyta. Nieobsługiwany format, brak jawnej wersji, brak utrwalonych ID formatu 2 i niepoprawny dokument są błędami odczytu przed zastąpieniem bieżącej mapy. Zachowujemy bezpieczny zapis i potwierdzenie końcowej ścieżki z 0.1.3 oraz wszystkie zasady Library/Gitignore i tests/_work z 0.1.4. Paczka programu nie zawiera testów ani lokalnego Library. Nie implementujemy teraz eksportu obrazów/tekstu, importu grafik, obiektów, mgły ani własnych okien systemowych.

Testy 0.2.0 obejmują zapis dokumentów, oddzielne historie, presety/wersje, Wiadro, sąsiedztwo, wszystkie strony rozmiaru w obu orientacjach, Undo/Redo i ochronę danych, mapy formatu 1 oraz powroty z dialogów. Faktyczne wykonanie i ograniczenia prób okna/Worda/DPI określa raport, nie ta specyfikacja.
## 21. Poprawka po testach 0.2.1

Te ustalenia mają pierwszeństwo przed sprzecznymi wcześniejszymi zapisami. Rozwijamy istniejącą 0.2.0, zachowując technologię, offline, format mapy 2, odczyt 1, formatowane opisy i ochronę danych 0.1.2–0.1.4. Brak nowych bibliotek/usług.

- Pasek ma jeden rząd: pliki i wspólna historia po lewej, widok po prawej, a nieedytowalna nazwa projektu wyśrodkowana w dostępnym środku. Usuwamy drugi rząd i jego pustą wysokość. Długa nazwa ma wielokropek i pełną podpowiedź; nazwa/ścieżka nadal zmieniają się wyłącznie po udanym otwarciu/zapisie. Grupy nie nachodzą na siebie przy minimum okna. Przyciski mają wspólną wysokość, pionowe wyrównanie, rozmiar ikon i odstępy.
- Dopasuj nie ma stałego maksimum/minimum skali: liczy ją z granic mapy i wolnego prostokąta, z marginesem 32 px i miejscem na etykiety (28 px lewo, 24 px góra przy osiach). Zachowuje proporcje, uwzględnia bieżący lewy panel i pomija prawą nakładkę. Koło po Dopasuj nie może skoczyć do innego stałego zakresu; stosuje czynnik 1,12 z łagodnym wejściem do zwykłego zakresu ręcznego. Panele nie uruchamiają automatycznego Dopasuj.
- Prawy panel ma uchwyt na lewym brzegu i przycisk przywrócenia 440 px przy Zamknij, z podpowiedzią i nazwą dostępności. Szerokość jest pamiętana w sesji, minimum 340 px, maksimum 72% okna lub okno minus 280 px. Prawa krawędź pozostaje przy prawej krawędzi obszaru. Marginesy, edytor i szerokości tabel reagują na zmianę. Uchwyt ma własne przechwycenie i reset gestu; nie maluje/nie przesuwa mapy i nie zmienia kamery. Nie rozbudowujemy paska formatowania ani wysokości pustego edytora.
- Paleta zachowuje dwie kolumny, kafelki mają wysokość 52 zamiast 65 px. Dodaj teren jest nad nimi w stałym miejscu. Zamiast globalnych Edytuj/Usuń na kafelkach są ujawniane na hover/fokusie ołówek i kosz, także dostępne klawiaturą (F2, Delete i Tab). Hover nie wykonuje akcji. Kliknięcie akcji nie wybiera innego terenu ani nie otwiera dwóch dialogów. Ikony mają stałe pozycje, podpowiedzi i nazwy dostępne, bez zmian rozmiaru/układu kafelka. Nie przebudowujemy palety przy ruchu kursora, edycji opisu ani zwykłym wyborze kafelka; rzeczywiste zmiany aktualizują kontrolki i zbiorczo przeliczają układ, bez maskowania opóźnieniem.
- ID default wskazuje chroniony wzorzec Domyślny, niezależnie od jego roboczej nazwy. Nie można go trwale nadpisać/usunąć ani obejść ochrony zmianą nazwy. Robocza kopia może być edytowana i używana w projekcie. Nowy zestaw zaczyna od kanonicznego neutralnego terenu. Zapisz zestaw otwiera jawny wybór: nadpisanie bieżącego własnego zapisanego presetu lub zapis roboczej palety jako nowego z nazwą i własnym ID. Dla default i niezapisanego zestawu nadpisanie jest wyłączone z wyjaśnieniem. Kolizja nazw nie nadpisuje po cichu; błąd/anulowanie zachowują stan. Zachowujemy stare pliki default bez zmian, ale nie używamy ich do zastępowania chronionego wzorca i pokazujemy komunikat.
- Biblioteka i projekt mają osobne stany zapisu. Wskaźnik pokazuje, gdy robocza paleta różni się od zapisanego presetu. Zapis presetu nie oznacza projektu jako zapisanego. Migawki historii nie zapisują/usuwają plików; po Undo można świadomie ponownie zapisać różniącą się paletę. Zapis jako nowy tworzy/wybiera roboczą kopię z nowym ID, a cofnięcie tej zmiany projektu nie usuwa pliku.
- Dodanie/edycja/usunięcie roboczego terenu należy do tego samego chronologicznego stosu co malowanie, Wiadro i rozmiar. Nie tworzymy osobnego stosu. Zmiany roboczych zestawów, nazw i ich wyboru są także w tej historii. Przykład: jasne malowanie, ciemna edycja palety bez aktualizacji, ciemne malowanie — Undo cofa malowanie, kolejne Undo paletę, Redo odtwarza kolejność. Edycja z aktualizacją właściwych heksów jest jednym atomowym krokiem palety/mapy. Warianty są przywracane dokładnie, bez losowania nowych ID przy Redo. Zachowujemy własne nazwy/opisy/NotesFormat. Cofnięcie usunięcia odtwarza kolejność i aktywny wybór. Nowa rzeczywista operacja usuwa Redo; brak zmiany nie. Historie tekstu pozostają odrębne i skróty w edytorze nie uruchamiają stosu mapy/palety.
- Rozmiar ma cztery pola Góra/Dół/Lewo/Prawo, startowo 0: dodatnie dodają, ujemne usuwają. Wyświetla bieżący i wynikowy rozmiar. Wycinanie dotyczy brzegów starego prostokąta; suma usuwanych wierszy/kolumn nie może usunąć całej starej osi, także przy jednoczesnym dodawaniu po drugiej stronie. Plan jest walidowany jako całość przed zmianą danych, wynik 1–200. Wszystkie zera to brak operacji/historii. Pozostałe heksy zachowują ID i całą treść, nowe są neutralne, parzystości obu orientacji są korygowane. Całość to jedno Undo/Redo, zgodne ze starszymi wpisami i historiami tekstu.
- Ostrzeżenie o wycinaniu pokazuje liczbę wszystkich usuwanych heksów, liczbę heksów z danymi i pełną przewijaną listę ich współrzędnych PRZED zmianą. Narożnik liczy się raz. Lista nie jest skracana do początku ani nie powiększa okna ponad ekran. Domyślne Nie i anulowanie nie zmieniają mapy. Neutralny teren z nazwą/opisem też jest daną do ochrony.

Poza tą poprawką pozostają: całościowy wygląd narzędzi opisu, aktywne stany formatowania, zgłoszone nieprawidłowe pogrubienie przy pustym zaznaczeniu, wysokość/przewijanie pustego edytora, ewentualna paleta jednokolumnowa i dalsze nieomówione funkcje. Nie przedstawiamy ich jako naprawionych.

Testy obejmują Dopasuj powyżej 170% i pierwsze koło, chroniony preset/nowy zapis/błędy/anulowanie, wspólną chronologię, atomową aktualizację, cztery strony z mieszanymi znakami, koordynaty i unikalne liczenie, parzystości/opisy/Undo/Redo oraz gesty uchwytu. Wykonane próby metod i zwykłego końcowego EXE są oddzielone w raporcie. Własne pliki testowe wyłącznie w tests/_work; testy UI zapisu presetów korzystają z identycznej kopii EXE i biblioteki obok niej w _work, bez modyfikacji prywatnego Library. Bez push i Release'a.

## 22. Poprawka po testach 0.2.2

Ta sekcja ma pierwszeństwo przed sprzecznymi wcześniejszymi ustaleniami. Rozwijamy istniejącą 0.2.1; aplikacja 0.2.2, format mapy nadal 2 i odczyt 1, format presetu nadal 1. Zachowujemy offline, technologię oraz zabezpieczenia danych, końcowej ścieżki zapisu i gestów z 0.1.2–0.1.4. Nie przebudowujemy całego edytora opisów ani miejsca nazwy projektu. Ograniczone zawijanie i wielokropek nazwy są zaakceptowane.

### Biblioteka i migracja

Własne presety mają jeden aktywny plik na ID w `Library/Terrains/Presets/`, z rozszerzeniem `.terrainset.json`. Poprawny plik można przekazać innemu użytkownikowi; skopiowany ręcznie jest odczytywany co najmniej przy następnym starcie. Nie skanujemy rekurencyjnie `_backups` ani innych podfolderów. Walidujemy schemat, wymagane pola, ID/nazwy i warianty; błędy i kolizje nie mogą prowadzić do cichego nadpisania. Wzorzec Domyślny nadal pochodzi z kodu, jest chroniony przez ID i nie może być zastąpiony plikiem ani zmianą nazwy roboczej.

Starsze pliki bezpośrednio w `Library/Terrains/` migrują bez utraty danych. Przed zmianą każdego źródła powstaje sprawdzona bajtowa kopia w `Library/Terrains/Presets/_backups/`. Poprawny plik kolidujący z ID Domyślnego zostaje odzyskany jako własny preset z nową tożsamością, przy zachowaniu definicji/wersji terenów. Jedna równoważna własna kopia jest używana ponownie; nie powielamy jej. Niejednoznaczny konflikt lub uszkodzenie pozostawia źródło bez zmian i podaje problem do decyzji. Migracja jest idempotentna: drugi start nie odtwarza ostrzeżenia dla poprawnie przeniesionych danych, plików ani kopii. Nie ukrywamy pozostałych błędów. Mapy oraz zapisane w nich warianty pozostają bez zmian. Prywatne dane wolno dotknąć wyłącznie w ramach tej zabezpieczonej migracji, nigdy jako materiał testowy.

### Tworzenie, zapis, usuwanie i historia

Nowy zestaw pyta o nazwę i po zatwierdzeniu skutecznie zapisuje nowy własny preset z neutralnym terenem. Po sukcesie jest jeden wpis, od razu wybrany. Anulowanie, kolizja lub błąd nie pozostawiają fałszywego zapisanego wpisu. Późniejsze zmiany są robocze, bez automatycznego zapisu. Zapisz jako nowy z istniejącego zapisanego presetu świadomie tworzy kopię. Pierwszy zapis starszego niezapisanego wpisu nie pozostawia jego zbędnego duplikatu. Własny zapisany preset można jawnie nadpisać; Domyślny wymaga nowego ID.

Usuń preset dotyczy aktywnego własnego zapisanego pliku. Potwierdzenie wymienia jego nazwę, usunięcie z biblioteki, zachowanie danych mapy, brak cofania pliku przez Undo oraz ewentualne zmiany robocze. Preferowane jest przeniesienie do Kosza; nie stosujemy cichego trwałego zastępstwa. Błąd/anulowanie zachowują spójny stan i dają komunikat. Po sukcesie lista biblioteki jest aktualizowana bez zbędnego tworzenia wszystkich kafelków od nowa.

Wspólna historia mapy/palety pozostaje chronologiczna; historie nazwy/opisu oddzielne. Undo/Redo nigdy nie tworzy, nie usuwa ani nie nadpisuje plików biblioteki. Odtworzony roboczy stan usuniętego presetu jest oznaczony jako niezapisany, z nieaktywnym usuwaniem pliku. Projekt pozostaje samowystarczalny; usunięcie presetu/terenu nie przemalowuje mapy. Nowa/Otwórz zerują wszystkie historie sesji. Zachowujemy stabilne ID/wersje i wyłączone domyślnie Zastosuj do bieżącej mapy.

### Paleta, panel i etykiety

Paleta ma jedną kolumnę przy tej samej szerokości lewego panelu. Każdy wiersz zawiera szeroki kolorowy prostokąt z wyśrodkowaną nazwą oraz dwie stałe zewnętrzne kolumny przycisków edycji i usunięcia. Ikony są stale widoczne, nie zasłaniają nazwy ani nie zmieniają wymiarów. Długie nazwy są skracane z pełną podpowiedzią; nie ma poziomego przewijania. Dodaj pozostaje nad listą. Zachowujemy klawiaturę, nazwy dostępności, ostrzeżenia i wybór; akcja nie wybiera innego terenu, nie maluje i nie otwiera podwójnego dialogu. Niezwiązane odświeżenie zachowuje istniejące kontrolki. Nie dodajemy grafik terenów.

Zwężanie nakładki odrysowuje odsłaniany pas płótna podczas gestu, bez arbitralnego opóźnienia, czekania do puszczenia i przebudowy edytora co piksel. Zachowujemy wydajność, kamerę, dane, historię, uchwyt/reset oraz poprawne dopasowanie tabel. Prawa nakładka nadal jest pomijana przez Dopasuj; lewy panel jest uwzględniany.

Przycisk etykiet pokazuje pełne krótkie nazwy Osie / W heksach / Brak i pełne wyjaśnienie w podpowiedzi, bez nakładania grup. Napisy wewnątrz mapy są mierzone, bez zawijania i ucinania końcowych znaków, także dla wieloliterowych kolumn i wiersza 200 w obu orientacjach. Przy normalnym zoomie cały identyfikator mieści się w heksie. Poniżej 80% lub gdy nie mieści się cały czytelny napis (minimum 7,5 px czcionki, granice widoku), ukrywamy całość, nigdy fragment sugerujący inne pole. Nie zmieniamy logicznych współrzędnych.

### Rozmiar i ostrzeżenie

Cztery wartości ze znakami otaczają lokalnie narysowany schemat: Góra nad nim, Dół pod nim, Lewo/Prawo po bokach. Legenda: dodatnie dodają, ujemne usuwają, 0 bez zmiany. Pokazujemy bieżący i wynikowy rozmiar. Zachowujemy atomowy plan czterech stron, walidację starych brzegów, limity 1–200, parzystości, ID, pełną zawartość i jedną operację Undo/Redo.

Ostrzeżenie zachowuje sumy i współrzędne PRZED operacją. Rozłączne grupy: tylko zmieniony teren, tylko tekst, teren i tekst. Tekst oznacza nazwę lub opis, także formatowany. Teren jest porównywany z pełnym kanonicznym neutralnym stanem, nie tylko kolorem. Każdy heks i narożnik należą do jednej grupy i są liczone raz; suma grup zgadza się z liczbą heksów z danymi. Każda niepusta grupa ma liczbę i pełną przewijaną listę w ograniczonym oknie. Maski rodzaju zawartości pozwalają później rozwinąć kombinacje, bez pustych sekcji ikon/obiektów teraz. Domyślne Nie i anulowanie nie zmieniają niczego.

### Zwykły tekst i wymagania przyszłe

Menu kontekstowe opisu zachowuje Wytnij/Kopiuj/Wklej i dodaje Wklej jako zwykły tekst. Używa istniejącego mechanizmu Sam tekst, wyłącznie tekstu Unicode/zwykłego ze schowka, zachowuje polskie znaki i wiersze, nie przenosi stylów ani tabel jako tabel. To jedna operacja historii opisu, bez historii mapy. Opcja nieaktywna bez odpowiedniego tekstu; zwykłe formatowane wklejanie pozostaje.

Przyszłe wymaganie, bez przypisania do 0.3.0 lub 0.4.0: wiele jednocześnie otwartych projektów z zakładkami, np. na dole jak arkusze, dla map wszechświata, planety, miasta, budynku i pokoju. Każdy projekt ma własne dane, ścieżkę, stan niezapisanych zmian, kamerę, zaznaczenie, historię mapy/palety oraz historie tekstu. Przełączanie zachowuje wszystkie historie; zamknięcie uwzględnia niezapisane zmiany. Nie implementujemy zakładek w 0.2.2.

Odłożone pozostają treść i wygląd statusu presetu oraz przebudowa edytora opisu, stanów formatowania i tabel, w tym zgłoszony problem pogrubienia bez zaznaczenia oraz wysokość/przewijanie pustego edytora. Nie oznaczamy ich jako naprawionych.

Własne pliki testowe wyłącznie w tests/_work, bez prywatnej biblioteki. Regresje i próby zwykłego końcowego EXE raportujemy oddzielnie; nie deklarujemy Worda, większego DPI ani płynnego ciągłego ruchu, jeżeli nie zostały faktycznie sprawdzone. Bez push i Release'a.

## 23. Poprawka obsługi 0.2.3

Pierwszeństwo przed wcześniejszymi sprzecznymi ustaleniami. Rozwijamy ukończoną 0.2.2; format mapy 2, odczyt 1, preset 1, bez nowych zależności/usług. Użytkownik potwierdził działanie presetów, palety, smug, etykiet i rozmiaru 0.2.2. Nie powtarzamy całej poprzedniej diagnostyki. Użytkownik świadomie usunął lokalną Library, w tym kopie migracji; nie odzyskujemy danych ani nie traktujemy tego jako błędu. Pusta struktura odtwarzana obok EXE i wzorzec z kodu są prawidłowym stanem startowym/dystrybucyjnym.

- Plik presetu ma czytelną nazwę wyprowadzoną z jego nazwy, np. Kosmos.terrainset.json. Wewnętrzne ID pozostaje tożsamością, niezależnie od przemianowania pliku. Zachowujemy format zawartości. Normalizacja obejmuje znaki Windows, nazwy urządzeń (także z rozszerzeniem), końcowe kropki/spacje, pusty wynik, polskie znaki i spacje, rozsądną długość oraz brak wyjścia poza katalog. Kolizja po normalizacji, również tylko wielkością liter, dostaje czytelny sufiks liczbowy bez nadpisania innego pliku. Konflikty logicznej nazwy/ID nadal są jawnie odrzucane.
- Istniejący preset zapisuje jeden aktywny plik. Zmiana nazwy jest robocza; świadomy zapis zmienionej nazwy aktualizuje nazwę tego pliku z zachowaniem ID, danych i bezpieczeństwa błędu. Stare nazwy są czytane; nie ma masowej migracji przy uruchomieniu. Można je uporządkować przy jawnym zapisie. Undo/Redo nigdy nie zmienia plików. Plik przekazany innej osobie działa po skopiowaniu do Presets i odświeżeniu, z istniejącą walidacją i obsługą konfliktów.
- Napisy związane z zapisanymi zestawami konsekwentnie używają „preset”: nagłówek Presety, Nowy preset / Zmień nazwę, Zapisz preset / Usuń preset w dwóch wierszach po dwa przyciski. Obejmuje dialogi, komunikaty i podpowiedzi; pojedynczy teren nadal nazywa się terenem. Nie przemianowujemy klas ani pól formatu tylko dla tego napisu.
- Kompaktowy Odśwież presety mieści się przy selektorze, ma tooltip i nazwę dostępności. Używa obecnego odczytu/walidatora, bez obserwatora i osobnego importera. Nie zmienia mapy, jej historii, aktywnego ID ani roboczych palet, nie wybiera nowego presetu i nie resetuje zmian z dysku. Zniknięcie lub zewnętrzna zmiana aktywnego pliku jest komunikowana; dane robocze pozostają. Powtórzenia nie dublują wpisów, błędne pliki/kolizje są zgłaszane bez blokowania aplikacji i uznawania ich za poprawny import.
- Lewy panel ma tę samą szerokość i jedną kolumnę. Zbliżone boczne marginesy i szerokość zawartości uwzględniają faktyczny pionowy pasek przewijania. Niższe wiersze i odstępy wyraźnie zmniejszają wysokość palety. Zachowujemy czytelne nazwy, osobne akcje i wygodne obszary, F2/Delete, pełne podpowiedzi skróconych nazw, minimum okna, przewijanie, dostęp do Dodaj i istniejące kontrolki przy niezwiązanych odświeżeniach. Funkcje przybornika bez zmian.
- Kosz terenu jest czerwony, z czytelnym hover/fokusem i stanem nieaktywnym. Podpowiedzi ikon: Edytuj teren (F2), Usuń teren (Delete), bez nazwy terenu. Nazwa pozostaje w potwierdzeniu i nazwie dostępności identyfikującej cel.
- Ctrl+Shift+V tylko przy fokusie opisu wywołuje dokładnie tę samą operację Paste(true) co menu/Sam tekst, raz i jako jeden krok historii opisu, bez historii mapy. Nie zmienia Ctrl+V ani formatowanego wklejania. Brak tekstu nie kasuje zaznaczenia. Menu pokazuje skrót; przechwycenie zatrzymuje dalszą obsługę tego zdarzenia.
- Prawy nagłówek sprawdzamy krótko pod kątem prostej zbędnej aktualizacji. Jeśli nie ma małej uzasadnionej poprawki, pozostawiamy lekki przeskok i opisujemy ograniczenie. Nie pogarszamy naprawy smug, tabel ani uchwytu. Przycisk Rozmiar pozostaje bez zmian.

Odłożone bez implementacji: siedem heksów zamiast schematu 3×3 w dialogu rozmiaru, chwilowe wyróżnienie na mapie zagrożonych heksów z danymi, już opisane wieloprojektowe zakładki bez numeru wydania, dalsze grupy/stylistyka ostrzeżeń i przebudowa edytora opisów.

Celowane regresje: nazwy/kolizje/stare pliki, zapis po zmianie nazwy i błędy, bezpieczne odświeżanie/powtórzenia/konflikty, Ctrl+Shift+V i jedna historia. Własne dane wyłącznie tests/_work; prywatna Library nie jest materiałem testowym. Rzeczywisty końcowy EXE sprawdzamy tylko w nowym zakresie; bez szerokiej kampanii Worda/tabel. Zbiorcze regresje raz na końcu, powtarzanie tylko po błędzie lub zmianie wpływającej na wynik. Bez push, tagu i Release'a.

## 24. Przyrost funkcjonalny 0.3.0 — obowiązujące decyzje

Ta sekcja ma pierwszeństwo przed wcześniejszymi sprzecznymi ustaleniami. Rozwijamy ukończoną 0.2.3. Technologia Windows Forms / GDI+ i osadzony edytor WPF, działanie offline i lokalne pliki pozostają. Nie dodajemy zależności ani usług. Wersja aplikacji 0.3.0, mapy 3, zawartości presetu 1.

### Zgodność, biblioteka i testowanie

Nie wymagamy odczytu starszych formatów map ani specjalnej zgodności ze starymi nazwami presetów. Odczyt mapy wymaga jawnego formatu 3; nie ma migracji, fallbacku ani kopii migracyjnych. Starszy/nieprawidłowy plik nie zastępuje otwartego dokumentu i pozostaje nietknięty. Nie kasujemy Library ani map użytkownika. Czysta biblioteka jest prawidłowym stanem startowym.

Preset zapisuje się jako `Library/Terrains/Presets/Kosmos.json`, bez `.terrainset`. Zachowujemy bezpieczne nazwy Windows, sufiksy kolizji, stabilne ID i wersje terenów, jeden plik po świadomym zapisie/przemianowaniu, ochronę Domyślnego i odświeżanie bez restartu. Skanujemy bez rekurencji *.json; nie dopisujemy mechanizmu starych rozszerzeń i nie migrujemy plików przy starcie. Undo/Redo nie wykonuje operacji dyskowych biblioteki. Kolejność sortowania pozostaje dotychczasowa.

Testujemy selektywnie nowe zachowania i bezpośrednio dotknięte zależności: zapis/odczyt, historię, renderowanie i gesty. Run-AllTests i równoważna pełna kampania wymagają osobnego wyraźnego polecenia użytkownika, również po zmianie wspólnego modelu. Nie powtarzamy zaliczonych prób bez istotnej zmiany/błędu/niepewności, także po wznowieniu. Stare testy pozostają w Git; założenia formatów 1/2 oznaczamy jako historyczne. Nie przeprowadzamy kampanii Worda, formatowania, DPI ani dawnej diagnostyki prawego panelu. Własne dane wyłącznie tests/_work, bez prywatnej Library. Raport rozdziela metody/kontrolki, zwykły EXE i próby pominięte. Pełny audyt będzie zlecony osobno w pobliżu 1.0.0.

### Sekcje, narzędzia i materiał

Lewy panel: Przybornik / Presety / Tereny / Ikony / Obiekty, każda sekcja ma nagłówek i delikatny separator. Obiekty to tylko niewielki placeholder bez modelu i atrap przycisków. Tereny mają własne przewijanie w elastycznym obszarze; reszta pozostaje na miejscu i osiągalna przy minimalnym oknie. Ikony mają podgląd do czterech rzędów i pełną bibliotekę.

Treść zachowuje 220 px; dołączony pasek 18 px jest po jej prawej stronie, na pełnej wysokości obszaru roboczego. Nie jest nakładką. Rozwinięty zespół zajmuje 238 px, zwinięty 18 px. Płótno, mysz i Dopasuj używają rzeczywistego pozostałego prostokąta. Zwinięcie/rozwinięcie nie zmienia danych/historii; kompensacja lokalnego początku płótna zachowuje położenie mapy na ekranie. Prawa nakładka nadal jest celowo pomijana przez Dopasuj.

Presety: selektor z kompaktowym Odśwież; pod nim jeden rząd czterech ikon: plus Nowy preset, ołówek Edytuj nazwę, dyskietka Zapisz preset, czerwony kosz Usuń preset. Polskie tooltipy, nazwy dostępności, właściwe stany aktywności. Nazwa projektu i Rozmiar pozostają na swoich miejscach.

Pędzel ma rysunek pędzla; istniejące Wiadro jest rozszerzone o materiał ikonowy. Wybór narzędzia jest oddzielony od ostatniego wybranego terenu/ikony. Wybór materiału nie edytuje mapy i nie przełącza niepotrzebnie narzędzia. Aktywny materiał wskazują opis w Przyborniku i ramka.

### Wspólny kształt i rozmiar

Pędzel terenów/ikon i Mgła wojny współdzielą Kształt, Rozmiar 1–15 i Wypełnienie. Prostokąt pokazuje drugi wymiar (wysokość). Linie wyłączają Wypełnienie; Punkt zawsze jeden heks. Wiadra ignorują te ustawienia. Pod kursorem jest podgląd odcisku.

Osiem kształtów: Punkt, Kwadrat, Prostokąt, Koło, Heksagon, Pięciokąt foremny, Linia pozioma, Linia pionowa. Bez trójkąta. Heksagon rozmiaru N zawiera środek i N−1 pełnych pierścieni, według odległości na siatce. Pozostałe figury wybierają centra w bazowych współrzędnych mapy: kwadrat/prostokąt o podanych wymiarach, koło i foremny pięciokąt wpisane w okrąg o podanej średnicy. Jednostka to około 48,5 jednostki mapy (bazowy promień heksa 28). Linie próbkują odcinek długości (N−1) jednostek i wybierają najbliższe centra wzdłuż widocznej osi poziomej/pionowej.

Wynik nie zależy od zoomu, jest deterministyczny w obu orientacjach i parzystościach. Obrys obejmuje członków figury mających sąsiada poza figurą: jeden heks grubości. Granicę wyznaczamy w wirtualnej siatce przed przycięciem do mapy. Przy małych rozmiarach figura może być jednym heksem, ale nie jest przypadkowo pusta. To dyskretna aproksymacja, bez obietnicy idealnego kształtu euklidesowego.

### Ikony i mgła

Biblioteka ikon: plus importu, miniatury/wybór, czerwony kosz usunięcia i wielokropek pełnej listy. Własne sylwetki z kodu: krzyż, namiot, wieża, czaszka, gwiazda. Pierwsza inicjalizacja biblioteki zapisuje pięć zasobów i znacznik; usunięte pozycje nie wracają przy następnym starcie z istniejącym znacznikiem.

Import nieruchomych PNG/JPG/BMP/GIF: do 8 MiB i 2048×2048, proporcjonalna normalizacja PNG do 512×512, bez blokad źródła. Brak metaplików, SVG, animacji i zasobów sieciowych. Błąd nie zmienia dokumentu. Ikona na mapie zajmuje znaczną część wnętrza heksa z zachowaniem proporcji.

Najwyżej jedna ikona na heks. Pole startowe z wybraną ikoną ustala usuwanie tej ikony; inne ustala dodawanie/zastępowanie. Tryb obowiązuje cały gest i region; nie usuwamy innych ikon w trybie usuwania wybranej. Teren, nazwa i opis pozostają niezależne. Usunięcie bibliotecznej kopii nie usuwa mapowego zasobu, a Undo nie zmienia biblioteki.

Dwa narzędzia mgły: malowanie wspólnym odciskiem i Wypełnienie mgłą. Stan jest osobny dla każdego heksa. Mgła nieprzezroczysta szara przykrywa całe wnętrze z kolorem, ikoną i etykietą, pozostawia roboczą siatkę. Kolejność renderowania ma później zasłaniać także obiekty, których teraz nie implementujemy. Odkryty start nakłada, zasłonięty odkrywa, jednolicie przez cały gest/region. Odwiedzone pole nie jest przełączane ponownie.

Szczegóły pod mgłą: stan ukrycia/znaki zapytania, brak ujawnienia nazwy, terenu i opisu, nieaktywna edycja i blokada historii tekstowej ukrytego pola. Stara widoczna treść jest zastępowana w kontrolce przy zmianie na zasłonięte pole, bez nadpisywania prawdziwych danych. Bez przełącznika mgły w szczegółach i bez globalnego podglądu w tym wydaniu.

Wszystkie wiadra używają istniejącej kolejki i sześciu rzeczywistych sąsiadów. Tereny i ikony: region utrwalonego wariantu terenu. Mgła: region równego koloru terenu pod spodem (bez rozróżnienia wielkości liter zapisu koloru). Ikony/mgła nie wyznaczają granic regionu; nie przechodzimy do oddzielonych obszarów. Bez rekurencji.

### Historia, przycinanie i format mapy

Tereny, robocze palety, ikony, mgła i rozmiar są we wspólnej chronologii mapy, do 300 operacji. Jeden gest albo jedno wypełnienie to jeden wpis; zbiory odwiedzonych heksów uniemożliwiają wielokrotne przełączenia w nakładających się odciskach. Pusta operacja zachowuje Redo. Zmiany warstw przechowują tylko właściwe pola i stabilne ID heksa; nie przywracają starszego tekstu ani niezależnych warstw. Tekst ma dotychczasowe oddzielne historie. Nowa/Otwórz zerują historię i pamięć zasobów dokumentu. Dotychczasowa ochrona gestów dialogów obejmuje nowe narzędzia.

Przycinanie zachowuje wszystkie dane/ID pozostawionych pól. Nowe są neutralne, bez ikony i mgły. Ostrzeżenie o usuwaniu uznaje ikonę i mgłę za dane; rozłączne maski rodzaju zawartości tworzą kombinacje z terenem/tekstem, bez podwójnego liczenia. Pełne współrzędne i domyślne Nie pozostają; stylistyki ostrzeżenia nie przebudowujemy.

Format 3 dodaje IconId i Fog w każdym heksie oraz IconAssets: ID oparte na SHA-256 bajtów PNG, nazwa, wymiary, PNG base64. Nie ma ścieżek do zewnętrznych grafik. Wiele wystąpień współdzieli jeden zasób. Zapis obejmuje wyłącznie użyte zasoby, nie bibliotekę i nie nieużywane zasoby zachowane dla Undo. Po skopiowaniu samej mapy ikony pozostają dostępne. Limit 128 zasobów na dokument/sesję, 2 MiB PNG każdy, około 32 MiB PNG łącznie (44 MiB base64), 128 MiB całego pliku. Walidacja referencji, ID, wymiarów i dekodowania przed podmianą dokumentu. Bezpieczny zapis i potwierdzanie końcowej ścieżki pozostają.

### Dalsze wymagania — poza 0.3.0

- Obiekty prawdopodobnie 0.4.0; później przesuwanie obiektów i odkrywanie heksa wraz z sześcioma sąsiadami.
- Tekstury terenów i zakładki kilku map przed 1.0.0. Każda zakładka ma własne dane, ścieżkę, stan zmian, kamerę, zaznaczenie, historię mapy/palety i historie tekstu; przełączenie ich nie zeruje, zamknięcie uwzględnia zmiany.
- Po 1.0.0: high/low detail tła heksów, widok MG/graczy i prezentacja, eksperymentalne łączenie heksów.
- Akcent koloru wybranego terenu w prawych szczegółach; zdjęcia i dalsza przebudowa opisów, stanów formatowania i tabel; decyzja o stylu zwykłego wklejania.
- Globalny tymczasowy podgląd bez mgły. Bez regulacji przezroczystości i automatycznego odkrywania przez obiekty teraz.
- Przeskok przycisków prawego nagłówka, siedem heksów w schemacie rozmiaru, wyróżnienie pól zagrożonych przycinaniem i dalsza stylistyka ostrzeżeń.

Bez generatorów treści, spotkań, NPC i usług AI.
## 25. Łatka 0.3.1 — obowiązujące decyzje

Ta sekcja zastępuje sprzeczne ustalenia wcześniejsze, w szczególności zasady regionu mgły, roboczej edycji Domyślnego i dyskowej historii **ikon**. Bazą jest ukończona 0.3.0. Nie wracamy do zakończonych prac, zaakceptowanych geometrii ani przebudowy aplikacji. Format mapy pozostaje 3, presetu 1; nowy format opakowania bibliotecznej ikony 2. Źródła C# są w jednym `src/`, EXE/Build/README/docs/Library/tests pozostają w katalogu głównym. Build i skrypty używają src bez zmiany lokalizacji Library względem EXE.

### Region mgły i gesty

Region mgły jest spójny przez sześciu sąsiadów i wymaga jednocześnie koloru, dokładnej nazwy rodzaju terenu oraz początkowego stanu Fog zgodnych ze startem. Kolor porównujemy bez rozróżniania wielkości liter zapisu, nazwę terenu dokładnie. Nazwa oznacza np. Woda, nie nazwę własną heksa. Ikona, indywidualna nazwa i opis nie dzielą regionu; nie dodajemy warunku wariantu/ID. Woda i neutralny w tym samym kolorze są oddzielne, tak samo plamy mgły rozdzielone odkrytymi heksami. Granice są liczone z migawki **przed modyfikacją gestu**, więc kolejka nie rozszerza się wskutek własnych zmian.

Istniejące Wiadro terenów/ikon i Wypełnienie mgłą działają także przez przeciąganie przez kolejne regiony. Jeden gest to jeden wpis wspólnej historii. Przetworzone regiony są pamiętane, nie przełączane wielokrotnie. Tryb ikon i mgły jest ustalony na początku całego gestu. Mgła pomija regiony o przeciwnym początkowym stanie, które już odpowiadają docelowemu stanowi. Tereny/ikony zachowują dotychczasowy predykat wariantu terenu i kolejkę/sąsiedztwo.

Osiem geometrii, ich rozmiary, obrys i orientacje pozostają zaakceptowane. Punkt wyłącza Rozmiar i Wypełnienie, z wyjaśnieniem jednego heksa; inne figury przywracają właściwe kontrolki. Mgła malowana odciskiem nadal korzysta z istniejących kształtów. Nie naprawiamy nieistniejącego braku ich obsługi.

Ciągłość pędzla jest małą lokalną poprawką: między otrzymanymi pozycjami próbkujemy odcinek w jednostkach mapy co najwyżej 0,4 bazowego promienia heksa i nakładamy ten sam odcisk. Wspólny visited zapobiega ponownemu przełączaniu ikon/mgły. Historia pozostaje jedna. Po wyjściu poza płótno/siatkę, MouseLeave, utracie capture lub nowym geście punkt poprzedni jest zerowany, aby nie rysować linii przy powrocie. Bez kampanii wydajnościowej i zmiany geometrii figur.

### Panel i Domyślny

Pod separatorami jest niewielki odstęp. Usuwamy tekstowy wiersz materiału pod Przybornikiem; pogrubiona złota ramka wskazuje teren **albo** ikonę, nigdy dwa równorzędne materiały. Obiekty pozostają placeholderem. Bez dwóch kolumn i pełnej przebudowy proporcji.

Tereny zamiast standardowego pionowego scrollbara mają górną/dolną kompaktową strzałkę w stałym miejscu oraz kółko. Strzałki są nieaktywne na granicach, nie znikają i nie zmieniają zakresu/rozmiaru viewportu. Nie ma bocznego paska zabierającego szerokość kafelkom. Dodaj i inne sekcje pozostają nieruchome. Wyniku testu bounds nie przedstawiamy jako pełnej próby wizualnej.

Zmiana zwinięcia panelu synchronizuje kompensację kamery i zmianę natywnego okna płótna w jednej synchronicznej sekcji z wyłączonym odrysowywaniem WM_SETREDRAW, następnie odrysowuje gotowy stan. SuspendLayout samo nie chroni przed odmalowaniem/ kopiowaniem pikseli w trakcie SetBounds. Bez timerów/opóźnień i automatycznego Dopasuj. Zachowujemy kompensację, Dopasuj, hit-testing i przeliczenie myszy. Test końcowego położenia nie dowodzi braku klatki przejściowej; ograniczenie narzędzia trzeba raportować.

Domyślny jest całkowicie tylko do odczytu po ID: blokujemy nazwę, dodawanie/usuwanie/edycję wszystkich definicji, nadpisanie i usunięcie, także przez F2/Delete i metody. Można wybierać tereny i malować mapę, zapisać jako nowy własny preset i potem go edytować/nadpisywać. Własna kopia jest wybierana dopiero po udanym zapisie; błąd/anulowanie nie zmieniają Domyślnego. Nie resetujemy automatycznie własnych presetów ani nie blokujemy edycji mapy.

### Edycja, tożsamość i pliki ikon

Przy akcjach ikon jest ołówek Edytuj ikonę. Bez aktywnej ikony komunikat Zaznacz ikonę, bez wyjątku i zmiany materiału. Dialog: nazwa, grafika z pliku, zastępcza grafika z dostępnej biblioteki i checkbox Zaktualizuj wystąpienia na bieżącej mapie, przy każdym otwarciu wyłączony. Anulowanie dialogu/importu nie zmienia niczego. Bez checkboxa dawne wystąpienia zachowują grafikę/metadane. Z nim zmieniają się wystąpienia logicznego ID edytowanej pozycji w bieżącym dokumencie, także starsze warianty tej pozycji, wraz z ich nazwą. Nie skanujemy innych map. Nie zmieniamy terenu, Fog, własnej nazwy/opisu heksa. Cała edycja biblioteki i mapy to jedna operacja historii.

LibraryIcon ma stałe logiczne ID, Name i Asset. Asset zachowuje content-hash i PNG; to odrębna tożsamość grafiki, deduplikowana przy osadzaniu w mapie. Wiele niezależnych pozycji może mieć takie same bajty i różne ID. Nie aktualizujemy wszystkich podobnych PNG przez przypadek. Heks ma opcjonalne IconEntryId i IconName, a IconId nadal wskazuje zasób. Stare dane formatu 3 bez nowych pól są dopuszczalne: stare content-ID określa dawną pojedynczą pozycję, nazwa jest z jej dawnego zasobu. To minimalne rozszerzenie formatu 3, bez migratora map i zależności od ścieżek biblioteki.

Biblioteczny JSON ma IconFormatVersion 2 i powyższe opakowanie. Dotychczasowy płaski plik ikony jest czytany w pamięci, bez startowego kasowania/przemianowania. Dopiero świadoma edycja zapisuje nowe opakowanie i czytelny plik. Nazwy `icon-Czaszka.json`, `icon-Namiot.json`, `icon-Namiot (2).json`: zawsze mały prefiks icon-, pozostała wielkość liter i polskie znaki zgodne z nazwą użytkownika/źródła. Nazwa importu pochodzi ze źródła bez rozszerzenia. Normalizacja Windows i długości ścieżki oraz sufiksy kolizji bez nadpisania. Zmiana nazwy aktualizuje jeden właściwy plik, bez zbędnej aktywnej kopii i bez długiego hasha jako nazwy. Nie rozszerzamy selektora ani nie wdrażamy kadrowania.

### Wspólna sesyjna historia ikon i bezpieczeństwo

Świadomy wyjątek od wcześniejszej zasady: historia ikon odtwarza **również pliki** importu, usunięcia, nazwy i podmiany grafiki. Jest częścią tej samej chronologii co mapa, a opcjonalna aktualizacja wystąpień jest atomowym wpisem. Nie przenosimy tej reguły na pliki presetów. Nie ma drugiego stosu ani skrótu do wyboru.

Migawki poprzednich/nowych bajtów, metadanych i ścieżek są w pamięci, dostępne tak długo jak odpowiadający wpis historii (do 300 wpisów). Usunięcie aktywnego pliku nie polega na odnajdywaniu go w Koszu; potwierdzenie mówi o kopii w pamięci, braku Kosza i utracie sesyjnego Undo po wyczyszczeniu historii. Undo usuwa/odtwarza pozycję i plik, Redo ponawia. Nowa/Otwórz zerują historię dopiero po sukcesie, błąd/anulowanie ją zachowuje. Zamknięcie/anulowanie zamknięcia respektuje pytania o zmiany mapy. Nie usuwamy aktywnych plików biblioteki podczas sprzątania historii; sprzątamy tylko własne dane tymczasowe.

Przed przejściem porównujemy oczekiwane bajty istniejącego źródła i zajętość celu. Plik źródłowy jest etapowany pod unikalną nazwą, ponownie sprawdzany, a nowy plik zapisany/Flush/atomowo przeniesiony bez prawa nadpisania obcego celu. Błąd przywraca poprzednią ścieżkę; nieudany rollback wskazuje zachowany plik do odzyskania, bez nadpisania zajętej ścieżki. Pamięć mapy/lista i stos zmieniają się dopiero po udanym przejściu dyskowym. Konflikt zewnętrzny nie przesuwa historii jak po sukcesie. Biblioteczna zmiana bez wystąpień nie oznacza projektu gwiazdką. Mapa nadal osadza tylko użyte zasoby, bez zależności od biblioteki.

### Poza zakresem i weryfikacja

Pozostają odłożone: obiekty, dwie kolumny i podział wysokości panelu, graficzna mgła/szczegółowość, współrzędne na ikonach, kadrowanie/arkusze ikon, przebudowa pełnego selektora, optymalizacja dużych map, opisy/formatowanie i przeskok prawego nagłówka. Wymagania przyszłe z sekcji 24 pozostają. Typowe mapy użytkownika 60×60–70×70; brak kampanii 200×200 nie jest nowym zadaniem ani błędem łatki.

Tylko minimalne celowane scenariusze nowych i zmienionych zachowań, bez Run-AllTests i równoważnej kampanii, również z powodu przenosin/modelu/historii. Nie usuwamy starych testów, nie przedstawiamy dawnych wyników jako nowych. Własne dane tylko tests/_work, bez prywatnej biblioteki i czyszczenia map. Krótka próba strzałek i ruchu panelu na zwykłym EXE; osobno metody/kontrolki i ograniczenia próbkowania obrazu. Bez push/tagu/Release'a. Pełny audyt wyłącznie na osobne polecenie.
## 26. Łatka 0.3.2 — obowiązujące decyzje

Pierwszeństwo przed sprzecznymi wcześniejszymi ustaleniami. Rozwijamy ukończoną 0.3.1; format mapy 3, presetu 1 i ikony bibliotecznej 2 bez zmian, źródła w src i Library obok EXE. Bez nowych zależności/usług, migracji hipotetycznych starych map, push/tagu/Release'a. Użytkownik potwierdził poprawne regiony i przeciąganie mgły, maskowanie, brak przeskoku panelu, stabilność przewijania, jedną złotą ramkę, blokady Domyślnego, edycję/historię ikon, ciągłość i reset odcinka po wyjściu z mapy oraz jeden wpis gestu. Nie diagnozujemy ich ponownie i nie zmieniamy geometrii/interpolacji. Limit 300 i utrata cofania po wypadnięciu wpisu są zaakceptowane.

### Strzałki i świadomy wybór materiału

Kliknięcie strzałki przesuwa dokładnie o Height + Margin.Vertical jednego wiersza terenu (obecnie 36 px), nie o dwa; na brzegu ograniczamy do pozostałego zakresu. Stałe miejsce i stany aktywności, kółko, nieruchome inne sekcje i Dodaj pozostają. Obie kontrolki mają takie same wymiary, padding, marginesy i wyrównanie. Używają jednego lokalnego rysunku 9×5 i jego dokładnego pionowego odbicia, nie dwóch glifów. Bez pełnego redesignu panelu.

Świadome kliknięcie terenu/ikony przy FogBrush lub FogBucket wybiera materiał i zwykły Brush. Przy zwykłym Bucket pozostaje Bucket, przy Brush pozostaje Brush; nie rozszerzamy na inne narzędzia. Pełny selektor ikon w kontekście głównego okna podlega tej samej regule. Nie wywołujemy jej przez odbudowę/odświeżanie/synchronizację, odczyt lub historię. Sam wybór nie zmienia mapy, gwiazdki ani historii i zachowuje wszystkie ustawienia pędzla. Przyszłe świadome wybieranie obiektowego materiału powinno stosować tę zasadę, ale obiektów teraz nie implementujemy.

### Wizualny wybór grafiki i nazwy ikon

Edytuj ikonę zamiast rozwijanej listy nazw ma Wybierz z biblioteki. Otwiera ten sam pełny IconPickerDialog z miniaturami i nazwami co główne okno, bez drugiego widoku biblioteki. W tym kontekście zwraca tylko grafikę do dialogu edycji, nie zmienia głównego materiału/narzędzia i nie zapisuje niczego przed OK edycji. Anuluj selektora zachowuje podgląd; anulowanie edycji zachowuje wszystkie dane. Pozostają grafika z pliku, nazwa, podgląd, domyślnie wyłączona aktualizacja wystąpień i jeden spójny wpis historii. Bez kadrowania/arkuszy lub przebudowy stylistyki całego selektora.

Generator startowych ikon w 0.3.1 już zapisuje icon-Namiot.json, icon-Czaszka.json itd. Sprawdzamy nowy pusty katalog i zachowanie znacznika, nie dodajemy niepotrzebnej poprawki. Pliki z długim content-ID są pozostałością mechanizmu 0.3.0: sam program nie przepisuje ich przy starcie; świadoma edycja i OK porządkują właściwy plik. Nie resetujemy znacznika i nie przywracamy usuniętych ikon. Zachowujemy bezpieczne nazwy, mały prefiks icon-, zapis liter nazwy i kolizje.

### Historia plików presetów

Wspólna chronologia obejmuje od teraz także pliki: nowy preset, kopię jako nowy, nadpisanie własnego, zapis zmienionej nazwy z przemianowaniem pliku i usunięcie. Operacje robocze (np. nazwa przed zapisem) zachowują dotychczasowy sens i nie wykonują dodatkowej operacji dyskowej. Jeden rzeczywisty zapis/usunięcie to jeden wpis. Identyczne bajty/ścieżka i niezmieniony projekt nie tworzą pustego wpisu.

LibraryFiles jest wyodrębnionym istniejącym mechanizmem ikon, używanym również przez presety, z bajtowymi stanami i ścieżkami w RAM. Nie tworzymy innego stosu, skrótu ani archiwum. PresetFileChange zapisuje pojedynczy stan biblioteki/pliku; EditAction łączy go z opcjonalnym stanem palety projektu, przygotowanym przed zapisaniem bez mutacji mapy. Nadpisanie samego pliku nie cofa wcześniejszej roboczej palety ani nie tworzy fałszywej gwiazdki. Nowy/kopia/usunięcie mogą rzeczywiście zmieniać projekt i mają odpowiednie oznaczenie. Nie cofamy przy okazji heksów, ikon, mgły, nazw/opisów. Domyślny całkowicie chroniony; jego własną kopię można cofnąć jak utworzenie.

Undo/Redo przywraca dokładne bajty, nazwę pliku i odpowiedni stan programu. Undo usunięcia odtwarza zapisany preset na dysku bez dodatkowego Zapisz; jeśli paleta robocza wcześniej różniła się od pliku, zachowuje ten stan różnic. Usuwanie presetów, analogicznie do ikon, odbywa się bez Kosza z kopią w pamięci. Potwierdzenie wyjaśnia brak Kosza, sesyjność, limit 300 i utratę cofania po resecie/wypadnięciu wpisu/zakończeniu programu. Nie sprzątamy prywatnej biblioteki ani Kosza Windows.

Bajty oczekiwane są zapamiętane przy odczycie/zapisie, z wykrywaniem zewnętrznych zmian i zajętych ścieżek. Historia presetów sprawdza też kolizje logicznych ID/nazw. Źródło jest etapowane i ponownie sprawdzane; nowe bajty Flush i atomowy Move bez nadpisania obcego celu; błąd przywraca poprzednią ścieżkę. Jeśli zewnętrzna kolizja zablokuje sam rollback, wskazujemy zachowaną kopię .library-session-*.tmp, bez nadpisania. Pamięć i pozycja stosu zmieniają się dopiero po udanym przejściu dyskowym; błąd pozwala rozwiązać konflikt i ponowić. Nie ma trwałego odzyskiwania poza zachowaną historią. Nowa/Otwórz zerują ją dopiero po sukcesie; błąd/anulowanie zachowuje historię. Reset nie usuwa aktywnych presetów/ikon.

### Granice i weryfikacja

Tylko kilka celowanych scenariuszy kontrolek/materiału/selektora, pustej biblioteki, dokładnej historii presetów i jednego konfliktu oraz resetu bez usuwania plików. Krótka reprezentatywna próba zwykłego EXE: mgła → materiał, wizualny wybór grafiki, testowy preset usuń/Undo z plikiem, jeden krok strzałki. Nie deklarujemy wykonania niemożliwej próby. Nie Run-AllTests, nie dawne zestawy ani ponawianie zaliczonych prób bez istotnej zmiany/błędu/niepewnego wyniku. Nie usuwamy historycznych testów; ich dawna zasada bez plikowego Undo presetów jest od 0.3.2 historyczna, nie wymaganiem przywrócenia tamtego zachowania.

Poza zakresem: obiekty, dwie kolumny, pełna stylistyka, kadrowanie/arkusze/tekstury, geometria i dalsza interpolacja, ponowna diagnoza przeskoku panelu, opisy, optymalizacja dużych map i trwałe odzyskiwanie poza limitem. Mapy nadal osadzają użyte grafiki i logiczne metadane wystąpień. Własne dane wyłącznie tests/_work, bez prywatnej Library i jej czyszczenia.
## 27. Obiekty 0.4.0 — obowiązujące wymagania

Ta sekcja zastępuje sprzeczne decyzje wcześniejszych etapów: Obiekty są funkcją, nie placeholderem. Zachowujemy ukończone 0.3.2, technologię/offline/src/Library obok EXE, bez zależności/usług i ponownego wykonywania starych prac. Testowanie tylko minimalne i celowane; bez Run-AllTests lub równoważnej kampanii bez wyraźnego osobnego polecenia. Prywatna Library i mapy nie służą do prób; własne dane tylko tests/_work. Bez push/tagu/Release'a/przepisywania historii. Zajętego EXE użytkownika nie zamykamy i nie odrzucamy danych.

### Wzorzec, grafika, instancja

ObjectTemplate to biblioteka (ObjectFormatVersion 1, logiczne Id, Name i Asset), IconAsset to wspólne PNG z content-ID, MapObject to konkretna instancja ze stałym własnym ID i TemplateId. Instancja ma Name, AssetId, swobodne X/Y świata, Size najdłuższego boku z zachowaniem proporcji, Side Ally/Neutral/Enemy, Locked, RevealsFog i RevealRadius. Nie jest polem heksa; może być wiele obiektów w jednym miejscu i poza mapą. Teren/ikona/tekst heksa są niezależne. Środek jest geometrycznym środkiem prostokąta grafiki, niezależnie od przezroczystości. Początkowo Neutralny, ruch odblokowany, odkrywanie wyłączone, Size 48, promień 1. Size 8–1024, promień 0–20, świat ±10 000 000, do 5000 instancji. Walidacja przed podmianą dokumentu.

### Biblioteki i wybór

Sekcja Obiekty: miniatury, plus, ołówek, czerwony kosz, pełny wizualny selektor i osobna lista instancji. Bez przebudowy całego lewego panelu na dwie kolumny. Dwie kompaktowe sekcje miniatur pozostawiają elastyczne miejsce przewijanym terenom; pełne selektory dają dostęp do dalszych pozycji. Czysta biblioteka ma Namiot i Wieżę oraz znacznik inicjalizacji, bez odtwarzania świadomie usuniętych wzorców. Pliki Library/Objects/object-Namiot.json, object-Drużyna (2).json: mały prefiks object-, zachowane litery nazwy, wspólna normalizacja Windows i sufiksy kolizji. ID nie zależy od ścieżki. Nie ma masowej migracji/czyszczenia prywatnych danych.

Dodawanie wzorca: z pliku lub grafika z ikon. Dodawanie ikony: z pliku lub grafika z obiektów. Edycja obu: nazwa, plik, wizualny wybór z obu bibliotek, podgląd i Zaktualizuj wystąpienia na bieżącej mapie domyślnie wyłączone. Wspólne IconPickerDialog i IconEditDialog nie tworzą drugiego systemu wyboru. Kopiujemy wyłącznie grafikę do nowego logicznego ID, bez zachowań/powiązania edycyjnego. Wybór grafiki nie przemianowuje wpisu. Anulowanie nie zapisuje zmian. Aktualizacja wzorca wpływa na nazwę/grafikę pasujących TemplateId tylko w bieżącym dokumencie, nie na pozycje/stronę/blokadę/odkrywanie ani niezależne identyczne PNG. Bez checkboxa dawne instancje zostają migawkami. Usunięcie wzorca nie usuwa instancji.

Ostatni materiał to teren / ikona / obiekt z jednym złotym zaznaczeniem albo brak materiału. Wybór wzorca przełącza na Pędzel do pojedynczego umieszczania, także po Wiadrze i narzędziach mgły. Jeden MouseDown tworzy jedną instancję, również na pustym płótnie poza mapą; drag nie stempluje, Wiadro nie umieszcza, geometrie pędzla nie dotyczą obiektów i ich kontrolki są nieaktywne. Wybór terenu/ikony zachowuje zaakceptowane reguły 0.3.2. Po udanym OK edycji ikony (także bez zmiany wartości) brak aktywnego materiału, bez automatycznego wyboru zamiennika/narzędzia/historii/gwiazdki. Pędzel/Wiadro bez materiału nic nie zmieniają; mgła nie wymaga materiału. Anuluj zachowuje wybór.

### Zaznaczanie, szczegóły i kamera

Zaznaczanie ma klik/prostokąt i lasso, wybierane prawym przyciskiem na istniejącym narzędziu; bez duplikowania narzędzi. Klik górnego w stabilnej kolejności rysowania; Ctrl przełącza przynależność. Prostokąt/lasso wybierają według centrów; lasso domykane na puszczeniu, bez Ctrl wybór zastępuje, Ctrl przełącza. Puste miejsce/Escape czyści wybór. Ruch zaznaczonej grupy zachowuje wzajemne przesunięcia, jeden gest/jeden wpis, także poza mapą. Locked można wybrać, ale nie ruszyć; grupa pomija zablokowane z krótką informacją. Brak ruchu nie tworzy pustego wpisu. Po utracie capture gest kończy się, po opuszczeniu płótna nie interpolujemy nieznanej ścieżki. Delete usuwa instancje, nie wzorce. Obiektowy skrót nie przechwytuje tekstu ani Delete kafelka terenu.

Pojedynczy wybór pokazuje szczegóły obiektu zamiast heksa: Name, Side, Size, Locked, RevealsFog, RevealRadius; jawne Zastosuj właściwości jest jednym wpisem historii. Grupa pokazuje liczbę bez masowej edycji. Szczegóły heksa mają dodatkowo Ikona: nazwa/brak, pod mgłą ???. Obiektu nie dodajemy jako pojedynczego pola heksa.

Osobna lista instancji pokazuje nazwę, miniaturę, stronę i Poza mapą. Zaznacz bez centrowania nie rusza kamery. Pokaż na mapie wybiera i centruje z rozsądną skalą, uwzględniając lewy i prawy panel, także poza mapą. Nie zmienia danych/mgły/historii. Dwa jawne polecenia w menu Dopasuj: Dopasuj mapę (tylko geometria) i Dopasuj wszystko (geometria oraz całe prostokąty wszystkich instancji, niezależnie od wyboru, także poza mapą). Bez obiektów równoważne. Fit nadal celowo pomija prawą nakładkę; jej otwarcie nie porusza kamery. Nie jest to widok MG/gracza.

### Mgła i geometria obiektów

Odkrywa wyłącznie Side Ally i RevealsFog=true; Neutralny/Wróg mają widoczne, nieaktywne kontrolki i nie odkrywają innym wejściem. Checkbox wyłączony zachowuje promień, który jest wtedy nieaktywny. 0 = heks pod środkiem, 1 = pierwszy pierścień itd. Rozmiar obrazu nie zmienia promienia. Zmiana strony wyłącza funkcję; powrót do Ally nie włącza jej automatycznie. Włączenie lub zwiększenie promienia odsłania otoczenie w tej samej operacji co ustawienie; umieszczenie uprawnionej instancji stosuje tę samą regułę (obecne bezpieczne nowe instancje są Neutralne).

Ruch każdego uprawnionego członka grupy odkrywa odcinek między zdarzeniami z próbkowaniem co najwyżej 9 jednostek świata i sześcioma rzeczywistymi sąsiadami. Próbkowanie jest ograniczone do obwiedni mapy, a właściwy hit-test wymaga rzeczywistego heksa, bez ujawniania najbliższego pola spoza mapy. Po nieznanej drodze kursor/leave/capture nie powstaje łącznik. Odkrycie jest trwałym skutkiem operacji; nie ma pętli odwracającej ręczną mgłę co klatkę, ponownego zasłaniania ani linii wzroku. Undo ruchu odtwarza tylko zmienione przez niego Fog, nie wcześniejsze odkrycia i niezwiązany tekst/teren/ikony.

Renderowanie przycina grafikę i obrys zaznaczenia po zasłoniętych wielokątach heksów, nie tylko po środku. Poza mapą nie ma mgły. Zwykły hit-test nie zdradza całkowicie ukrytego obiektu; obszarowe zaznaczanie pomija całkowicie zasłonięte. Brak nazw/tooltipów nad ukrytymi grafikami. Lista instancji celowo daje edytorowi dostęp do ukrytych danych. Mgła nie szyfruje pliku.

Resize nie usuwa obiektów. Pozycje przesuwają się razem ze starą rozszerzoną siatką, z zachowaniem heksa i lokalnego offsetu dla zachowanych komórek; nad usuniętymi i poza mapą pozostają na planszy. Orientacja przelicza ten sam indeks rozszerzonej siatki i offset w lokalnych osiach heksa (obrót offsetu o 30° między orientacjami, bez obracania grafiki), aby przybrzeżny punkt nie trafił do innego heksa. Bez snapowania lub fikcyjnych komórek dokumentu. Obiekty i geometria trafiają do tego samego wpisu Undo. Techniczne przeliczenie nie odkrywa drogi. Crop nie raportuje obiektów jako usuwanych danych.

### Historia, pliki, format

Wspólny stos 300 obejmuje utworzenie/usunięcie/ruch grupy/właściwości/fog-delta, bibliotekę obiektów i jej pliki, obok ikon/presetów/terenów. Biblioteka używa LibraryFiles: bajty w RAM, oczekiwane ścieżki i źródła, konflikty bez cichego nadpisania, brak przesunięcia stosu po błędzie i możliwość ponowienia. Także kontrola duplikatu ID wzorca. Biblioteka+aktualizacja wystąpień jest jednym wpisem po udanym przejściu dyskowym. Sama biblioteka nie oznacza mapy gwiazdką. Usuwanie bez Kosza, z jasnym potwierdzeniem sesyjności: reset/limit/zamknięcie usuwa możliwość cofnięcia, nie aktywne pliki. Nowa/Otwórz zerują zaznaczenie i historie dopiero po sukcesie; błąd/anulowanie zachowują dokument. Bez trwałego archiwum historii.

Format mapy 4 ma obowiązkowe Objects: wszystkie instancje, także poza mapą, ich pełne właściwości i logiczne źródła. IconAssets pozostaje wspólnym magazynem osadzonych PNG ikon i obiektów, deduplikowanym po SHA-256 bez powiązania edycji. Zapis tylko użytych grafik, jeden zasób dla wielu wystąpień, samowystarczalny plik bez biblioteki/źródeł. Wspólny limit 128 zasobów, 2 MiB/PNG i około 32 MiB łącznie, plik do 128 MiB. Odczyt wymaga jawnych pól obiektów i poprawnych referencji/rozmiarów/pozycji/stron/promieni przed podmianą mapy; nie wykonuje ponownie odkrywania. Brak migracji map 1–3. Import grafiki i bezpieczny zapis pozostają z 0.3.2; źródła są zwalniane.

### Granice

Nie planujemy walki, statystyk, ekwipunku/inicjatywy, wyszukiwania ścieżek, animacji ruchu lub zaawansowanych tras; nie dopisujemy ich jako przyszłych zadań. Później: niezależna warstwa światła/ciemności, źródło/zasięg światła obiektu, ciemność powracająca po odejściu, niezależnie od trwałego odkrywania. Światła teraz nie implementujemy. Nadal odłożone: widok MG/gracza, tekstury/detail, zakładki, kadrowanie/arkusze, opisy, pełny redesign i wydajnościowa kampania dużych map. Testy tylko kilku nowych scenariuszy i krótki zwykły EXE; raport uczciwie oddziela metody/okno/pominięte obszary.

## 28. Przyrost 0.4.1 — trwałe grupy, stany i podgląd mgły

Ta sekcja zastępuje sprzeczne ustalenia sekcji 27: aplikacja 0.4.1, format mapy 5. Zachowujemy Windows Forms/GDI+, lokalny WPF opisu, offline, src i Library obok EXE. Bez usług, nowych zależności, konwerterów i masowych migracji.

### Narzędzia i bieżące właściwości

Osobne widoczne przyciski Zaznaczanie, Prostokąt i Lasso; prawy przycisk nie wybiera już wariantu. Przybornik ma dwa rzędy, podpowiedzi i aktywne ramki. Rączka nad dostępną instancją przesuwa ją lub jej grupę, nad tłem kamerę. Nie otwiera szczegółów ani nie zamyka panelu podczas panowania. Respektuje efektywne blokady i mgłę. Pusty klik poza mapą odznacza heks/zamyka jego szczegóły, bez edycji dokumentu; klik obiektu nie jest pustym kliknięciem.

Właściwości instancji działają na bieżąco, bez Zastosuj. Checkbox/stan tworzy pojedynczą operację; nazwa i ciągła zmiana liczbowa są scalane do sesji pola. Sesję kończy inna operacja, utrata fokusu, wybór, zapis, historia lub zamknięcie. Puste/przejściowo niepoprawne wartości liczbowe i pusta nazwa nie trafiają do modelu; synchronizacja kontrolek nie wykonuje edycji. Nowe instancje mają rozmiar 30, istniejące pozostają bez zmian; zakres 8–1024 zachowany. Czerwony Usuń instancję dotyczy mapy, kosz wzorca jest nieaktywny bez jego wyboru.

Nazwa wzorca jest tylko początkową nazwą nowej instancji. Późniejsze nazwy są niezależne. Aktualizacja wystąpień wzorca aktualizuje grafikę powiązanych TemplateId, bez przemianowania instancji; checkbox mówi o grafice. Reguły nazw ikon heksowych pozostają bez zmian.

### Definicje stanów

Sojusznik (zielony, pozwala odkrywać), Neutralny (niebieski, nie pozwala) i Wróg (czerwony, nie pozwala) są kafelkami z nazwą, podpowiedzią i ramką wyboru. Plus dodaje dokumentowy stan: nazwa, kolor i Pozwala odkrywać mgłę, ze stabilnym ID niezależnym od wyglądu. Kafelki zawijają się; plus idzie za ostatnim. Dodanie stanu nie przypisuje go automatycznie do instancji. Nie implementujemy edycji/usuwania definicji ani globalnej biblioteki stanów.

Najpierw efektywny stan daje uprawnienie, następnie działa efektywny checkbox i promień 0–20. Stan bez uprawnienia zawsze blokuje skuteczne odkrywanie. Indywidualna zmiana na taki stan wyłącza bazowy checkbox; powrót go nie włącza. Kontrolki pozostają widoczne. Grupa może ograniczyć skuteczność bez niszczenia bazowego checkboxa. Promień 0 to heks pod środkiem, 1 pierwszy pierścień itd.; poza mapą nie ma najbliższego heksa.

### Model i wybór trwałej grupy

Grupa ma stabilne ID, nazwę i listę ID członków. Obiekt należy najwyżej do jednej grupy; brak zagnieżdżania. Grupuj wymaga co najmniej dwóch niezgrupowanych instancji. Mieszany wybór daje komunikat, bez ukrytego rozłączania. Nowa grupa nie zmienia właściwości członków i ma wszystkie nadpisania wyłączone.

Klik członka wybiera grupę; Ctrl dodaje/odejmuje grupę lub niezgrupowany obiekt; Alt wybiera pojedynczego członka także przed wcześniejszym wyborem grupy. Prostokąt/lasso rozszerzają trafionego członka do grupy. Obrysy ukrytych członków pozostają przycięte mgłą. Panel członka pokazuje grupę, przejście do niej i Odłącz; panel grupy nazwę, członków, wybór pojedynczego, nakładki i Rozwiąż. Delete usuwa wybrane instancje jednym wpisem. Alt-wybór umożliwia usunięcie jednego; puste referencje/grupy są usuwane, jeden członek może pozostać grupą.

### Odwracalne nakładki

Bazowe właściwości instancji są zachowane. Grupa ma opcjonalne nadpisania stanu, blokady, odkrywania, promienia i rozmiaru, każde z Indywidualnie. Rozmiar: Indywidualnie, Przesunięcie od bazowego (±1016, wynik ograniczany do 8–1024) albo Wspólny (8–1024). Przeliczanie nie kumuluje offsetu, nie przesuwa środków i zachowuje proporcje. Jawna blokada true blokuje wszystkich; false może odblokować bazowo zablokowanego. Alt-edycja zmienia bazę, nie wyłącza nakładki. Panel członka wyjaśnia wartości efektywne.

Odłącz/Rozwiąż pyta: Zachowaj wynikowe ustawienia / Przywróć indywidualne / Wybierz dla każdej właściwości / Anuluj. Kategorie: stan, rozmiar, blokada, odkrywanie, promień. Przy rozwiązaniu decyzja kategorii dotyczy całej grupy. Zachowaj zapisuje efektywne do bazy z respektowaniem uprawnień; Przywróć odsłania zachowaną bazę. Nazwy, pozycje i dawne odkrycia pozostają. Zmiana członkostwa, właściwości i wynikającej nowej mgły jest jednym Undo. Anulowanie niczego nie zmienia.

### Aktywne odkrywanie i flaga widoku

Po ręcznej mgle, ruchu/umieszczeniu, zmianach wpływających na odkrywanie i odłączeniu/rozwiązaniu uzgadniamy wynik ze wszystkimi aktualnymi efektywnymi zasięgami. Ich heksy pozostają odkryte także podczas ręcznego gestu. Nie ma pętli co klatkę. Jeden gest/ustawienie zawiera końcową deltę mgły, a Undo/Redo odtwarza tę deltę bez nowej operacji uzgadniania. Undo ruchu nadal nie zasłania wcześniejszych odkryć. Odczyt nie uruchamia ponownie odkrywania.

Podgląd bez mgły to oznaczona flaga widoku: bez kopiowania mapy, zmiany Fog, historii, gwiazdki lub zapisu flagi. Pokazuje i pozwala edytować rzeczywiste heksy/obiekty. Ruch nadal odkrywa rzeczywiste Fog. Nowa/Otwórz po sukcesie wyłącza podgląd. Ręczny gest mgły pyta o normalną widoczność: odmowa nie zmienia danych; zgoda wyłącza podgląd, ale gest jest anulowany i trzeba go ponowić.

### Lista i dopasowanie

Lista: Nazwa z miniaturą / efektywny Stan / Pozycja / Mgła. Pozycja jest pusta na mapie, Poza mapą poza nią. Mgła: Widoczny / Częściowo ukryty / Ukryty. Częściowe i pełne zasłonięcie maskuje nazwę, stan i pozycję przez ???, daje neutralną miniaturę i nie ujawnia danych tooltipem. Klasyfikacja dotyczy przecięcia prostokąta grafiki z geometrią zasłoniętych heksów, bez analizy pikseli alfa. Poza mapą brak mgły. Podgląd pokazuje realne dane, lecz kolumna Mgła nadal opisuje zapisany stan, zgodnie z tytułem okna. Lista pozwala świadomie zaznaczyć/Pokaż ukryty obiekt bez odkrywania heksów. To narzędzie edytora, nie zabezpieczony widok gracza.

Dopasuj mapę i wszystko celowo pomijają prawą nakładkę. Wspólna suma obwiedni i jeden algorytm/margines dają dokładnie identyczny kadr, jeśli efektywne prostokąty wszystkich grafik mieszczą się w obwiedni mapy. Wystające grafiki prawidłowo zmieniają kadr. Menu Dopasuj ma styl aplikacji; Otwórz nadal dopasowuje samą mapę.

### Format i historia

Format 5 dodaje obowiązkowe ObjectStates i Groups, zachowuje bazowe Objects i wspólny IconAssets. Side wskazuje ID stanu. Zapis zawiera członkostwo/nakładki i użyte osadzone grafiki, bez zależności od Library. Starsze mapy nie są konwertowane ani nadpisywane podczas odmowy odczytu. Walidacja przed podmianą obejmuje unikalne ID, poprawne referencje stanów/członków, brak wielu grup/nesting, skończone liczby i zakresy. Limity: 100 stanów, 2500 grup, 5000 instancji; dotychczasowe limity zasobów i bezpieczny zapis pozostają.

Wspólna historia 300 obejmuje grupowanie/nakładki/odłączanie/własne stany/usunięcia i potrzebne delty mgły obok mapy oraz chronionych bajtowych operacji plików bibliotek. Wybór, kamera i podgląd nie są historią. Osobne historie nazwy/opisu heksa pozostają. Nowa/Otwórz resetują dokument po sukcesie, błąd/anulowanie go zachowuje.

### Granice i weryfikacja

Bez zagnieżdżonych grup, światła/ciemności, widoku MG/gracza, tekstur/detail, zakładek, kadrowania, redesignu i optymalizacji dużych map. Walki/statystyk/ekwipunku, tras/pathfindingu/animacji nie planujemy w tym programie. Nie wznawiamy zaakceptowanych prac 0.4.0. Testy tylko celowane nowych zachowań; raport rozdziela metody/kontrolki, faktyczne próby zwykłego EXE i niewykonane obszary, bez deklaracji kompleksowej weryfikacji.

## 29. Przyrost 0.4.2

- Program korzysta z dostarczonej ikony `assets/app/icon.ico`. Kompilator osadza ją w EXE. Okno odczytuje ICO bez blokady pliku i przy błędzie używa zasobu EXE. `Rebuild-Program.bat` uruchamia `Build.ps1` względem swojego katalogu. Wynik zastępuje poprzednią binarkę po udanej kompilacji.
- `Library/Objects/States` przechowuje definicje w plikach `state-Nazwa.json`. Podstawowe ID można edytować i są chronione przed usunięciem. Czysta biblioteka bierze ich definicje z kodu. Nowa mapa bierze stany z biblioteki. Otwarta zachowuje swoje definicje. Plus dodaje stan w obu miejscach. Edycja aktualizuje mapę po zaznaczeniu checkboxa, a usunięcie pliku zachowuje definicję mapy. Stan z dokumentu można świadomie zapisać do biblioteki. Pliki, dokument i delty mgły podlegają wspólnej historii do 300 operacji.
- Format 6 zapisuje ramki i definicje podstawowe z możliwością edycji. Odczyt formatu 5 przyjmuje brak ramki jako wyłączenie. Zapis osadza użyte grafiki, definicje podstawowe i własne stany użyte przez obiekt lub grupę. Uwzględnia bazę przykrytą nakładką i zapisuje pełną paletę terenów projektu.
- Do zaznaczonej grupy można dodać niezgrupowane obiekty. Kilka zaznaczonych grup można połączyć, zachowując ID i ustawienia wybranej grupy lub tworząc nową nazwaną grupę ze świeżymi ustawieniami. Kolejność propozycji wynika z kolejności zaznaczenia, a przy pojedynczym geście obszarowym z kolejności grup w dokumencie. Operacja obejmuje wszystkie wybrane instancje, zachowuje bazę i uzgadnia mgłę w jednym wpisie. Opcjonalna kreskowana ramka z wybranym kolorem otacza każdą grafikę i jest przycinana przez mgłę.
- Lista instancji maskuje dane i miniaturę do 50% widoczności włącznie. Liczy sumę przecięć prostokąta grafiki z rozłącznymi wnętrzami zasłoniętych heksów. Próg używa wartości przed zaokrągleniem. Etykieta częściowego ukrycia podaje całkowity procent ukrytej powierzchni, z połówką w górę. Podgląd ujawnia dane, a kolumna mgły zachowuje opis geometrii.
- Usuwanie z mapy przez przycisk lub Delete prowadzi do jednego potwierdzenia. Ctrl+Z i Ctrl+Y rozpoznają dokładne modyfikatory. Ctrl+Shift+Z nie zmienia historii. Dopasuj przełącza menu tym samym przyciskiem. Minimalna wysokość okna wynosi 720 px.
- Do późniejszej pracy: zapis ikon, wzorców obiektów i przyszłych tekstur lub tła z odebranej mapy do biblioteki, mapa jako wizualny katalog grafik, wybór sposobu odłączenia dla każdego członka, przeprojektowanie paneli, światło, tekstury, zakładki i kadrowanie.

## 30. Przyrost 0.4.3

- Przerywana ramka grupy jest bliżej grafiki, złoty obrys wyboru dalej. Obrysy są odrębne dla każdego członka i przycinane przez mgłę.
- Lista obiektów na mapie pokazuje miniaturę, nazwę, efektywny stan z kolorowym znacznikiem, grupę, pozycję i mgłę. Maskowane teksty oraz znaczniki nie ujawniają danych. Nagłówki przełączają rosnąco, malejąco i porządek dokumentu. Klucz tekstowy to tekst widoczny, a klucz mgły to liczbowy udział zakrycia. Remisy zachowują kolejność dokumentu. Zaznacz i Pokaż używają ID.
- Prawy panel jest pozycjonowany przed pokazaniem. Tło i natywne kontrolki tworzą kompozytową gałąź okien z pełnym synchronicznym odrysowaniem przy otwarciu i zmianie struktury. Istniejące kontrolki oraz WPF pozostają w tym samym drzewie.
- Usuń stan z mapy pokazuje referencje i zamiennik przed zmianą. Domyślne ID to Neutral. Chronione ID są wyłączone z usuwania. Jedna transakcja zastępuje referencje bazowe i grupowe, uwzględnia mgłę i opcjonalnie usuwa plik. Format 6 może zawierać `ExcludedStateIds`, aby biblioteka nie przywracała usuniętego stanu tej mapie. Odczyt 5 i 6 traktuje brak pola jako pustą listę.
- Pliki bibliotek mogą zawierać `LibraryOrder`. Dodawanie dopisuje po bieżącej kolejności, edycja zachowuje klucz, a historia przywraca plik i pozycję. Starsze pozycje mają deterministyczny porządek ID. Domyślne stany i preset pozostają na początku. Tereny zachowują kolejność tablicy w palecie. Rozruch nie dopisuje klucza dawnym plikom.
- Menu Widok pozostaje otwarte po przełączeniu warstwy. Flagi Tereny, Ikony, Obiekty i Mgła dotyczą widoku. Edycja ukrytej warstwy może przywrócić jej widoczność, po czym wymaga ponowienia operacji. Aktualizacja mapy z dialogu biblioteki sprawdza warstwę przed zamknięciem dialogu.
- Budowanie oczekuje `assets/app/icon.ico`. Weryfikuje format i publikuje EXE po kompilacji. Eksplorator może odczytywać ikonę z pamięci podręcznej powłoki.
- Na później pozostają bardziej intuicyjne akcje edycji i usuwania stanów dostępne bez prawego przycisku.

## 31. Przyrost 0.5.0

- Kompozycja HWND obejmuje tylko natywne szczegóły obiektów. ElementHost i WPF w szczegółach heksa są poza tą gałęzią. Ponowne pokazanie już załadowanego opisu zachowuje jego treść i historię. Zmiana heksa lub stanu mgły może załadować właściwy opis.
- Ponowny zwykły klik wybranej instancji lub członka dokładnie wybranej grupy odznacza ją i zamyka szczegóły. Decyzja zapada na końcu gestu, po odróżnieniu kliknięcia od przesunięcia. Ctrl i Alt zachowują swoje role. Lista używa efektywnego stanu grupowego, a mgła zachowuje dotychczasowy próg maskowania 50%.
- Prawy klik plusa stanów pozwala świadomie usunąć wykluczenie po stabilnym ID, jeżeli w bibliotece pozostaje plik stanu. Cofnięcie przywraca wykluczenie. Wybór nie przypisuje stanu obiektom i nie nadpisuje skonfliktowanej definicji. Lewy klik tworzy nowy stan.
- Teren ma jednolity kolor albo kwadratowy wycinek PNG 256 × 256. Obie orientacje korzystają z tego samego środka, skali i nieobróconego obrazu. Maski odcinają tylko fragmenty poza heksami. Przezroczystość źródłowa jest zachowana, a pod grafiką pozostaje kolor podkładu terenu.
- Import nieruchomych PNG, JPEG, BMP i GIF ma limit 16 MiB i 4096 × 4096. Wypełnij ustawia początkowy kadr z pokryciem całego kwadratu. Przeciągnięcie przesuwa obraz pod nieruchomą maską, a kółko zmienia przybliżenie. Maska Pointy Top / Flat Top nie resetuje kadru. Zatwierdzenie zapisuje wycinek do biblioteki i zwalnia źródło. Anulowanie kadru niczego nie zapisuje.
- `Library/Terrains/Graphics` zawiera `terrain-Nazwa.json` z ID, nazwą, kolejnością i osadzonym PNG. Wybór, dodawanie, edycja i usuwanie są dostępne z edycji terenu. Można kadrować zapisany wycinek lub ponownie wskazać źródło. Sesyjna historia plików chroni obce zmiany i zajęte ścieżki. Potwierdzone zapisy do biblioteki są odrębne od zatwierdzenia edycji terenu.
- Heks i paleta odwołują się do treści wycinka. Zmiana zasobu biblioteki nie przemalowuje heksów ani nie zmienia zapisanych presetów. Zmiana terenu na mapie zachowuje inne warstwy. Region Wiadra terenu zależy od wariantu, a Wiadra mgły od dotychczasowych danych regionu. Widok Tereny zastępuje teksturę neutralnym kolorem bez utraty danych. Mgła zasłania teksturę.
- Mapa 7 zapisuje jedną tabelę `TerrainAssets` dla grafik heksów i wszystkich palet dokumentu. Preset 2 ma własną tabelę dla swojej palety. Odwołania `TextureId` pozwalają deduplikować dane według zawartości. Pliki są niezależne od biblioteki. Limity to 128 grafik i 44 MiB Base64 na tabelę, 48 MiB na preset i 128 MiB na mapę. Program zachowuje odczyt map 5–6 i presetów 1.
- Teren, stan i ramka grupy używają wspólnego dialogu HSV z podglądem poprzedniego i nowego koloru. Pole HEX przyjmuje dokładnie `#RRGGBB` bez rozróżniania wielkości liter. Niepełny lub błędny HEX blokuje zatwierdzenie. Ołówek terenu Domyślnego pokazuje wyjaśnienie i nie otwiera edycji.
- Odłożono poziomy szczegółowości, tło mapy, światło, zakładki, przebudowę opisów i paneli, drżenie nagłówka prawego panelu, dalszą diagnozę ikony powłoki oraz zapis osadzonych zasobów z otrzymanej mapy do biblioteki.

## 32. Przyrost 0.5.1 — pełne źródła, pule i tło

Ta sekcja zastępuje zapis wyłącznie małego wycinka z sekcji 31. Każde źródło zachowuje oryginalne bajty nieruchomego PNG/JPEG/BMP/GIF (16 MiB, do 4096×4096); treściowa tożsamość SHA-256 jest potwierdzana długością i bajtami. Logiczna pozycja biblioteki ma niezależne ID. Źródło jest wspólne, nie tożsamość edycyjna. Duplikat definicji wymaga identycznych źródeł, obu transformacji i połączenia; dialog daje istniejącą/nową/anuluj, z miniaturami i nazwami. Inny kadr nie jest identyczną definicją. Bez podobieństwa wizualnego i automatycznego czyszczenia.

Dwa podglądy obok siebie: Pointy Top, Flat Top. Transformacje zachowują znormalizowany środek, zoom 1–24 z ograniczeniem pokrycia i obrót modulo 360°. Lewy/środkowy przycisk przesuwa obraz, kółko zmienia zoom, suwak obrót, reset daje 0°. Nowy import jest połączony. Połączenie/rozłączenie nie resetuje wcześniejszych różnic. Obrót stosuje deltę, zoom wspólny współczynnik, ruch wspólną deltę źródła ograniczoną przez oba kadry; pokrycie obróconego kwadratu może wymagać wspólnego zwiększenia skali. Wybór orientacji mapy używa właściwego kadru, bez automatycznych 30°. Ponowna edycja korzysta z pełnego źródła i poprzednich parametrów, także bez biblioteki.

Teren ma 1–32 warianty kolor/grafika/mieszanka, edytowane kafelkami i plusem. Można zmienić typ; nie można usunąć ostatniego. Nie ma globalnego przełącznika typu całego terenu. Anuluj wariantu nie zmienia puli. Zatwierdzony import biblioteczny pozostaje niezależną operacją. Kafelek terenu pokazuje pierwszy wariant, pełne proporcjonalnie przycięte tło i pogrubioną nazwę na ciemnym podkładzie; miniatura nie losuje.

Warianty mają równe prawdopodobieństwo, niezależne losowanie bez wymuszonej równowagi. Heks przechowuje wybrany ID i migawkę wyglądu. Jeden gest odwiedza pole raz; redraw/orientacja/odczyt/Redo niczego nie losują. Pula może zmieniać przyszłe malowanie bez przemalowania starych pól; jawna aktualizacja ma jedno Undo i zapamiętane wyniki. Regiony terenu/ikon używają logicznego TerrainId, a mgły TerrainId i początkowego Fog. Nazwa, kolor lub tekstura wybranego wyglądu nie rozbijają jednego rodzaju terenu. Nie analizujemy pikseli.

Prawy klik narzędzi mgły otwiera Wygląd mgły, wspólny edytor wariantów. Domyślnie szarość. Losowanie następuje przy rzeczywistym nałożeniu Fog i jest zapisywane; pod PNG zawsze nieprzezroczysta baza. Edycja puli przyszła, jawny domyślnie wyłączony checkbox może zmienić wygląd już zasłoniętych heksów w jednym Undo, bez zasłaniania nowych. Ochrona odkrywców i warstwy pozostają.

Tło obok Biblioteki zachowuje pełne źródło i prostokąt Left/Top/Width/Height. Przycinanie narożnikami lub nowym prostokątem myszy, proporcjonalne cover, krycie 0–100, nasycenie 0–200 (0 szarość), rozmycie 0–24. Efekty nie zmieniają źródła. Obraz wypełnia ekranowy obszar płótna, nie zależy od pan/zoom i nie wchodzi do obwiedni Dopasuj. Bufor efektów odbudowywany po ustawieniach/rozmiarze, nie po każdym MouseMove. Edycja/usunięcie jedno Undo, Anuluj niczego nie zmienia. Widok → Tło jest flagą bez gwiazdki/historii; Nowa/Otwórz przywracają widoczność.

Mapa 8 i preset 3 przechowują deduplikowane GraphicSources oraz TerrainAssets z dwoma kadrami. Uwzględniają zastosowane wyglądy, wszystkie palety projektu, mgłę i tło; nie całą bibliotekę. Cache jest pochodny. Źródło raz na tabelę, nie raz na heks. Biblioteka format 2: terrain-Nazwa.json + Sources/source-SHA256.json, bezwzględne ścieżki nie trafiają do danych. Czytelne sufiksy, kolejność i LibraryFiles pozostają. Magazyn Sources jest niezmienny i zachowuje źródła do ponownego użycia po cofnięciu/usunięciu wpisu; brak automatycznego sprzątania prywatnych danych.

Budżety: 64 pełne źródła /64 MiB danych, 256 definicji, 128 aktywnych wpisów biblioteki, 32 warianty/pulę, mapa 128 MiB, preset 112 MiB. Wyniki 256×256, LRU do 256 kafelków/64 MiB; bufor tła do 2048 w większym wymiarze. Przekroczenie odrzuca operację czytelnym błędem. Przyjęto jawnie nowe formaty bez odczytu starych map/presetów/wycinków. Stare pliki nie są usuwane ani migrowane; nie odtwarzamy utraconego pełnego źródła.

Minimalne testy mają jawny Case; brak parametru nie uruchamia kampanii. Raport rozdziela metody i zwykły EXE. Bez pełnych testów, DPI i benchmarków. Odłożone: high/low detail, światło, widok gracza, zakładki, eksport osadzonych zasobów do biblioteki, wagi, przebudowa opisów, nagłówek prawego panelu i dalsza diagnoza ikony powłoki. Bez ogólnego edytora obrazów, AI, walki, tras i animacji.

Zasada wydania: funkcje, poprawki i uzgodnione audyty kończą się przed 1.0.0. Sam przyszły numer 1.0.0 oznacza wyłącznie zmianę oznaczeń, bez dodatkowych funkcji lub stylistyki. Nie wykonujemy teraz tego przejścia ani audytu.

### Poprawka 0.5.2 — zapis presetów przy pominiętych wpisach

Inwentaryzacja kolizji plików presetów jest oddzielna od importu. Czytelne ID i nazwa pominiętego wpisu rezerwują tożsamość, lecz jego nieobsługiwane tereny nie blokują utworzenia innego poprawnego presetu. Nie traktujemy pominiętej zawartości jako poprawnie zaimportowanej. Brak możliwej do sprawdzenia tożsamości, kolizja ID/nazwy lub zewnętrzna zmiana nadal odrzuca operację bez połowicznej zmiany projektu/historii/dysku. Kandydat i rzeczywiście nadpisywany plik przechodzą pełną walidację aktualnego formatu. Ta sama reguła dotyczy odtwarzania historii pliku. Bez migracji, kasowania prywatnych danych i zmiany formatów: mapa 8, preset 3, grafika biblioteki 2.

## 33. Przyrost 0.5.3 — wersje powierzchni i aktualizacja układu

Ta sekcja zastępuje regułę regionu opartą wyłącznie na TerrainId i wcześniejsze budżety z sekcji 32. Model rozróżnia logiczny `TerrainId`, zastosowaną wersję `VariantId`/`Revision` i pozycję puli `FillVariant.Id` (w heksie `FillVariantId`). Wiadro terenu/ikon wyznacza spójny region po TerrainId i VariantId. Różne wyglądy jednej zastosowanej wersji pozostają wspólnym regionem, nowsza wersja stanowi granicę. Mgła dodatkowo wymaga zgodnego początkowego Fog. Region jest zamrożony przed zmianą gestu, nie porównuje koloru, nazwy ani pikseli. Usunięcie terenu z palety nie usuwa tych danych z heksów.

Zmiana zawartości puli tworzy nową wersję definicji; sama nazwa i kolejność nie. Porównanie powierzchni odbywa się po stabilnych ID pozycji, niezależnie od indeksu. Pod „Zastosuj do bieżącej mapy” znajduje się zależna opcja „Zachowaj rozmieszczenie wariantów”, domyślnie zaznaczona. Bez głównej opcji mapy nie zmieniamy. Aktualizacja obejmuje wyłącznie edytowaną wersję TerrainId+VariantId. Przy zachowaniu układu: istniejące ID zmienia swój wygląd w miejscu, nowa pozycja nie zajmuje pól, usunięta pozostawia historyczny wygląd i zasoby oraz dawną wersję na swoich heksach. Nie przywracamy jej do puli. Przy wyłączonym zachowaniu losujemy z aktualnej puli i zapisujemy rezultat. Jedno Undo/Redo obejmuje paletę i właściwe delty heksów, bez ponownego losowania w Redo. Nie dotykamy tekstu i niezależnych warstw.

Analogiczna opcja wyglądu mgły aktualizuje po ID tylko już zasłonięte heksy; usunięte pozycje pozostawiają migawki. Nie zmienia zakresu Fog ani ochrony odkrywców. Identyczne grafiki mogą występować w puli wielokrotnie: każda pozycja ma osobne ID i równy los, a źródło fizycznie współdzielimy. Nie ma wag ani scalania pozycji przez deduplikację źródła.

Kadry zachowują dotychczasową geometrię, niezależność i względne łączenie. Dialog dekoduje źródło raz do bufora do 1024 px i rysuje biliniowo; wynik mapy/zapisu nadal korzysta z właściwego źródła i transformacji. Invalidate łączy odrysowania do aktualnego stanu, bez kolejki asynchronicznych bitmap. Miniatury edytora puli są współdzielone w czasie życia dialogu i odtwarzane tylko dla nowych definicji. Tożsamość tego samego niezmiennego obiektu źródła nie wymaga ponownego Base64; różne obiekty nadal sprawdzają bajty, nie sam hash. Katalog grafik po walidacji zachowuje metadane i ścieżkę magazynu, a przy wyborze przypina bajtową migawkę do dokumentu. Dokument nie zależy od późniejszego pliku biblioteki.

Po modalnej edycji filtr płótna odrzuca Down/double-click ze starszym znacznikiem kolejki oraz końcówkę kliknięcia przycisku dialogu w systemowym obszarze/czasie dwukliku. Resetujemy właściciela gestu/przechwycenie dotychczasową ścieżką. Nie stosujemy globalnego opóźnienia ani DoEvents; świadomy nowy gest poza obszarem kończącego kliknięcia działa od razu. Bez aktualizacji mapy samo zatwierdzenie edycji nie maluje heksów.

Nazwa na kafelku jest pogrubiona, bez ciemnego podkładu. Jeden czarny albo biały kolor całego napisu ma przeciwny obrys. Wybór kontrastu jest buforowany według koloru/miniatury, z małą siatką próbek pasma tekstu; nie analizujemy obrazu przy każdym Paint. Wymiary, złoty wybór, tooltip i akcje pozostają.

Tło zachowuje zaakceptowane cover, centrowanie, statyczność i obszar płótna. Edytor ma 8 uchwytów; środek krawędzi zmienia tylko jej granicę, minimum kadru wynosi 2% wymiaru źródła. „Podgląd na płótnie” zachowuje proporcje canvas.ClientSize i korzysta z tej samej logiki cover/efektów w mniejszym buforze. Krycie nie regeneruje filtrowanego obrazu. Zmiany suwaków zlecają najwyżej jedno oczekujące odświeżenie najnowszych parametrów, bez timera i pracownika UI. Reset nasycenia to 100%. Kolejność Widok: Tło → Tereny → Ikony → Obiekty → Mgła.

Limity centralizuje `src/GraphicLimits.cs`: plik źródła 32 MiB, bok 4096, 64 źródła i 96 MiB pełnych bajtów na dokument/preset, magazyn biblioteki 64 źródła/192 MiB z nieaktywnymi. Do 256 definicji, 128 aktywnych grafik, 32 pozycje/pulę. Mapa 256 MiB, preset 160 MiB, plik JSON źródła do Base64(32 MiB)+64 KiB. Cache pozostaje 256 wyników 256² (około 64 MiB ARGB), tło do 2048, podgląd kadru do 1024. Bajty pliku źródła i pamięć rozkodowanej bitmapy to różne budżety: 4096² ARGB to około 64 MiB bez buforów pomocniczych. Nie zwiększamy liczby wariantów ani cache. Pełna tabela zmian w raporcie. Bez automatycznego sprzątania lub ładowania całej zawartości magazynu do stałej pamięci katalogu.

Mapa 8, preset 3 i biblioteka grafik 2 pozostają: potrzebne ID, migawki, pełne źródła i transformacje już są zapisywane. Zmiana naprawia ich użycie, nie strukturę. Potrzebne historyczne zasoby pozostają w przenośnym zapisie. Bez migracji i usuwania dawnych plików. Komunikat zapisu presetu opisuje sesyjne Undo/Redo plików z limitem 300 i ochroną konfliktów, bez historii po restarcie. Pominięty syntetyczny wpis grafiki o czytelnym ID nie blokuje innego poprawnego importu; nie zostaje zaimportowany jako poprawny.

Backlog UX, bez implementacji w tej wersji: gwiazdka przy wyborze/zmianie presetu, rozdzielenie zapisów mapy i presetu, szersza semantyka ostrzeżeń przy zamykaniu i automatyczny zapis presetów. Pozostałe odłożone funkcje bez zmian. Próby są selektywne; raport rozdziela pomiary metod, kontrolki i zwykły EXE, bez deklaracji pełnej płynności lub kompleksowego audytu.

## 34. Przyrost 0.5.4 — robocze warianty i pojedynczy kadr

Nowe pola mapy i rozszerzane brzegi używają zarezerwowanej dokumentowej tożsamości `map-unpainted` / `map-unpainted-v1` / `map-unpainted-fill`. Wygląd początkowy szary, nazwa „Niepomalowany”. Nie jest to pozycja presetu ani Czerń/Pustka, ani brak heksa. Preset nie może deklarować tej tożsamości. Odczyt waliduje jej spójną reprezentację. Pomalowanie neutralnym jest rzeczywistą zmianą nawet przy tym samym kolorze. Aktualizacja neutralnego i wybór presetu nie przypisują go do pustych pól. Wiadro respektuje odrębność i dotychczasowe granice historycznych wersji. Zapis i historia używają istniejących pól ID; nie zgadujemy stanu starych map po wyglądzie.

Edytor puli terenu i mgły ma kwadratowe kafelki88×88 i taki sam plus, cover grafiki z zachowaniem proporcji, odstępy i scroll. Czerwony × jest stale widoczny i kontrastowy, nie otwiera edycji ani pytania; nie usuwa ostatniego wariantu. Tooltip/stan dostępności wyjaśnia blokadę. Zachowane menu prawego przycisku wywołuje tę samą operację.

Lokalna historia przechowuje100 operacji puli: dodanie/usunięcie/zaakceptowane edycje koloru, typu, grafiki i kadru. Snapshot kopiuje pozycje i transformacje, dzieląc niezmienne pełne źródła. Undo odtwarza kolejność, ID i oba kadry. Brak zmiany/anulowanie nie daje wpisu; nowa rzeczywista operacja usuwa lokalne Redo. Ctrl+Z cofa, Ctrl+Y ponawia. Pole tekstowe zachowuje swoją obsługę, modalny picker/kadr nie kieruje skrótu do nadrzędnej historii. Główne Undo mapy nie jest uruchamiane. Zatwierdzenie daje dotychczasową jedną transakcję dokumentu przy zmianie, Anuluj odrzuca pulę, nowy dialog ma pusty stos. Import/rename/delete biblioteki pozostają odrębną globalną historią plików; lokalna historia cofa przypisanie, nie plik. UI nie dodaje zmiany kolejności, której dotąd nie obsługiwało.

Przycisk terenu przedstawia deterministyczną mozaikę dwóch rzędów regularnych miniheksów przyciętych do dotychczasowego prostokąta. Reprezentuje do12 różnych pozycji, przy mniejszej puli każdą przynajmniej raz, a pozostałe miejsca stabilnym uzupełnieniem. Większa pula ma podzbiór wybierany z hash porządku ID; pełna liczba w tooltipie. Powtórzone pozycje nie są scalane. Seed i cache zależą od tożsamości/zawartości puli i wymiarów; nazwa/hover/scroll/zaznaczenie/repaint nie losują układu. Orientacja zmienia maskę i kadr, nie wymaga nowego losowania. Nie używamy generatora malowania. Wynik jest buforowany w kafelku i zwalniany przy zastąpieniu/usunięciu. Pozostają nazwa z kontrastowym obrysem, złota ramka i oddzielne akcje.

Kadrowanie ma jeden większy podgląd i selektor Pointy Top / Flat Top. Start w orientacji mapy bez jej zmieniania. Nowy import do pierwszego przełączenia aktualizuje oba zestawy parametrów wspólnymi deltami i ograniczeniami pokrycia; renderowany jest tylko aktywny. Pierwsze przełączenie rozłącza bez resetu, kolejne nie łączą. Nie ma przycisku ponownego łączenia. Re-edit od początku ignoruje dawny Linked jako polecenie łączenia. Oba kadry i pełne źródło nadal są zachowane. Nowy import/zmieniony kadr zapisuje Linked=false; całkowicie niezmienione OK istniejącego zasobu zachowuje dawną reprezentację/ID, aby nie tworzyć ukrytej edycji. Stare metadane nie włączają łączenia przy re-edit. Anuluj niczego nie zmienia. Cache podglądu1024, proporcje, ruch/kółko/obrót/reset i pokrycie pozostają, bez drugiego niewidocznego renderera i kolejki klatek.

Edytor tła ma równe powierzchnie365×310, wspólną górną linię i symetryczne marginesy. Lewa mieści obraz/kadr, prawa obraz dopasowany do proporcji canvas, z dopuszczonymi pasami. Zatwierdzony cover/centrowanie/statyczność i zakres płótna bez zmian. Podczas gestu suwaka cache geometrii cover160px pozwala lżej stosować najnowszą macierz nasycenia/blur; po MouseUp/KeyUp otrzymujemy dokładny renderer większego podglądu. Nie zapisujemy pomniejszonego wyniku jako źródła ani kadru. Zachowane krycie, blur, reset100%, uchwyty, Anuluj i jedna transakcja. Brak timera/pracownika i stosu zaległych klatek.

**Nowa reguła alpha zastępuje wcześniejsze wymaganie nieprzezroczystej bazy pod grafiką mgły.** Kolor mgły jest nieprzezroczysty, grafika zachowuje własne alpha i jest nakładana ponad rzeczywistymi warstwami, bez podkładu. Może pokazać teren/ikony/grafiki obiektów pod spodem. Nie zmienia to logicznego Fog: szczegóły/lista/procent geometryczny/hit-test i clipping obrysów nadal używają heksów z Fog, bez analizy pikseli lub średniej alpha. Podgląd bez mgły i ochrona aktywnych odkrywców pozostają. Brak nowego suwaka krycia.

Nie ma zmiany struktury formatów: mapa8, preset3, biblioteka grafiki2, źródła i kadry nadal przenośne. Zarezerwowane ID są zapisywane już istniejącymi polami; dawny namalowany neutralny nie jest automatycznie konwertowany na puste pole. Bez migracji, odtwarzania Library lub podnoszenia limitów 0.5.3. Zachowana ochrona Domyślnego, plików i gestów, WPF poza globalnym WS_EX_COMPOSITED oraz semantyka usuniętych wariantów. Backlog presetów/gwiazdki/zamykania pozostaje odłożony.

Porządki dotyczą wyłącznie rozpoznanych, odtwarzalnych i zakończonych przebiegów wewnątrz tests/_work. Zachowujemy wszystkie źródła, runnery, wymagane wejścia/oczekiwania, dokumentację, małe logi i niejednoznaczne materiały. Nie podążamy przez reparse point i nie usuwamy plików czynnego procesu. Dane bieżących testów można odtworzyć jednym Case, bez pełnej kampanii; sprzątanie nie uzasadnia jej uruchomienia. Raport podaje rzeczywiste rozmiary, wykonane metody/próby EXE i ograniczenie oceny płynności ze zrzutów.


## 35. Przyrost 0.6.0 — rysik, ciemność i światło

Poniższe reguły zastępują wcześniejsze wzmianki o odkładaniu światła/ciemności i skrócie ponawiania. Bez zakładek, skażenia, dowolnych warstw lub pozostałych funkcji backlogu. Wszystkie funkcje/audyty nadal kończymy przed oznaczeniem1.0.0; samo1.0.0 zmienia tylko oznaczenia.

### Odbiór 0.5.4
Ctrl+Z = Undo, Ctrl+Y = Redo; Ctrl+Shift+Z jest konsumowane bez operacji przez główne okno, lokalną pulę i filtr klawiatury okien WinForms. Istniejący handler WPF rozpoznaje dokładne modyfikatory. Nie zmieniamy edytora opisu ani globalnej kompozycji. Krzyż wariantu rysowany z osią w połowie rzeczywistego prostokąta klienta, z antyaliasingiem. Mozaika zachowuje dwa rzędy, rozmiary i pojemność12; przypisuje pozycje modulo ich liczba, następnie stabilnie tasuje własnym generatorem hasha. Liczebności różnią się najwyżej o1; powtórzone grafiki są odrębnymi pozycjami. Brak obrysów, generator malowania nie jest używany.

Podgląd tła zawsze liczy cover ze stosunku wymiarów właściwego viewportu. Prostokąt prezentacji zależy od tego samego viewportu, niezależnie od zaokrąglonego bufora160/310. Zmiana dokładności nie zmienia kadru; zachowano cache i łączenie aktualizacji. Pasek terenu dzieli Dodaj teren / Biblioteka grafik; drugi otwiera istniejący ciemny selektor w trybie zarządzania bez przypisania, również w chronionym Domyślnym.

### Rysunki i wejście
Trzeci rząd przybornika: Rysik, Gumka, Ciemność, Wiadro ciemności. Minimalna wysokość okna748 zamiast720 zachowuje miejsce na dodatkowy rząd; szerokość treści nie jest zmniejszona. Kontekst Rysik/Gumka zastępuje nieprzydatne kontrolki odcisku ustawieniem grubości/średnicy i kolorów. Obrys rysika/gumki pod kursorem na płótnie pokazuje faktyczną średnicę przy obecnym zoomie; ustawienie samo nie zmienia mapy.

InkStroke: stabilne ID, kolor RGB, grubość świata0,5–40 (3 domyślnie), lista skończonych punktów świata. LPM rysuje polilinię z okrągłymi łączeniami/końcami, także poza siatką; pojedynczy punkt daje kropkę. Pan/zoom dotyczą geometrii świata. Nie jest przypisana do heksa ani statycznego tła; resize/orientacja nie przepisuje kresek do heksów. Przerwanie capture kończy gest bez łącznika przez nieznaną ścieżkę; wyjście z płótna przerywa fragment, powrót zaczyna nowy fragment w tym samym geście.

Gumka: średnica1–160 (28 domyślnie), usuwa geometryczne części segmentów w kapsule między próbkami, uwzględniając połowę grubości kreski. Pozostałe polilinie są jedynym autorytatywnym rysunkiem; brak bitmapy świata/masek kolorem tła. Pierwszy fragment zachowuje ID, kolejne mają nowe ID utrwalone w transakcji. Undo/Redo odtwarza dokładne listy przed/po. PPM czyści całość jednym wpisem bez pytania; pusta warstwa bez wpisu. Stare/niezmienione fragmenty są współdzielone, obwiednie buforowane i odrzucane przy dopisywaniu. Rysujemy fragmenty przecinające clip.

Limity:5000 fragmentów,200000 punktów dokumentu,10000 punktów fragmentu, współrzędne do±10000000, grubość0,5–40. Do2 mln różnych zachowanych punktów w historii rysika; nowy gest przekraczający budżet jest w całości odrzucony z komunikatem statusu (zapis/świadome otwarcie zeruje historię). To dodatkowy budżet geometrii, bez zmiany dotychczasowych limitów obrazów/mapy. Globalny stos nadal najwyżej300. Zatwierdzony gest jeden wpis; anulowanie/błąd nie zmienia stosu.

PPM Rysika: osobny kolor, kółko18 logicznych px o stałym rozmiarze ekranowym, kontrastowy brzeg, smuga4px do1000ms, maksymalnie128 próbek. Próbki mają czas monotoniczny; timer33ms działa tylko przy aktywnym wskaźniku/niewygasłej smudze i invaliduje jej obszar płótna. Po puszczeniu smuga wygasa, bez dirty/historii/zapisu/Fit. Kółko zoomuje, środkowy przesuwa widok. PPM nie otwiera menu płótna. Dezaktywacja/utrata capture kończy gest.

### Ciemność i światło
CellData.Darkness jest bazowym stanem użytkownika, DarkFill zapamiętanym wariantem. DarkPalette dokumentu1–32 pozycji ze wspólnego edytora AppearancePoolDialog, domyślnie #000000. Te same źródła/kadry/deduplikacja i lokalna historia100. PPM przycisków otwiera Wygląd ciemności. Aktualizacja istniejących bazowo przyciemnionych pól jest jawna, domyślnie wyłączona; zachowanie rozmieszczenia domyślnie włączone. Usunięta pozycja zachowuje historyczne migawki; brak automatycznego odtwarzania puli.

Gesty dziedziczą logikę mgły: nakładanie/usuwanie z pierwszego pola, wspólny kształt/rozmiar, brak wielokrotnego przełączenia odwiedzonego heksa. Wiadro zamraża stan początkowy i używa spójności sześciu sąsiadów, TerrainId + zastosowanej wersji VariantId + bazowego Darkness; nie używa aktualnego oświetlenia, ikon, pikseli ani ID losowanego wariantu. Wynik losowania utrwalony i dokładnie ponawiany. Nowa mapa nie ma bazowej ciemności. Alpha grafiki zachowana wizualnie bez zwalniania logicznej maski.

MapObject i ObjectTemplate mają LightEnabled (domyślnie false) i LightRadius0–20 (domyślnie1). Wzorzec ustala początkowe wartości nowych instancji, aktualizacja grafiki nie nadpisuje ich ustawień. Instancja ma bieżące pola w prawym panelu niezależne od stanu i odkrywania mgły. ObjectGroup przechowuje opcjonalne LightEnabled/LightRadius; Indywidualnie odsłania zachowaną bazę, źródła są na członkach. Odłączanie/rozwiązywanie obejmuje siedem kategorii, w tym światło/promień; Keep zapisuje wynik, Restore odsłania bazę, pozycje i Fog pozostają zgodne z dotychczasową transakcją.

LightGeometry wyznacza jeden heks rozszerzonej siatki pod środkiem źródła i sumę zasięgów według metryki axial. Promień0 to ten heks,1 pierwszy pierścień; iteracja ograniczona do istniejących komórek. Poza mapą źródło może sięgać do wnętrza, lecz nie tworzy nowych pól. Światło niezależne od strony, Fog, rozmiaru grafiki i flagi Obiekty. Efektywna ciemność = Darkness i brak w wyliczonej sumie. Nie kasujemy bazy, nie zapisujemy cache jako danych i nie wracamy do starej kopii mapy po ruchu. Ręczne przemalowanie/usunięcie bazy podczas oświetlenia pozostaje; kilka źródeł sumuje się. Światło nie odkrywa Fog, Fog nie włącza światła.

Cache unieważniany przy zmianie pozycji, właściwości/grup, liczby instancji, geometrii, Undo/Redo i odczycie; brak timera światła lub kroków historii wyniku. Ruch zachowuje istniejący wpis i delty trwałego odkrywania Fog; Undo nie zasłania wcześniejszych odkryć.

### Maski, widok i kadr
Kolejność renderowania/Widoku: Tło → Tereny → Ikony → Obiekty → Ciemność → Mgła → Rysik. Dekoracje obiektów podlegają clippingowi sumy aktywnych masek, a rysunki/wskaźnik są nad nią i pod UI. Geometryczna suma to predykat Fog albo efektywna Darkness dla każdego idealnego heksa, sumowany w istniejącym clippingu prostokąta bez podwójnego naliczania. Alpha grafik nie uczestniczy w tej decyzji. Szczegóły heksa blokowane przy aktywnej masce; lista i właściwości obiektów maskowane przy widocznej powierzchni<=50%, całkowicie ukrytych nie trafia zwykły hit-test. Maskowana grupa nie ujawnia właściwości. Brak wycieku nazw/parametrów światła w nowych kolumnach.

Lista: Światło opisuje efektywny stan i promień (lub ???), Oświetlenie brak efektywnej ciemności / część / ciemność z geometrycznym procentem ciemnej powierzchni. Pole nigdy nieprzyciemnione jest oświetlone bez wymagania lampy. Procenty Fog/Ciemności opisują rzeczywiste maski, ich podgląd wyłącza tylko odpowiednie maskowanie danych. Osobne flagi Ciemność i Mgła pozwalają na cztery kombinacje. Ukrycie Rysika ukrywa także wskaźnik. Flagi nie zmieniają modelu/dirty/historii i resetują się po udanym Nowa/Otwórz. Ochrona ukrytej warstwy pyta przed gestem, pokazuje po zgodzie i wymaga ponowienia.

Dopasuj mapę bez zmian. Dopasuj wszystko sumuje obwiednię siatki z efektywnymi prostokątami widocznych Obiektów oraz pozostałymi fragmentami widocznego Rysika (z grubością). Nie obejmuje ukrytych warstw, całkiem wymazanych fragmentów, wskaźnika ani statycznego tła. Nie uruchamia się po samym przełączeniu flag. Nadal pomija prawą nakładkę i po otwarciu dopasowuje samą mapę.

### Zapis i próby
Mapa9 wymagana dla Ink, DarkPalette/Darkness/DarkFill oraz ustawień świateł instancji/grup. Jawne pola, skończone wartości, limity i referencje walidowane przed podmianą dokumentu. Osadzone źródła ciemności deduplikowane z terenem/mgłą/tłem; tylko potrzebne zasoby i istniejące palety. Nie zapisujemy wskaźnika ani autorytatywnego cache światła/flag widoku. Bez konwerterów lub kasowania map8. Presety3, grafiki2, ikony2 i wzorce obiektów1 bez zmiany numerów; brakujące nowe ustawienia starego wzorca mają wyłączone światło i promień1, bez masowego przepisywania plików.

Testy wyłącznie celowane, jawny pojedynczy Case Run-Patch060Tests; wyniki i niewykonane próby opisuje raport. Bez Run-AllTests, DPI, audytu WPF, pełnej przenośności lub wydajności dużych map. Zachowane źródła dawnych prób. Zakładki, światło kierunkowe/ściany/ponowne Fog, inne warstwy i reszta backlogu nie są implementowane w0.6.0.


## 36. Przyrost 0.6.1 — pole widzenia, narzędzia i biblioteka teł

Ta sekcja zastępuje sprzeczne reguły0.6.0. Nazwy użytkowe: Ograniczenie widoczności / Wiadro ograniczenia widoczności, Pole widzenia, Promień widzenia i kolumna Widoczność (Widoczny / Częściowo widoczny / Poza polem widzenia). Wewnętrzne Light/Darkness i geometria masek bez kosmetycznego przemianowywania schematu. Fog pozostaje trwałą, niezależną mgłą wojny.

Widok Obiekty wyłączony pomija źródła pola widzenia, oprócz rysowania/hit-testu obiektów. Wraca aktualna baza maski; ponowne włączenie używa bieżących efektywnych ustawień członków/grup. Flaga nie zmienia masek, danych, dirty ani historii. Nie zasłania odkrytego Fog. Wyłączenie Ograniczenia widoczności pomija jego renderowanie/maskowanie danych; Fog nadal działa niezależnie. Geometryczna suma masek i próg50% bez zmian. Alpha nie ujawnia danych logicznie. Ręczne usunięcie/przemalowanie bazy w odsłoniętym obszarze pozostaje po odejściu źródła, bez przywracania starego snapshotu.

Grupy: nullable LightEnabled/LightRadius zachowują ustawienia indywidualne. Źródło jest na każdym efektywnie uprawnionym członku, nie na środku grupy; dowolny stan może mieć pole widzenia. Cache unieważniany po zakończeniu transakcji i przy ruchu/odczycie/historii. Zgłoszenia zaniku zasięgów po grupowaniu poza mapą nie odtworzono w celowanej próbie; użytkownik zgodził się odłożyć dalszą diagnozę po próbie15×10PointyTop z mieszaną maską. Nie nazywać tego naprawą o udowodnionej przyczynie.

### Rozmiar, uchwyty i wskaźnik

Rysik/Gumka współdzielą ustawienie0,5–200 logicznych px, domyślnie5. Na początku gestu światowa grubość/średnica = wartość × DPI/96 ÷ zoom. Gest utrwala grubość świata; stare kreski później skalują się normalnie, nowy gest odzyskuje ustawiony rozmiar ekranowy. Zoom/MMB/Fit kończą bieżący fragment przed zmianą kamery. Obrys odpowiada rozmiarowi narzędzia. Walidacja dodatnich skończonych grubości świata do2 mld uwzględnia zoom min0,000001 i DPI do960;200 ogranicza ustawienie ekranowe, nie zapis świata. Współrzędne/punkty/fragmenty i budżet historii nie są zwiększane.

Małe poziome uchwyty: wspólny rozmiar pędzla/mgły/ograniczenia —8px na1; rozmiar rysika/gumki —4px na0,5. MouseDown bez ruchu nic nie zmienia; pozycja względem początku gestu, bez czasu/przyspieszania. Zachowane wpisywanie, limity i bezpieczne zakończenie capture.

PPM Rysika: jednokolorowy dysk bez obwódki, średnica18×DPI/96+2px (20 przy DPI96, dotychczasowa zewnętrzna obwiednia). Kometa zwęża się i wygasa przez750ms, do128 próbek. Żywe kliknięcia mogą łączyć się; wygaśnięcie, wyjście z narzędzia/płótna, ukrycie warstwy i utrata capture/fokusu czyszczą kontekst. Kursor ukryty jedynie w oknie płótna podczas PPM, bez globalnego licznika Cursor.Hide/Show; wszystkie zakończenia przywracają go. Timer33ms tylko przy aktywności. Brak dokumentu/dirty/historii/zapisu/Fit.

### Biblioteka teł i kadr

Tło ma dostęp Z pliku / Z biblioteki / Usuń tło. Nowy/zmieniony wynik po Zatwierdź daje decyzję: nowe tło z nazwą, jawne nadpisanie wybranego celu, tylko mapa, powrót. Nowy import domyślnie proponuje nowe; niezmieniona akceptacja nie mnoży wpisów. Sam wybór/suwaki niczego nie zapisują. Błąd pliku nie stosuje połowicznie mapy i pozwala ponowić albo świadomie wybrać tylko mapę. Usunięcie tła z mapy nie usuwa biblioteki.

`Library/Backgrounds/background-Nazwa.json` format1: stabilne ID, nazwa, kolejność, SourceId i wszystkie parametry Left/Top/Width/Height/Opacity/Saturation/Blur. Źródła współdzielone w Sources/source-SHA256.json istniejącym mechanizmem niezmiennej treści. Brak bitmapy konkretnego okna i ścieżki oryginału. Wybór odtwarza WSZYSTKIE suwaki/kadr, pełne źródło nadal pozwala przekadrować. Cover używa aktualnego płótna. MMB przesuwa cały prostokąt bez zmiany wymiarów, ogranicza do obrazu i kończy po utracie capture; LPM nadal tworzy prostokąt i obsługuje uchwyty.

Ciemny selektor: wybór, rename, edytuj/zastąp i potwierdzane usuwanie. LibraryFiles ze wspólną historią300, bajtami, ścieżkami i konfliktami; bez Kosza. Operacja biblioteczna bez zmiany mapy nie dodaje dirty. Zapis połączony z mapą to jeden krok, bez live-powiązania; mapa ma migawkę źródła/parametrów. Niezmienne źródła pozostają dostępne dla sesyjnej historii, bez automatycznego sprzątania.

Budżety biblioteki teł:128 aktywnych definicji, metadane do1MiB,64 źródła i192MiB skompresowanej treści całego magazynu (także nieaktywnej). Źródło32MiB/4096×4096; JSON źródła uwzględnia base64 i narzut. Katalog zachowuje lekkie referencje; wybór przypina potrzebne bajty, bez rozkodowania całej biblioteki naraz w RAM. Mapa nadal96MiB źródeł/256MiB pliku,64 źródła; cache/pozostałe limity bez zwiększania. Tła deduplikują źródła między wpisami i w dokumencie z innymi użyciami. Brak skanowania folderów wejściowych.

### UI, zapis i granice

Przybornik3×4: Kursor | Rączka | Rysik | Gumka; Pędzel | Wiadro | Zaznaczenie prostokątne | Lasso; Mgła | Wiadro mgły | Ograniczenie widoczności | Wiadro ograniczenia widoczności. Dwie odróżnialne ikony ograniczenia. Biblioteka grafik domyślnie4kolumny w granicach ekranu. Lista obiektów szersza, kolumny o rozsądnych minimach, ellipsis/bezpieczny tooltip nazw i awaryjny scrollbar.

Usuwanie instancji jest ostatnią akcją; grupa ma u dołu ramkę/kolor, potem usuwanie. Jawne AutoSize dla właściwych indeksów wierszy i GrowAndShrink zapobiegają zachowaniu rozciągniętego przycisku. Pomiar natywnego pokazania panelu ujawnił koszt~140–150ms; nie obiecujemy usunięcia pauzy ani płynności ze zrzutów. Zachowana izolacja kompozycji WinForms od WPF, bez nowego globalnego WS_EX_COMPOSITED lub timera maskującego.

Mozaika rysuje siatkę z zapasem poza krawędzie przycisku, bez pustych ząbków/obrysów. Rozmiar miniheksów i limit12 reprezentantów zachowane. Stabilne możliwie równe przypisania niezależnych pozycji, bez zużywania Random mapy; częściowe heksy przy krawędzi nie są nowymi danymi dokumentu.

Mapa9, preset3, grafika2, ikona2 i wzorzec obiektu1 pozostają. Istniejące pola grubości świata/światła/parametrów tła wystarczają; biblioteka teł ma odrębny format1. Brak migracji/konwerterów i kasowania dawnych plików. Przenośność do czystej kopii nadal świadomie odłożona.

[Kolejka importu z folderów](backlog-import-z-folderow.md) jest WYŁĄCZNIE szczegółowym backlogiem z otwartymi decyzjami: lokalizacja wejść, pomijanie, duplikaty, resume, usuwanie i granice historii. Nie implementujemy jej w0.6.1. Pozostałe granice1.0.0/backlogu bez rozszerzenia.


## 37. Przyrost 0.6.2 — powierzchnia gumki, kometa i lokalne UI

Poniższe reguły zastępują cięcie osi rysunku i ułamkowe ustawienie ekranowe z0.6.1. Nie zmieniamy świata zapisanych szerokości ani semantyki masek/grup. Dawny błąd źródeł grup jest obecnie nieodtwarzalny, bez ustalonej przyczyny i bez dalszej diagnozy w tej wersji.

### Gumka i zapis

Klik odejmuje koło o średnicy ustawienia; drag odejmuje sumę kół po ciągłych odcinkach między próbkami. Dotyczy wszystkich nakładających się rysunków i tylko ich powierzchni w tym obszarze, bez powiększania promienia o pół grubości kreski. Pełna kreska/dot ma początkowo środek i grubość; dopiero wymazywanie tworzy zamkniętą powierzchnię wektorową z otworami i ewentualnie rozłącznymi wyspami. Boolean WPF Geometry.Combine wykorzystuje istniejącą zależność aplikacji, nie tworzy ani nie odtwarza edytora opisu. Kontury są rysowane GDI+ z antyaliasingiem; nie ma bitmapy świata ani malowania kolorem tła. Dokładność geometryczna ograniczona tolerancją co najmniej0,0005 jednostki, zależną od grubości /65536; piksele krawędzi podlegają antyaliasingowi.

Mapa ma format10: InkStroke.Surface to kanoniczny opis zamkniętych konturów, autorytatywny gdy nie-null; Points pozostają dla nienaruszonej kreski. Pusty wynik usuwa powierzchnię. ID/kolor/grubość pozostają, wynik ma rzeczywistą obwiednię. Jeden gest zapisuje niezmienne wersje w jednym wpisie historii; Undo/Redo i odczyt nie powtarzają odejmowania. PPM Wyczyść wszystko nadal jeden krok/no-op na pustej warstwie. Preset3 i pozostałe formaty bez zmiany. Brak migracji dawnych map9 i kasowania plików.

Limity: nadal5000 powierzchni,10000 punktów kontrolnych jednej,200000 dokumentu,2mln współdzielonych punktów historii,300 wpisów. Dodatkowo2Mi znaków opisu pojedynczej powierzchni,16Mi dokumentu,64Mi zachowanych powierzchni historii (UTF-16, do2bajty/znak, poza kosztem geometrii). Walidacja zamkniętych konturów, obsługiwanych segmentów, skończonych liczb i granic; przekroczenie odrzuca cały gest. Nie zwiększa się limitów źródeł/obrazów/map.

Wspólne ustawienie Rysik/Gumka: całkowite1–200, domyślnie5, krok1 i uchwyt8logicznych px/1. Rozmiar na ekranie przelicza się na świat z zoomu/DPI raz na gest; zapis float pozostaje ułamkowy i dopuszcza dotychczasowy bezpieczny zakres świata. Obrys odpowiada średnicy. Stare rysunki skalują się z mapą.

### Kometa

750ms i128próbek pozostają. Kolejne próbki wyznaczają ciągłe segmenty o interpolowanej szerokości/alpha; szerokość spada według potęgi2,3 pozostałego życia. Pokrycie łączymy maksimum, bez wielokrotnego SourceOver na łączeniach i bez osobnych dysków próbek. Kafelkowy bufor256×256ARGB i tablica pokrycia zajmują około512KiB łącznie, używane ponownie i zwalniane przy zamknięciu. Głowa20px przy DPI96 bez obwódki, osobny kolor, lokalnie ukrywany/przywracany kursor, łączenie żywych kliknięć i brak starego łącznika. Timer33ms tylko podczas aktywności/wygasania, bez historii/dirty/zapisu/Fit. Syntetyczne obrazy potwierdzają ciągłość i brak pików alpha; nie zastępują wizualnej próby ciągłego PPM.

### Ograniczona poprawka panelu i resize

W zamkniętym panelu wybór i rozpoczęcie ruchu nie wywołują synchronicznie pełnego UpdateUI/Show. Szczegóły są ujawniane po kliknięciu/końcu gestu; panel już otwarty i Rączka zachowują dotychczasową semantykę. Nie gubimy przemieszczenia, jeden ruch to jeden wpis, powtórny klik nadal odznacza. Izolacja ElementHost/WPF i kompozycja bez zmian. Pozostała atomowość natywnego Show/separatora wymaga odbioru, ewentualnie przyszłej przebudowy panelu; nie ma deklaracji naprawy na podstawie końcowego zrzutu. Header jitter nadal backlog.

Tło: jeden zdekodowany obraz źródła, cache wyniku dla najnowszego viewportu i parametrów. ResizeBegin używa bufora do320px; ResizeEnd odrzuca lekki wynik i przelicza dokładny do2048px. Ten sam renderer cover/centrowania, bez kolejki, zmiany źródła/ustawień/dirty i bez stałego pogorszenia jakości. Wymiana/dokument/Dispose zwalniają oba bufory. Filtry/mniejsze renderowanie nie zmieniają zaakceptowanej geometrii podglądu tła.

### UI i granice

Górna Biblioteka inicjalizuje standardowe brakujące katalogi i otwiera folder przez ProcessStartInfo UseShellExecute, bez cmd/konkatenacji argumentów, z komunikatem tylko przy błędzie. Ikony ograniczenia widoczności: konturowe oczy, wiadro z dodatkowym podkreśleniem/znakiem. Biblioteka grafik: kompaktowa szerokość czterech kafelków z marginesami/scrollbarem, ręczny resize i obszar roboczy ekranu. Mgła na liście domyślnie185px, bez elastycznego wypełniania; ellipsis/maskowanie pozostają. Dół grupy: ramka/kolor → Rozwiąż → Usuń. Tło: Z biblioteki → Z pliku → czerwone Usuń tło, bez zmiany znaczenia lub historii biblioteki.

[Przyszła przebudowa góry i lokalne ustawienia układu](backlog-ustawienia-lokalne.md): zapamiętywanie lokalnych okien/paneli/kolumn niezależnie od map, reset domyślnych i bezpieczny fallback monitora/DPI. Lewy panel: wygląd uchwytów, X/Y lub szerokość/wysokość i uchwyt drugiego wymiaru. Wszystko wyłącznie backlog; istniejąca [kolejka importu z folderów](backlog-import-z-folderow.md) zachowana, bez implementacji.


## 38. Przyrost0.6.3 — wydajność i gradienty

### Zamknięte zgłoszenia i małe próby

Źródła pola widzenia grup: użytkownik ponownie potwierdził działanie; zgłoszenie zamknięte i zdjęte z aktywnego odbioru. Nie ustalono historycznej przyczyny, nie powtarzamy diagnozy, wracamy dopiero po nowym zgłoszeniu. Indywidualne/grupowe źródła, reguła Obiekty OFF, trwały Fog i ręczna baza zachowane.

Panel: ocena odroczenia przez BeginInvoke wykazała, że nadal wykonałoby natywne Show na tym samym wątku UI przed kolejnym Move. Nie dodajemy tej blokady. Zachowujemy odroczenie0.6.2 do końca click/drag; atomowość separatora/nagłówka pozostaje przyszłą przebudową. Resize z tłem zaakceptowany, istniejący cache źródła i lekki/dokładny bufor pozostają bez przebudowy. Bez WPF/globalnej kompozycji/DoEvents/timerów maskujących.

### Gumka

Powierzchnie boolean nadal dokładnie odejmują koło/kapsułę. Geometria WPF była już cache'owana; regresję nowych kresek powodowały powtórne pełne walidacje i konwersje niezmiennych konturów GDI+ przy próbkach/Paint. Walidacja zapamiętuje zgodność tekstu powierzchni/szerokości i liczbę punktów. Native path ma LRU256wpisów/200000punktów, zwalniany przy wyparciu/dokumencie/Clear/Dispose. Pozostaje broadphase po obwiedniach. Brak destrukcyjnego uproszczenia, zmiany tolerancji, limitów lub bitmapy świata. Długi boolean wciąż ma własny koszt; nie obiecujemy stałego FPS. Pomiary i identyczność obrazu są w raporcie.

### Wspólny model i edytor

GradientDefinition: uporządkowane GradientStop(Position,Color), Angle0–360.2–16punktów, skrajne dokładnie0/1, minimalny odstęp0,01 (tolerancja numeryczna1e-9), skończone wartości i HEX#RRGGBB. Interpolacja liniowa RGB bez alpha/gamma-korekcji. Wszystkie zastosowania korzystają z tego samego modelu; migawki głęboko kopiowane przy edycji puli/pickera. Definicje stosowane w kresce i śladzie są traktowane jako niezmienne; nie mają live-powiązania z ustawieniami narzędzia.

Jednolity picker: zsynchronizowane HEX/RGB0–255/HSV i poprzedni/nowy kolor, niepełny HEX nie staje się poprawnym wynikiem. PaintPicker w dozwolonych kontekstach ma Jednolity/Gradient, pasek klik/dodaj, zaznacz/drag, usuwanie wnętrza, Tęcza i podgląd poprzedni/nowy. Kierunek tylko dla heksa. Brak timera statycznego gradientu. Stany obiektów i kolory ramek pozostają wyłącznie jednolite. Alpha grafik PNG jest niezależna, bez zmian.

### Cykl rysika i wskaźnika

Długość cyklu300logicznych pikseli drogi, nie czasu.80% cyklu to pełna paleta od0do1,20% to jawny liniowy powrót z ostatniego do pierwszego koloru; ostatni stop nie jest zmieniany. Tęcza ma zgodne końce, więc ten odcinek jest kolorem wspólnym. Postój nie animuje koloru.

Nowa kreska: utrwalona definicja gradientu, CycleWorld=300×DPI/96/zoom z początku gestu, punkty świata wraz z utrwaloną odległością Distance od początku. Faza jest odległość/CycleWorld. Nowe punkty nie przeskalowują wcześniejszego przebiegu; po zoomie kolory pozostają związane ze światem. Rzadkie próbki interpolują drogę i kolor, kropka ma początek palety. Przy wymazywaniu zachowujemy oryginalną drogę i tylko odejmujemy Surface; nie odcinamy punktów potrzebnych do koloru. Pozostałe boki nie dostają nowej fazy, Undo/Redo/odczyt nie losują i nie przesuwają przebiegu. W miejscu nakładania części tej samej kreski kolor wyznacza najbliższy odcinek oryginalnej drogi; jest to deterministyczny wynik, nie edycja węzłów.

Renderer kolorów używa32kafli256×256 z buforem ARGB i odległościami (~24MiB), LRU i skalą rastra dobraną do zoomu. Aktywny trace dopisuje tylko nowe segmenty do obecnych kafli; po gumce współdzieli ten sam trace. Kontur nadal rysuje GDI+; kolor jest pochodnym cache. Mirroring brzegów kafli zapobiega szwom przy niecałkowitym zoomie. Cache nie jest serializowany i nie zajmuje bitmapy świata.

Wskaźnik: próbka zachowuje fazę i niezmienny sampler palety. Szerokość/alpha i max pokrycia komety jak0.6.2; kolor interpolowany po drodze między próbkami, bez nakładania dysków.750ms wygasza alpha, nie hue. Faza głowy niezależna od wygasłej listy próbek: trzymanie stojącej głowy nie resetuje barwy zegarem. Żywe kolejne kliknięcia zachowują fazę; całkowite wygaśnięcie/zmiana kontekstu resetują. Bez historii/dirty/zapisu/Fit, ten sam rozmiar i przywracanie kursora.

### Gradient heksa i historia

Gradient jest jednym FillVariant obok koloru/grafiki, z własnym stabilnym ID. Każdy heks otrzymuje pełny przebieg. Kąt w przestrzeni płótna:0° lewo→prawo,90° góra→dół; przełączenie Pointy/Flat nie obraca palety. Projekcja faktycznych wierzchołków wyznacza pełny zakres gradientu, maska przycina go do heksa. Mozaika, miniatury i buforowany kontrast nazwy korzystają z wyniku. Nie ma gradientu regionu lub mapy.

CellData ma własną migawkę Gradient. Historyczna wersja terenu nadal wyznacza region, losowanie wybiera pozycję puli, nie pojedynczy stop. Jawna aktualizacja z zachowaniem rozmieszczenia mapuje stabilne ID; brak checkboxa nie zmienia dawnych pól. Usunięte warianty zachowują historyczne zastosowane dane. Lokalna historia100operacji kopiuje gradienty; jedna zaakceptowana edycja staje się jedną główną transakcją. Mgła/ograniczenie używają tego samego edytora i wypełnienia, a ich logiczne maskowanie nie zależy od koloru/jasności. Grafik alpha nie zmieniono.

### Format i budżety

Mapa11 i preset4 wymagają jawnych pól Gradient (również null), a kreska także CycleWorld i Distance punktów. Oryginalne punkty gradientowej kreski pozostają po gumce, aby odtworzyć kolory. Walidacja palety, porządku, stopów, kąta, odległości zgodnej z geometrią i skończonej długości cyklu odbywa się przed podmianą dokumentu. Grubości świata nadal do2mld, CycleWorld do3mld, zapisana droga do300mld jednostek, przy istniejących limitach punktów. Gradientowych stopów do100000 dokumentu i zachowanych kresek historii,50000 presetów,16 jednej definicji. Dotychczasowe limity źródeł, mapy/presetu, konturów i historii nie podniesione; nowe cache ograniczone jak wyżej. Brak migracji, zgadywania dawnych danych lub kasowania plików. Biblioteczne grafiki2 i pozostałe formaty bez zmiany.

### Lokalne UI i backlog

Grafiki terenów: stały spacing120×114px z obecnym kafelkiem88×72, domyślny viewport4kolumny + marginesy/scrollbar; resize daje zmienną liczbę kolumn bez rozciągania odstępów. Lista obiektów startuje od sumy kolumn i obramowania/scrollbarów, ograniczona ekranem. Mgła nie jest wypełniaczem. Natywny resztkowy nagłówek ma ciemne tło także po poszerzeniu. Usuń tło: disabled tekst i ramka szare, aktywne czerwone; znaczenie bez zmiany. Oczy, akcje grupy i geometria mozaiki zachowane.

[Merge heksów](backlog-merge-heksow.md) to pomysł bez zatwierdzonego zakresu; przy jego omawianiu można rozważyć wspólny gradient połączonego obszaru. Nie implementowane teraz. Lokalne ustawienia/góra, panele, folderowa kolejka importu, zakładki i UX presetów pozostają osobnymi backlogami.


## 39. Poprawki odbiorcze 0.6.4

Ta sekcja zastępuje w sekcji 38 wybór koloru kreski według najbliższego odcinka i dawny raster kafli per kreska. Cykl, Tęcza, faza od drogi, kąty heksów, logiczne maski i alpha grafik pozostają bez zmian.

### Rysik: wydajność i kolejność

Późniejszy fragment jednego gestu przykrywa wcześniejszy. Kolejność wynika wyłącznie z zapisanej listy Points/Distance; nie wymaga nowego stanu pliku. Natywny liniowy brush RGB powtarza zapisany cykl 80/20. Kolorowe korpusy malowane są kolejno, z okrągłymi zewnętrznymi łączeniami i końcami, bez stemplowania pełnych kolorowych dysków każdej próbki. Końcowa geometria/surface dostarcza jedną krawędź AA. Po gumce oryginalna droga kolorów pozostaje, a odejmowany jest cały otwór, łącznie z ukrytymi wcześniejszymi częściami tej samej kreski.

Render kolorów odrzuca segmenty poza widocznym kaflem przed utworzeniem brush/pen. Pracuje w dokładnej skali urządzenia, bez zaniżania rozdzielczości po zoomie. Jeden scratch 256×256 jest ponownie używany; brak LRU kafli per kreska i per-pixel arbitrażu odległości. Cache ukończonej warstwy dotyczy bieżącego viewportu/kamery i niezmiennych instancji kresek; aktywna kreska osobno. Limit 5,8 mln pikseli, z buforem roboczym poniżej dawnego 24 MiB rastra. Większy widok rysowany bez tego cache; nie obniżamy jakości. Pusta warstwa nie alokuje cache. Wyparcie, zmiana dokumentu/Clear/Dispose zwalniają obrazy. Częściowa invalidacja i podgląd gumki nie przebudowują ukończonych rysunków.

Walidacja całej warstwy na początku/końcu gestu i odczycie; podczas dopisywania sprawdzana aktywna kreska oraz łączny limit. Niezmienne stare drogi nie są ponownie walidowane przy każdej próbce. Wskaźnik zachowuje max pokrycia, 750 ms i niezależną fazę barw; po zgaśnięciu smugi stojąca głowa nie wymaga dalszego timera, następny ruch wznowi wygaszanie. Nie składa się półprzezroczystej komety jak nieprzezroczystego rysika.

### Dokładna gumka

Gest przechowuje wszystkie kapsuły koła/pasa z próbek (maksymalnie 10000). Nie pomija zakrętów. Podgląd wyklucza ich niezerową sumę geometryczną z rysowania warstwy; nie maluje tłem i nie zmienia innych warstw. Na koniec jeden boolean Exclude na każdą przeciętą kreskę, jedna serializacja/pełna walidacja wyniku i jedna główna operacja Undo/Redo. Nie zapisuje się pośrednich konturów po każdej próbce. Ograniczenia punktów/konturów/historii pozostają; błąd odrzuca całość. Różnica podglądowego klipu i dokładnego wyniku ograniczona do antyaliasingu około jednego piksela. Fit i zapis używają końcowej rzeczywistej pozostałości.

### Obserwacje i lokalne UI

Porównane gęste i rzadkie okręgi zachowują tę samą sylwetkę dla jednolitego/gradientu. Usunięto przycięcie piksela AA na obwiedni gradientu (floor/ceil i margines urządzenia). Rzadki wielokątny przebieg nie staje się automatycznie krzywą. Brak globalnego wygładzania narożników.

RGB to zwarta pionowa grupa R/G/B, zsynchronizowana z HEX/HSV. W pickerze narzędzia dwa wzajemnie wykluczające przełączniki Jednolity/Gradient. W edytorze wariantu pozostaje Kolor/Gradient/Grafika. Losuj między Tęcza i Usuń punkt losuje RGB istniejących punktów, zachowuje liczbę/pozycje/kąt. Generator lokalny pickera, niezależny od losowania heksów. Wynik jest roboczy, nie losuje przy Paint/OK/odczycie; Anuluj/no-op i historia nadal działają. Bez alpha zwykłych kolorów i bez nowych presetów/bibliotek gradientów.

Pole rozmiaru zatwierdza się przed utworzeniem nowego gestu: canvas.Focus poprzedza ustawienie gestureButton. Zatwierdzenie liczby przy utracie fokusu nie kończy świeżego drag.

Biblioteka grafik nie tworzy ponownie pełnych wyników 1024×1024 dla małych miniatur. Podgląd 88×72 pochodzi bezpośrednio ze źródła/kadru, LRU 32 małych bitmap (około 0,78 MiB), bez pełnych źródeł. Identyfikator zawiera źródło i oba kadry; zmiana grafiki wybiera nową miniaturę, rename zachowuje wynik. Zwalnianie przy wyparciu/Dispose aplikacji. Cold/warm i wpływ rysunków opisuje raport; bez nowego indeksowania, workerów lub przebudowy układu.

### Formaty i zamknięte zakresy

Map 11 / preset 4 pozostają. Nie zmieniają się autorytatywne Gradient/Points/Distance/CycleWorld/Surface; zmiana składania wynika z istniejącej kolejności. Cache i robocze kapsuły nie są zapisem. Bez migracji, kasowania lub regenerowania starych bibliotek. Wszystkie dotychczasowe budżety źródeł, geometrii i 300 historii pozostają. Zachowane odroczenie panelu, resize tła, zamknięte zgłoszenie grup i wszystkie backlogi; żaden nie został zaimplementowany.

## 40. Wersja 0.7.0 — responsywność, jakość sesji i start

### Dokładne zakończenie gumki

Po gestach nadal odejmowana jest suma wszystkich kapsuł, bez usuwania zakrętów lub upraszczania danych. Kapsuły odrzucane są obwiednią osobno dla każdej kreski. Nie zmieniamy precyzji boolean ani zapisanych faz/kolorów. Przygotowanie wyniku na jednym workerze MTA z odłączoną migawką modelu; tylko zamrożone Freezables i stringi przekraczają wątki. Worker tworzy własne geometrie/ścieżki, wykonuje Exclude, serializację i walidację. UI kontroluje referencję dokumentu/listy oraz rewizję. Stosuje cały wynik jako jedną historię albo odrzuca całość. Nie ma kolejki operacji ani workera na próbkę.

Widoczny stan Przetwarzanie… z Anuluj wymazywanie. Konfliktujące kontrolki są disabled; skróty i bezpośrednie ścieżki zapisu/historii/zmiany dokumentu odmawiają z komunikatem. Zamknięcie anuluje; spóźniony wynik nie trafia do innej mapy. Anulowanie sprawdzane między kreskami, pojedynczy natywny boolean nie jest przerywany w połowie. Budżety geometrii/historii bez zwiększania. UI używa przygotowanej serializacji Ink do dirty, bez ponownego pełnego sprawdzania mapy na zastosowaniu.

### Kamera i grube łączenia

Pan mapy o całkowite piksele przesuwa ograniczony cache viewportu i dokładnie dorysowuje tylko nowe pasy. Przesuwanie pamięci zachowuje alpha. Zoom podczas interakcji przekształca poprzedni cache, dorysowuje odsłonięte obszary; po zakończeniu pełny dokładny render. Prostokąt PointF nie przeskakuje przez zaokrąglenie. Timer120ms wykrywa koniec serii koła, nie jest stałym odrysowywaniem aplikacji. Brak kolejki kamer, bitmapy świata i obniżania trwałej rozdzielczości. Cache nadal≤5,8mln pikseli +scratch256, poniżej dawnego24MiB. Native GDI paths mają dotychczasowe ograniczenia.

Gruby gradient: tylko odkryty zewnętrzny sektor round-join zamiast pełnego jednolitego dysku próbki. Pole koloru zachodzi1,5piksela na sąsiedni korpus, właściwa wektorowa maska bez zmiany. Późniejsza część nadal wygrywa na przecięciu. Cykl300px/80–20, preset Tęcza, droga i eraser Surface zachowane.

### Wysoka / Niska jakość

Wyłącznie sesyjny stan widoku, bez plików, dirty i Undo. High przy starcie i po skutecznym Nowa/Otwórz; Anuluj/błąd nie resetuje. Low pomija statyczne tło bez zmiany jego flagi, zastępuje grafiki i gradienty heksów/mozaiki średnim kolorem oraz gradienty rysika/wskaźnika pierwszym kolorem. Zachowuje zapis pełnej definicji i drogi nowej kreski; powrót do High odtwarza przebieg. Nie ukrywa ikon/obiektów/opisów, nie zmienia geometrii, logicznych masek lub kolejności. Okna edycji i biblioteki pokazują pełne dane.

Kolor z64×64deterministycznych środków próbek wewnątrz właściwego heksa. Grafika z właściwym kadrem/transformacją/orientacją, RGB ważone alpha, alpha to średnie pokrycie wnętrza; zero alpha pozostaje przezroczyste. Gradient próbkowany przestrzennie z jego kierunkiem/projekcją heksa. Cache≤256samych kolorów; klucz treści zastosowanej grafiki/gradientu+orientacja, nie TerrainId ani aktualna biblioteka. Źródła dekodowane tylko przy cache miss i od razu zwalniane. High/Low rozdziela cache warstwy/mozaiki; brak bitmapy Low pozostającej w High.

### Kolory i start

Jedna statyczna historia12jednolitych RGB w2×6, tooltipHEX, bez duplikatów/move-front po OK. Anuluj i zatwierdzenie gradientu nie dopisują. W gradiencie klik zmienia tylko wybrany punkt; puste są nieaktywne. Historia procesu, bez plików i głównego Undo. Jednolity/Gradient mają ciemnoniebieskie zaznaczenie tła i ramki, z hover/focus/disabled. Czerwone akcje bez zmian.

Start: nazwa/istniejąca ikona/wersja, Otwórz/Stwórz nowy, do5dostępnych projektów lub pusty stan. Nie ładuje Library przed wyborem. Wspólny dialog/konstrukcja nowej mapy i wyodrębniony istniejący walidator odczytu. Argument mapy walidowany przed utworzeniem edytora — bez chwilowej pustej mapy. Błąd wraca do startu; Anuluj pozostaje na starcie. Edytor przygotowuje layout i biblioteki przed pokazaniem; nie ma Sleep/DoEvents/globalnego WS_EX_COMPOSITED.

`recent-projects.json` obok EXE, poza Library: max30 pełnych znormalizowanych ścieżek, case-insensitiveWindows, max256KiB. Atomowy Flush+Replace, po udanym odczycie/zapisie, bez modyfikowania map lub dat. Błąd/uszkodzenie nie blokuje startu. Zniknięte pliki pozostają w historii, pomijane przy5widocznych. Dostępność w tle:1checker lokalny i max2UNC; wynik sieci może oczekiwać na timeout systemu, UI nie czeka. Bez skanowania dysków i kolejki bez limitu; klik ponownie waliduje plik (wyścig z usunięciem obsługiwany błędem).

### Format i kolejne wydania

Map11/preset4 bez zmian — wszystkie nowe flagi/cache/MRU/kolory są poza dokumentem; powierzchnie i gradienty mają poprzednią reprezentację. Bez migracji0.x i bez kasowania danych. [Plan wydań](plan-wersji.md) zastępuje wcześniejsze luźne przypisania backlogu. Od1.0 przyszła zgodność wstecz, teraz bez implementacji migracji.

## 41. Poprawki 0.7.1 — start, nowy plik, gumka i zoom

Sekcja zastępuje opis disabled całych gałęzi podczas gumki w sekcji 40. High/Low, kolory sesji, gradienty, logiczne maski, map11/preset4 i limity danych pozostają bez zmian.

### Start i tworzenie projektu

Start jest właścicielem ApplicationContext aż edytor zakończy Load/Shown i potwierdzi Visible/Handle. Dopiero wtedy MainForm przechodzi na edytor i start jest zamykany. Guard blokuje reentrancję. Błąd/earlyClose powoduje rollback kandydata, działający start i komunikat. Argument mapy nie pokazuje chwilowo startu ani pustej mapy. Jednorazowy host opisu WPF jest przygotowany przed pętlą WinForms i przekazywany do edytora: pierwsza inicjalizacja nie odbywa się w natywnym callbacku po modalnym dialogu. Nie przygotowuje Library, dokumentu ani pełnych źródeł; nie odtwarza opisów przy zmianie zaznaczenia. Bez globalnego WS_EX_COMPOSITED, DoEvents i Sleep.

Start ma stały logiczny obszar 650×550, bez resize/maximize. Zachowuje przesuwanie/zamknięcie. Rozmiar ograniczony do WorkingArea, z przewijaniem na małym ekranie. Główne przyciski 280 px bez zmiany; recent 324 px (~50%), wycentrowane, ellipsis/tooltip, nadal 5 spośród 30 i ten sam model MRU.

Nowy ze startu i edytora: istniejące parametry → standardowy wybór nazwy/miejsca → wspólny dotychczasowy serializer/walidator/atomowy writer → przyjęcie dokumentu ze ścieżką i czystym stanem. Ctrl+S zapisuje ten sam plik. Cancel/błąd nie podmienia starej mapy. Nadpisanie potwierdzane przed zapisem; obcy plik, który pojawił się po wyborze nowej ścieżki, nie zostaje po cichu nadpisany. MRU dopiero po skutecznym zapisie. Nie tworzy się losowych automatycznych plików projektu.

Opcjonalna lokalna diagnostyka: zmienna `HEXMAPEDITOR_START_TRACE` wskazuje jawny plik; bez niej nie ma zapisu logu. Do 128 zdarzeń pamięci i około 64 KiB pliku: fazy konstrukcji/ready/rollback/closed/handleDestroyed/loop.exit oraz typ/HResult i stos wyjątku. Bez tytułów, ścieżek/treści map i komunikatów wyjątku. To diagnostyka, bez globalnego pustego catch i restartowania aplikacji.

### Gumka: no-op i przekazanie obrazu

Test kapsuły bada faktyczną powierzchnię, nie tylko obwiednię. Niewymazane polilinie: odległości odcinków z szerokością, bez WPF boolean. Kontury z otworami: buforowana spłaszczona ścieżka, test wnętrza i granic. Flatten współdzieli dotychczasowy łączny budżet 200000 punktów InkPathCache; zbyt duży wynik ma lokalny nativeRegion fallback. Konserwatywny pas tolerancji max(.0005, grubość/65536) nadal rozstrzyga dokładny worker. Nietrafione próbki przed pierwszym trafieniem nie tworzą geometrii cięcia — nie mogły zmienić żadnej niezmiennej powierzchni.

No-op nie uruchamia historii/dirty, stanu oczekiwania ani pełnego UpdateUI. Trafienie zachowuje odłączoną migawkę, jeden worker MTA, referencje/rewizję i dokładne Exclude, bez kolejki. Wąska blokada poleceń/inputu zabezpiecza edycję, zapis i historię bez wizualnego disabled całych drzew. Próba konfliktu daje status; Escape/Anuluj anuluje, zamknięcie pozostaje dostępne. Overlay bez Dock/layoutu pojawia się po 180 ms, timer jest anulowany przy krótkiej operacji. Commit aktualizuje model/historię/caption i przyciski historii, bez pełnego UpdateUI.

Preview jest instalowany przed przygotowaniem migawki i trwa do atomowego zastosowania. Sukces najpierw ustawia dokładne dane i czyści stary cache; utrzymany klip jest zwalniany przy pierwszym rysowaniu nowego wyniku. Cancel/błąd świadomie przywraca oryginał; stale nie trafia do innej mapy. Nadal jeden gest = jeden Undo/Redo, bez ponownego losowania/boolean podczas Redo. Surface/Points/Distance i kolory pozostałości bez zmiany.

### Naprzemienny zoom

Jedna oddzielna przejściowa bitmapa ma klucz kamery dokładnej i aktualnej; nigdy nie staje się exact cache. Powtarzany Paint tej samej kamery nie przelicza ponownie odsłoniętych pasów. Suma dokładnej i przejściowej bitmapy nadal ≤5,8 mln pikseli + scratch256. Większy viewport używa fallback bez drugiej bitmapy, bez obniżania jakości końcowej. Dispose przy zmianie źródeł/kamery dokładnej/Clear. Seria koła w tym samym punkcie ma kamerę bazową i całkowite kroki: powrót do 0 odtwarza dokładny pan/zoom bez dryfu float. Wheel odświeża tylko caption zoomu i płótno. Timer120ms żąda obrazu końcowego raz i zatrzymuje się. Brak kolejki kamer i stałego renderowania.

Wyniki i ograniczenia opisuje [raport 0.7.1](raport-0.7.1.md). [Aktualizator 0.13.0](plan-wersji.md) pozostaje wyłącznie backlogiem, bez sieci w tej wersji.

## 42. Wersja 0.7.2 — dwie ścieżki Nowa i autozapis

Ta sekcja zastępuje wspólną regułę początkowego wyboru pliku z sekcji 41. Cykl życia start/edytor, inicjalizacja WPF, gumka, kamera, High/Low i historia kolorów pozostają bez zmian.

### Tworzenie i pierwszy zapis

Ze startu istniejący dialog zbiera nazwę i parametry, a następnie tworzy plik w `LibraryPaths.Hexmaps`, czyli `Library/Hexmaps` obok uruchomionego EXE. Nie pokazuje SaveFileDialog. Nazwa podlega walidacji Windows: niedozwolone znaki, nazwy urządzeń, pusta nazwa, końcowa kropka/spacja, długość i wyjście poza katalog są odrzucane. Opcjonalne rozszerzenie `.hexmap` jest rozpoznawane bez rozróżniania wielkości liter. Kolizja pliku lub katalogu, także różniąca się wielkością liter, pozostawia dialog z wpisanymi parametrami i wymaga zmiany nazwy; bez sufiksu i overwrite. Publikacja używa create-only, więc także wyścig po wstępnym sprawdzeniu nie nadpisuje pliku. Ścieżka, czysty stan i MRU dopiero po sukcesie; błąd pozostawia działający start.

Nowa z edytora przyjmuje te same dane mapy wyłącznie w pamięci: brak pliku, ścieżki i wpisu MRU. Odrębna flaga wymaganego pierwszego zapisu wywołuje gwiazdkę i ochronę przed porzuceniem także nietkniętej mapy. Nie jest fikcyjną zmianą heksów ani krokiem historii. Nowa/Otwórz/zamknięcie zachowują Zapisz/Nie zapisuj/Anuluj; anulowanie pierwszego zapisu nie porzuca dokumentu. Pierwsze Ctrl+S pokazuje istniejący dialog, po sukcesie kolejne zapisuje bieżący plik. Zapisz jako i potwierdzenie nadpisania pozostają.

### Autozapis i ochrona pliku

Stały interwał to 300000 ms monotonicznego zegara. Udane otwarcie, utworzenie pliku, zapis ręczny lub automatyczny rozpoczyna nowy okres. Edycja go nie przesuwa. Tani timer sprawdza tylko termin, dirty, ścieżkę i stan wejścia; nie waliduje ani nie serializuje mapy przy każdym tyknięciu. Jest najwyżej jedno oczekujące żądanie. Dokument bez ścieżki i czysty dokument nie są zapisywane. Aktywny gest, modalny edytor, gumka i aktywna sesja edycji odraczają zapis do bezpiecznego stanu.

Odłączona migawka kopiuje metadane, parametry i punkty, współdzieląc niezmienne payloady źródeł/tekstów. Jeden worker MTA używa wspólnego walidatora, serializera i writera. Przed publikacją UI sprawdza referencję dokumentu, rewizję, ścieżkę i anulowanie. Podczas jednego zapisu konfliktujące wejścia/polecenia mają logiczną blokadę i odpowiedź w statusie, bez disabled całych paneli. Nie ma kolejki zapisów. Escape lub próba zamknięcia anuluje oczekujące przygotowanie; zamknięcie należy ponowić po zakończeniu. Rozpoczęta publikacja pliku kończy transakcję zamiast przerywać ją w połowie.

Plik jest najpierw przygotowany i Flush(true) w tym samym katalogu. Pierwszy zapis używa create-only. Zapis tego samego otwartego pliku porównuje długość i SHA-256 odczytanej/zapisanej wersji. Sprawdzenie następuje ponownie po przeniesieniu dotychczasowego celu do prywatnej nazwy transakcji; publikacja nowego pliku nie nadpisuje ścieżki zajętej w międzyczasie. Błąd próbuje przywrócić poprzedni plik; jeśli obca ścieżka uniemożliwia rollback, stare bajty pozostają pod wskazaną w błędzie nazwą transakcji. Oznacza to krótki odstęp między dwoma atomowymi rename, a nie gwarancję odporności na każdą awarię zasilania. Jawny Zapisz jako z potwierdzonym overwrite zachowuje dotychczasowe Flush/Replace. To wspólny writer, bez uproszczonego serializera autozapisu i bez systemu backupów.

Sukces zgodnego stanu ustawia punkt zapisu i czysty tytuł, zachowuje Undo, nie dodaje historii i nie przebudowuje paneli; status brzmi „Zapisano automatycznie”. Błąd pozostawia dirty, komunikat niemodalny i ponowienie najwcześniej po kolejnym okresie. Wykryta zewnętrzna zmiana lub zniknięcie pliku wstrzymuje autozapis do ręcznego rozwiązania/Zapisz jako. Nie ma dialogów z timera, autozapisu biblioteki/presetów, konfiguratora ani kopii odzyskiwania.

### Metadane i zakres

Obok niezmienionej dużej nazwy jest `by amdesar`, mniejszym fontem i kolorem dotychczasowej wersji, wyrównane do linii pisma. Drugi wiersz zachowuje pozycję/styl: `Wersja 0.7.2 • 13.11.2026`. Jedynym źródłem daty jest jawna stała `ReleaseMetadata.Date`; nie zegar startu ani czas modyfikacji EXE. Bez trzeciego wiersza, nowego logo, linku GitHub i połączeń aktualizacyjnych.

Map11/preset4 oraz limity bez zmian. Stan pierwszego zapisu, zegar, fingerprint i worker nie są autorytatywnymi danymi mapy. Aktualizator 0.13.0 ma jedynie dopisany nierozstrzygnięty wybór szczegółów wydania (link do konkretnego Release albo osobne okno opisu). Szersze preferencje po 1.0 są oddzielone od trwałości układu w 0.12.0; teraz bez implementacji. Wyniki i ograniczenia: [raport 0.7.2](raport-0.7.2.md).

## 43. Wersja 0.8.0 — menu, szybkie polecenia i wspólne pola

Zastępuje układ górnego pojedynczego/zawijanego paska z wcześniejszych sekcji. Dane map11/preset4, limity, dwie ścieżki Nowa, needsFirstSave, autozapis5min, WPF startup, kamera, geometria rysunków, High/Low i historia12kolorów zachowane.

### Góra i dostęp do poleceń

Standardowa ramka Windows pozostaje, bez borderless/custom chrome. Dark caption przez DWM20/19 best-effort, brak API lub niepowodzenie pozostawia zwykły pasek. Tytuł HexMapEditor — Nazwa mapy * wynika z dokumentu i stanu zapisu. Dawna powtórzona nazwa w środku paska usunięta.

Dwa wiersze ponad panelami/płótnem: MenuStrip Plik / Edycja / Mapa / Widok / Biblioteka / Pomoc i kompaktowy ToolStrip. Szybkie ikony: Nowa/Otwórz/Zapisz, separator, Cofnij/Ponów, separator, bieżący zoom, Dopasuj mapę, Dopasuj wszystko, separator, tekst High/Low. Stałe odstępy, standardowy overflow, bez zawijania w trzeci wiersz i bez reorganizowania. Dotychczasowe minimum1180×748. Menu i pasek korzystają ze wspólnego dispatchera i stanu poleceń. Tekstowe i lokalne historie pozostają właściwe dla fokusu; nie przypisujemy globalnego CtrlZ do mapy. Dotychczasowe skróty pokazane przy poleceniach, CtrlShiftZ nadal bez operacji.

Plik: Nowa/Otwórz/Ostatnie projekty, separator, Zapisz/Zapisz jako, separator, Zakończ. MRU istniejące30/5 i walidacja pliku, bez skanowania/nowej historii. Edycja: Cofnij/Ponów, separator, Zmień nazwę pliku. Mapa: Rozmiar, Orientacja Pointy/Flat, Tło. Widok: Warstwy (wszystkie7 w dotychczasowej kolejności), Osie (zachowane Axes/InCells/None), Jakość Wysoka/Niska, separator, Powiększenie i Dopasuj widok. Biblioteka: główny folder, separator, rzeczywiste kategorie katalogów. Pomoc: O programie z istniejącą ikoną i wspólnym ReleaseMetadata. Bez Ustawień/Aktualizacji/Zamknij kartę i innych placeholderów.

Biblioteka wyłącznie otwiera Explorer przez ProcessStartInfo.UseShellExecute, bez cmd. Kategorie: Tereny, Presety terenów, Grafiki terenów, Ikony, Obiekty, Stany obiektów, Tła, Mapy, Eksport obrazów, Eksport tekstu. Standardowe katalogi przez istniejące EnsureDirectories. MessageBox tylko przy błędzie. Przyciski selektorów/zarządzania w odpowiednich edytorach bez zmian.

Zoompresety25/50/75/100/125/150/200/300/400%, wszystkie w istniejącym zakresie. Custom1–12800%, precyzja2, krok1. Zmiana menu/paska zachowuje środek płótna; kółko zachowuje stare zachowanie/zakres. Bez dirty i pełnego UpdateUI dla wheel. Jakość jeden stan sesyjny z resetHigh po udanym Nowa/Otwórz. Low ma akcent#4FA7A0, Zapisz dirty/needsFirstSave #D77A68: ikona/napis i ramka, delikatne tło, ta sama geometria, hover/focus/disabled. Clean/High neutralne, brak migania/złota. Błąd zapisu nie gasi akcentu; gwiazdka pozostaje.

### Rzeczywiste przemianowanie pliku

Wyłącznie dla dokumentu ze ścieżką, w tym samym folderze, bez kopii i bez zapisywania zmian z pamięci. Wspólna walidacja PathForName: nazwy Windows/rozszerzenie/reserved/traversal/długość. Kolizja case-insensitive nie nadpisuje. Case-only przez własną nazwę pośrednią, kontrola fingerprint przed i po przeniesieniu. Rollback po błędzie; obcy plik nie jest nadpisywany nawet gdy blokuje rollback, zachowana ścieżka danych trafia do komunikatu. Etap pośredni nie jest gwarancją każdej awarii zasilania.

CurrentPath/tytuł/MRU po sukcesie używają nowej nazwy, stary MRU usuwany, fingerprint nadal potwierdza te same bajty. Nazwa widoczna wynika ze ścieżki, treść MapData.Name i pliku bez zmiany. Clean pozostaje clean, dirty pozostaje w pamięci; bez fikcyjnego Undo mapy. Autojob/gumka blokują rename, rewizja chroni zgodność; następny Save/autosave używa nowej ścieżki. Sam rename nie resetuje okresu. Pamięciowa Nowa ma nieaktywne polecenie z wyjaśnieniem pierwszego zapisu.

### Wspólna liczba i motyw

ScrubNumber zastępuje wszystkie własne pola liczbowe: NewMap kolumny/wiersze1–200, Resize cztery delty-199–199, TableSize1–100, narzędzia1–15 i rysik/gumka1–200(default5), rozmiar instancji8–1024, promienie Fog/pola widzenia instancji/grup0–20, grupa delta/rozmiar-1016–1024 z dotychczasowymi regułami trybu, ikona promień0–20, RGB0–255 oraz custom zoom. Dawne kroki/precyzje i jednostki zachowane. TrackBar kadr/gradient/efekty pozostają graficznymi suwakami, HEX tekstem; WPF i systemowe Open/Save nie są zastępowane.

Spoczynek bez spinnerów, ciemne pole i subtelna ramka. Klik bez drag otwiera tekst, dopiero ruch ponad próg uruchamia scrub. Prawo zwiększa/lewo zmniejsza według drogi i kroku, nie czasu. Bazowo8 logicznych px/krok, zoom4; DPI uwzględnione. Capture odbiera MouseUp i zapobiega rozpoczęciu gestu mapy. Enter waliduje/zatwierdza liczbę PRZED AcceptButton formularza; Escape przywraca początek; Tab waliduje i przechodzi dalej. Wpis/kursor/zaznaczanie/CtrlA i zwykłe tekstowe Undo pozostają. Kółko/strzałki tylko z fokusem. Brak częściowego zastosowania invalid input, wykładnika lub nowych konwersji; separator kultury, np. polski przecinek. Utrata capture/dezaktywacja/disable anuluje drag.

Dokumentowe właściwości mają jeden scalony krok po drag; Cancel/no-op odwraca prowizoryczną akcję wraz z deltami Fog i przywraca gałąź Undo/Redo. Modal pracuje na draftach i zachowuje swoją historię, narzędzia bez edycji mapy. Capture i focus kończą się przed nowym gestem płótna; zachowano canvas.Focus przed inicjalizacją stroke, bez regresji pierwszej kropki.

DarkForm/EditorTheme dopasowują własne formy, zwykłe TextBox/ComboBox/ListBox i domyślne przyciski; DarkTextBox ma ciemne tło/subtelną ramkę i aktywny obszar, bez scrub tekstu. Theme nie schodzi do RichNoteEditor/ElementHost, nie przemalowuje kolorów/grafik/podglądów. Systemowe Open/Save/MessageBox, natywne glyphy/strzałki i część obramowań pozostają systemowe. Bez WS_EX_COMPOSITED i przebudowy bogatego edytora.

Autor na starcie mierzony po Shown w rzeczywistym DC, z GDI paddingiem i około6px odstępu; duża nazwa i mały styl/baseline autora, drugi wiersz wersja/data zachowane. Dane i wyjątki, pełne mapowanie poleceń/pól, testy i ograniczenia: [raport0.8.0](raport-0.8.0.md). [Backlog UI po0.8](backlog-ui-po-0.8.md) to jedynie toasty po zakładkach, kopiowanie po1.0, źródła/kolejka0.12 i ewentualne menu zamykania kart0.11; bez wdrożenia teraz.

## 44. Wersja0.8.1 — poprawki odbiorcze

Ta sekcja zastępuje wyłącznie wskazane reguły0.8.0. Map11/preset4, Library, limity, zapis/autozapis/rename, WPF, rysik/gumka i High/Low zachowane.

**Ramka:** ograniczony prototyp DWM z prawdziwym MenuStrip i natywnymi przyciskami wycofano po powtarzalnej regresji SC_MAXIMIZE/SC_RESTORE (wysokość940→971px). Aktywna ścieżka pozostaje standardową ramką0.8.0 + dwa własne wiersze. Nie ma dodatkowego napisu mapy w panelu; rzeczywisty tytuł i gwiazdka pozostają. Prototyp usunięty, bez nowych runtime/globalnej kompozycji. Szczegóły w raporcie0.8.1.

**Zoom/styl:** stabilna szerokość od pomiaru12800% + strzałka +12px marginesu. Jedna żywa lista dropdown; drugie kliknięcie zamyka i nie otwiera ponownie w tej samej sekwencji. Closing AppClicked przechowuje znacznik wiadomości, nie Dispose. Szybki ToolStrip nie rysuje domyślnej zewnętrznej krawędzi. Zapis dirty/needsFirstSave oraz Low używają dokładnych wspólnych zasobów ChoiceStyle (aktywny RGB38/65/96, border90/145/205, hover43/77/114), bez koralowego/turkusowego wariantu. Clean/High neutralne.

**Rename:** dwie etykiety z dwukropkami wyrównane do prawej; nazwy bez jednego końcowego .hexmap. Pole wstępnie wypełnione, pionowo wyśrodkowane. Pozostałe kropki zachowane; rozszerzeniem nadal zarządza istniejący PathForName. Bez zmian writera, fingerprint, MRU, dirty i historii.

**Liczba:** wspólny NumberTextBox dopuszcza cyfryASCII, opcjonalny początkowy minus oraz jeden przecinek/kropkę. Decimal numpada korzysta z separatora kultury i tej samej reguły. Cała proponowana wklejka jest walidowana; litery/wykładnik/grupowanie/niedozwolone znaki odrzucają wklejenie bez zmiany tekstu. Puste/minus/nieukończony ułamek są przejściowym draftem. Zastosowanie dopiero Enter/opuszczenie/neutralny klik/dezaktywacja: odczyt, RoundAwayFromZero do precyzji pola, min–max. Ogromna poprawna liczba ograniczana według znaku bez overflow; niekompletny wpis przywraca ostatnią zatwierdzoną wartość. Escape przywraca początek. Wszystkie liczby po prawej, bez stosowania po każdej cyfrze.

Router lokalnych wiadomości aplikacji kończy wpis również po kliknięciu etykiety/pustej powierzchni; nie połyka docelowego kliknięcia. Nie jest globalnym hookiem. Zatwierdzenie liczby nie zatwierdza dialogu, a Anuluj nadal odrzuca jego draft. Scrub zachowuje anulowanie przy utracie capture, próg i własne transakcje. Focus płótna nadal przed inicjalizacją gestu.

**Historie:** sizePicker/heightPicker1–15 i wspólny inkSize1–200(default5) dostają jedną sesyjną akcję ToolNumbers na istniejącym głównym stosie. Wpis/drag jeden krok; Cancel/no-op bez wpisu; Undo/Redo aktualizują narzędzie i kontrolki, bez dirty ani documentRevision. Nie zmieniają zapisanej wersji mapy/autozapisu i nie są serializowane. Bez historii zoomu/pan/jakości/wyboru narzędzia. Dialog koloru ma100 kroków lokalnego stanu przez całą sesję: RGB/HEX/HSV, próbki sesji; gest HSV jeden krok, wpis po zatwierdzeniu jeden krok. Natywne Undo tylko w aktywnym tekście, zakończony wpis kieruje CtrlZ/Y do lokalnej historii, bez propagacji do mapy. Osadzony PaintPicker zachowuje spójny snapshot koloru/punktów/trybu/kąta bez obrazów. OK dotychczasowy pojedynczy commit rodzica, Anuluj odrzuca, ponowne otwarcie nowa historia.

**Switche:** wspólny SwitchBox zastępuje rzeczywiste binarne CheckBox w puli wyglądu(apply/preserve), przyborniku(fill), instancji(locked/reveal/light), grupie(radiusOverride/lightRadiusOverride/frame), definicji stanu(reveal/update), odłączaniu grupy7 kategorii, wzorcu ikony(light/update), usuwaniu stanu(deleteFile). Tor/knob, etykieta klikalna, Tab/Space i rola checked zachowane, On w ChoiceStyle; On+Disabled nadal rozpoznawalny. W miejscach zamiany nie znaleziono ThreeState, brak wyjątków trójstanowych. Radio/ComboBox/menu/systemowe dialogi/WPF bez zamiany.

**Stempel:** środek wyliczany przez istniejącą nieskończoną siatkę offsetową ObjectGeometry.Nearest, także poza mapą. Wspólny BrushGeometry.Stamp najpierw tworzy kształt/obrys, potem przecina z istniejącymi heksami. Dotyczy terenów, ikon, FogBrush i DarkBrush; preview i wynik używają tej samej listy. Start i kontynuacja poza siatką działają w płótnie, bez heksów poza mapą. Dla startu maski/ikony bez środkowego heksa kierunek nakładania/usuwania ustala pierwszy stabilny istniejący heks stempla. Bucket/FogBucket/DarkBucket nadal wymagają heksa startowego; swobodne obiekty pozostają pojedynczym umieszczeniem. Wybór terenu/ikony z DarkBrush/DarkBucket przełącza do zwykłego Brush identycznie jak przy mgle.

Wyniki, ograniczenia i checklista: [raport0.8.1](raport-0.8.1.md). Backlog0.9/0.11/0.12/po1.0 wyłącznie zapisany w [backlog UI](backlog-ui-po-0.8.md).

## 45. Wersja 0.8.2 — hybrydowy pasek tytułu

Zastępuje wyłącznie regułę ramki z sekcji 44. Główny edytor ma pierwszy wiersz: istniejąca ikona, HexMapEditor, sześć prawdziwych menu, nazwa mapy i natywne przyciski Windows. Drugi wiersz zachowuje szybkie polecenia po lewej i overflow. Start i pozostałe dialogi nie zmieniają ramki. Nie ma własnych imitacji przycisków ani drugiej architektury.

Okno zachowuje WS_CAPTION/WS_THICKFRAME i menu systemowe. DWM rozszerza obszar klienta na tytuł; NCCALCSIZE zachowuje natywne boki/dół i margines maksymalizacji. Przy powrocie do normalnego stanu SetBoundsCore zachowuje zewnętrzny prostokąt już przywrócony przez Windows, zamiast ponownie doliczać tytuł do zapamiętanego klienta WinForms. Brak korekty stałą 31 px. Natywne prostokąty WM_GETTITLEBARINFOEX zapewniają hit-test przycisków także po maksymalizacji, gdy DwmDefWindowProc zwraca HTCLIENT.

Nazwa mapy celuje w środek całej szerokości, jest przesuwana minimalnie do wolnego miejsca, skracana wielokropkiem, a przy przestrzeni poniżej80px ukrywana. Rzeczywisty tytuł systemowy, dirty/needsFirstSave i niebieski stan Zapisz pozostają niezależne od tego napisu. Obszar od końca Pomoc do przycisków, również nazwa mapy, daje HTCAPTION. Menu jest interaktywne i nie przeciąga okna. Minimum1180×748 pozostaje.

Map11/preset4, Library, limity i wszystkie operacje dokumentu bez zmian. Nie dodano runtime, globalnego WS_EX_COMPOSITED ani funkcji 0.8.3. [Raport 0.8.2](raport-0.8.2.md) oddziela komunikaty Win32, symulowane skalowanie oraz rzeczywistą obsługę zwykłego EXE; snapping i fizyczne przełączanie DPI pozostają niezaliczone.

## 46. Wersja 0.8.3 — lokalne poprawki interfejsu

Zoom: lewy przycisk ustawia100% zachowując środek, prawy przełącza dotychczasową listę; stan nie zmienia dokumentu. Pola nazwy pliku i obiektu zachowują naturalną wysokość jednoliniowego pola i są wyśrodkowane w wierszu. Wybór terenu, ikony lub obiektu przełącza na pędzel wyłącznie z FogBrush/FogBucket/DarkBrush/DarkBucket. Wspólny renderer własnych menu rysuje jasne strzałki i przygasza disabled. Zaakceptowana hybryda0.8.2, formaty i Library bez zmian. Szczegóły i ograniczenia: [raport 0.8.3](raport-0.8.3.md).

## 47. Wersja 0.9.0 — lewy panel, figury i trzy sekcje presetu

Ta sekcja zastępuje wcześniejsze sprzeczne opisy palety/presetów i geometrii narzędzi. Hybrydowy tytuł, menu, hit-testy i restore z 0.8.2 pozostają bez zmian. Split zoomu zachowuje operacje, ale tekstowa część ma własny jednoliniowy renderer i stałe miejsce na pięć cyfr oraz %. Statyczna obecna nazwa w rename używa jednoliniowego ellipsisu z pionowym centrowaniem; nie zmieniono walidacji ani pola nowej nazwy.

Panel ma stałą szerokość 298 logicznych px plus uchwyt 18 px, bez użytkowego splittera; można go schować. Jedna kolumna: Przybornik, Presety, Tereny, Ikony, Obiekty. Przybornik 4×3; ikony i obiekty po 2×6 kafelków 40×28. Operacyjne przyciski mają 48×26. Dodatkowa wysokość powiększa listę terenów; parametry narzędzia zajmują miejsce tylko tam, gdzie są potrzebne. Przy minimum okna nie zwiększamy jego wymiarów: kolumna ma awaryjne przewijanie, lista terenów zachowuje dostępny obszar. Niebieski ChoiceStyle zastępuje złote oznaczenia wyboru narzędzia, terenu, ikon, obiektów, stanów i zaznaczeń mapy; nie zmienia kolorów danych/ostrzeżeń. Symbole narzędzi jasne, plus bez dokumentu, przywrócenie i odświeżenie mają różne symbole.

Figury w UI: Punkt, Linia, Koło, Trójkąt, Kwadrat, Prostokąt, Pięciokąt, Heksagon, Oktagon. Rozmiar 1–100. Punkt to jeden heks; rozmiar i obrót są widoczne, disabled. Koło nie korzysta z obrotu. Linia nie korzysta z wypełnienia. Prostokąt ma lokalne A/B i obrót; trójkąt rozmiar, kąt wierzchołkowy i obrót. Pola równej szerokości, stopnie jako nieedytowalny sufiks. Narzędzia niekorzystające z figur nie pokazują tej sekcji. Rysik/gumka mają jedno pole 1–200, default 5, bez obrotu i z osobnymi kolorami rysika/wskaźnika.

Wspólna geometria wybiera środki istniejących heksów w figurze. Koło/kwadrat/prostokąt zachowują skalę połowy wymiaru = rozmiar × 24,24871 jednostki świata; A/B są pełnymi lokalnymi wymiarami odpowiednio 2A/2B w tej skali. Pięciokąt/oktagon są regularne, z takim promieniem opisanym. Linia przy 0° pozioma, długość (rozmiar−1) × 48,49742, zaokrąglana do kolejnych najbliższych heksów. Heksagon przy 0° zachowuje metrykę axial i dawne pierścienie; obrót stosowany w przestrzeni świata. Trójkąt: ramiona rozmiar × 48,49742, przy 60° równoboczny, inne kąty 1–179° równoramienne. Centroid powierzchni jest początkiem stempla; przy 0° czubek do góry (−2h/3), podstawa na h/3. Zmiana kąta zachowuje długość równych ramion. Obrót dodatni w prawo wokół tego środka. Obrys to należące do figury pola mające sąsiada poza figurą; wirtualny pierścień służy wyłącznie topologii, nie tworzy pól mapy.

Obrót: krok 1°, zaokrąglenie połówki od zera, potem modulo z zachowaniem ±360 dla niezerowych pełnych obrotów: 361→1, −361→−1, 400→40, −390→−30, 720→360, −720→−360. Brak clamp przed normalizacją; długie poprawne liczby przetwarzane cyframi. Scrub kontynuuje od widocznej wartości. Nowe parametry korzystają z istniejącej historii ustawień narzędzia, bez dirty mapy i bez serializacji. Wspólny StampAt/podgląd obejmuje tereny, ikony i obie maski, obie orientacje, fill/outline i środek poza mapą. Wiadro wymaga startowego heksa, swobodne obiekty pozostają pojedyncze.

Preset5: tereny oraz Icons/Objects po maksymalnie 12 definicji, z pełnymi potrzebnymi PNG w deduplikowanej tabeli IconAssets i referencjami AssetId. Definicja obiektu zachowuje też ustawienia pola widzenia wzorca. Walidacja ID, nazw, referencji, promienia i źródeł przed zastosowaniem. Odczyt preset4 pozostaje: brak dwóch nowych sekcji oznacza puste zestawy. Zapis nowego/zmienionego pliku to preset5. Nie migrujemy bibliotek ani dawnych formatów. Map11 pozostaje; przechowuje rozszerzone migawki presetów i źródła w istniejącej wspólnej tabeli. Starszy program może odrzucić nowy zagnieżdżony preset5, mimo tego samego numeru mapy; nie obiecujemy zgodności wstecz programu 0.x. Dotychczasowe budżety bez zwiększania: 128 zasobów, 2 MiB PNG/zasób, około 32 MiB PNG łącznie, preset do160 MiB, mapa do128 MiB, do100 roboczych presetów.

Nowy preset zapisuje pustą definicję, bez neutralnego terenu. Domyślny jest chronionym wzorcem z podstawową paletą i 12+12. Zapis częściowy ma switche Tereny/Ikony/Obiekty (domyślnie On). Dla nowego pliku pominięte sekcje puste; dla nadpisania czytane z aktualnego pliku, przy zachowanej ochronie oczekiwanych bajtów/conflict-safe LibraryFiles. Wszystkie Off wyłączają zapis i pokazują pomoc tekstową. Pominięte drafty nie są kasowane/uznawane za zapisane. Pierwsza częściowa kopia presetu bez lokalnego pliku zachowuje źródłowy draft obok nowego presetu. Przywracanie startuje Off, wymaga wyboru, czyta bieżący plik w całości przed zmianą; aktualizuje wyłącznie wybrane sekcje, bez malowania heksów. Ikony/obiekty zastępują listę i czyszczą odpowiadającą rezerwę. Undo/Redo przywrócenia odtwarza również listy i ich definicje.

Przełączanie bez pytania zachowuje odrębne robocze wersje w map.Presets i sesyjne zestawy per ID. Dirty mapy, porównanie presetu do biblioteki i szybki dostęp są rozdzielone. Samo używanie zasobów nie zmienia zapisanego presetu. Zapis mapy osadza wymagane dane, nie zapisuje plików biblioteki; zapis presetu nie zastępuje zapisu mapy.

Zamykanie: najpierw ochrona mapy, potem każdy niezapisany preset. Przed pytaniem panel pokazuje jego draft i nazwę; pytanie wyjaśnia zapis wszystkich trzech sekcji. Tak prowadzi do dotychczasowego zapisu/kopii z wszystkimi sekcjami. Nie przechodzi dalej, nie usuwa draftu. Anuluj, błąd lub anulowanie zapisu przerywają całość, bez cofania wcześniejszych udanych zapisów. Chroniony Domyślny może być tylko kopią. Nowa/Otwórz/Ostatnie projekty chronią drafty przed zastąpieniem dokumentu.

Dwie listy szybkiego dostępu: po24 unikalne ID, 12 widocznych. Sam wybór nie promuje; udane umieszczenie niewidocznego i nowy/importowany zasób promują na początek; użycie widocznego nie zmienia kolejności. PPM usuwa tylko z listy, rezerwa domyka widok, brakujące miejsca puste. Preset zapisuje widoczne12, bez rezerwy. Listy nie są automatycznie utrwalane jako preferencje.

Startery: 20 ikon (pierwsze12: Osada, Miasto, Zamek, Wieża, Ruiny, Jaskinia, Kopalnia, Obóz, Port, Most, Świątynia, Niebezpieczeństwo; dalej Skarb, Pole bitwy, Cmentarz, Punkt orientacyjny, Portal, Lotnisko, Stacja kosmiczna, Anomalia) i12 obiektów (trzy kolorowe Postacie, Flaga, Koń, Wilk, Smok, Powóz, Samochód, Statek wodny, Statek kosmiczny, Skrzynia). Lokalny generator PNG128×128 z przezroczystością i stabilnymi ID; nowe markery inicjalizacji dodają brakujące startery, nie nadpisują istniejących wpisów użytkownika. Kolory postaci są grafiką, nie nową mechaniką stanów. Struktura Library bez zmian.

Wyniki metod, rzeczywistego EXE i ograniczenia: [raport0.9.0](raport-0.9.0.md). Bez pełnej kampanii; dalsze biblioteki/kadrowanie w0.9.x, panele/zakładki/ustawienia zgodnie z planem wydań.

## 48. Wersja 0.9.1 — odbiór lewego panelu i kadrowanie importu

Poniższe reguły zastępują sprzeczne fragmenty sekcji 47 dotyczące szerokości, przewijania, źródła palety oraz zapisu przy zamykaniu. Formaty pozostają map11/preset5, odczyt terenowego preset4 i struktura Library bez zmian.

Panel: stałe 276 logicznych px plus uchwyt18, bez splittera i bez przewijania całej kolumny. Przybornik4×3 zachowuje przyciski48×26, rozstawione równomiernie. Pięć funkcji obiektów i presetów ma wspólne krawędzie z sześcioma kafelkami40×28; cztery funkcje ikon pozostawiają piąte miejsce. Zestawy mają0/1/2rzędy dla0/1–6/7–12 pozycji, bez pustych ramek. Tereny dostają całą pozostałą wysokość. Stałe minimum wyliczane dla maksymalnego zestawu sekcji i jednego pełnego terenu: przy96DPI1180×806, mieści się w FullHD100%. Minimum nie zmienia się przy wyborze figury lub zmianie liczby zasobów.

Parametry etykieta+pole w jednym rzędzie, od lewej: zwykła figura Rozmiar/Obrót; prostokąt A/B/Obrót; trójkąt Rozm./Kąt/Obrót. Po pomiarze tekstu krótkie ∠/↻ zastępują długie etykiety, z pełnymi tooltipami i nazwami dostępności. Pola wspólnej szerokości mieszczą -360°; rysik/gumka z etykietą i polem w jednym rzędzie. Widoczność zależy od używanego narzędzia, bez parametrów figur dla pojedynczych swobodnych obiektów. Geometria i historie bez zmian.

Presety: pierwszy rząd Nowy/Edytuj/Zapisz/Usuń/Przywróć, drugi lista+Odśwież, status dwie linie z pełnym tooltipem. Natywny ComboBox zachowuje obecny obrys; nie tworzono zamiennika dla koloru ramki.

Przy przyjęciu otwartej mapy aktualny poprawny preset biblioteczny o tym samym ID dostarcza panelowi trzy sekcje. Nazwa nie jest kluczem dopasowania. Brak pliku oznacza osadzony fallback; uszkodzony plik jest zgłaszany i pomijany, bez częściowego zerowania ani tworzenia pliku bibliotecznego. To nie przemalowuje heksów ani istniejących ikon/obiektów, nie usuwa potrzebnych im źródeł i samo nie oznacza dirty mapy. Zwykły wybór presetu w sesji przywraca jego draft, bez ponownego ładowania pliku. Otwórz i Ostatnie projekty korzystają z tej samej ścieżki przyjęcia dokumentu, po istniejącej ochronie niezapisanych danych.

Zamykanie nadal mapa→presety. Pytanie o mapę wskazuje jej nazwę. Tak dla presetu otwiera dotychczasowy zapis z aktywnymi switchami wszystkich sekcji, początkowo On. Częściowy zapis używa tych samych zasad nowego pliku/nadpisania i ochrony konfliktów. Tekst w oknie wyjaśnia, że pominięte zmiany zostaną odrzucone dopiero przy ostatecznym zamknięciu. Po sukcesie procedura przechodzi do następnego presetu, bez ponownego pytania o ten sam. Pominięte sekcje pozostają niezapisane; późniejsze Anuluj zachowuje ich drafty. Kolejne zamykanie rozpatruje je ponownie. Błąd lub Anuluj okna zapisu przerywa całość; wcześniejsze zapisy pozostają.

Szybki dostęp24/12: różnicowa aktualizacja poID ponownie wykorzystuje niezmienione kontrolki i miniatury. Przywracanie wyłącznie terenów nie odświeża ikon/obiektów. Lewy kosz daje wybór quick/biblioteka i Anuluj; tylko biblioteka prowadzi do ostrzeżenia o pliku i granicach sesyjnego Undo. Poprawne LibraryFiles.Write poprzedza czyszczenie ID z wszystkich zainicjalizowanych list sesji i ich rezerw. Błąd nie czyści list. Osadzone kopie presetów, pliki presetów i wystąpienia/źródła mapy pozostają. Przywrócenie kopii presetu nie odtwarza samodzielnego pliku biblioteki. Undo/Redo usunięcia bibliotecznego odtwarza również sesyjne listy z migawki w tym samym kroku historii. PPM kafelka zawiera tylko usuwanie quick. Brak zbiorczego usuwania.

Dotykane formularze nazw korzystają z pionowo centrowanego natywnego pola jednoliniowego we wspólnym wierszu; zaznaczanie i tekstowe Undo pozostają natywne. Etykiety switchy aktualizacji mają pojedynczą pełną linię. Wspólny EditorButton rysuje czytelny disabled i neutralizuje czerwone akcje w tym stanie. Aktywne Usuń punkt i usuwanie grafiki terenowej są czerwone. Osobne tytuły Kolor rysika/Kolor wskaźnika, dodatkowy odstęp opisu kierunku. Radio-switche Kolor/Gradient/Grafika są grupą RadioButton (dokładnie jeden), z właściwym wierszem i Importuj/Biblioteka/Kadruj dla grafiki. Bez zmiany kolorów/gradientów i ich historii. Lista obiektów korzysta z istniejącego ciemnego natywnego paska z bezpiecznym fallback. Symbole dłoni, pędzla, gumki i oczu poprawione lokalnie. Teren nie rysuje kropkowanej natywnej ramki po kliknięciu; focus klawiatury ma własny czytelny niebieski obrys, Tab pozostaje.

Import z pliku ikony/obiektu (również podmiana grafiki w ich edytorze): walidacja źródła→kwadratowy draft kadru→zatwierdzenie. Początek mieści cały obraz. Przeciąganie przesuwa, kółko skaluje, suwak obraca. Podgląd kadru560×560 przy100% jest większy od wyniku512×512 i pokazuje przyciemnione otoczenie. Używa niezmienionej transformacji/rysowania CropMath; kadrowanie heksagonalne nie jest przerobione. Wyjście PNG ARGB zachowuje alpha i tylko wnętrze kwadratu; źródło oryginalne nie jest zapisywane ani zmieniane. Anuluj nie tworzy wpisu. Pełny bitmap istnieje tylko podczas draftu i jest Dispose przy zamknięciu; w bibliotece pozostaje istniejący IconAsset. Limity wejścia8MiB/2048×2048 i istniejące budżety bibliotek/dokumentu bez zwiększania. Nie jest to funkcja ponownego kadrowania zapisanych zasobów ani kolejka importu.

Wyniki, zakres zwykłego EXE i ograniczenia stanowiska: [raport0.9.1](raport-0.9.1.md). Zmieniona kolejność przyszłych etapów: [plan wydań](plan-wersji.md); zbiorcze usuwanie odłożone bez numeru, instalacja/aktualizator0.12, źródła/kolejka0.13. Bez implementacji tych backlogów.
## 49. Wersja 0.9.2 — pojedyncze operacje bibliotek i kadrowanie

Ta sekcja zastępuje sprzeczne wcześniejsze propozycje zbiorczego usuwania0.9.2. Biblioteki ikon/obiektów zachowują istniejące formaty i handlery. Cztery przyciski: Importuj, Edytuj, Usuń, Zamknij. Klik wybiera pozycję do zarządzania; dwuklik albo Enter na kafelku używa jej w rodzicu. Samo zamknięcie nie zatwierdza zaznaczenia. Edytuj/Usuń bez pozycji są disabled. Import zachowuje wybór plik/przeciwna biblioteka; podmiana pliku korzysta z istniejącej walidacji i kwadratowego kadru. Aktywny modalny picker jest właścicielem dialogów potomnych i ostrzeżeń.

Konwersja obiekt→ikona otrzymuje ID `from-object-`+SHA256 pełnego ID źródła, odwrotna `from-icon-`+SHA256. To istniejące pole ID, bez nowego schematu/metadanych pochodzenia. Pierwszy import tworzy pozycję; kolejne używają zapisanego odpowiednika bez zmiany jego ręcznej nazwy/grafiki. Działa po restarcie; po faktycznym usunięciu możliwe ponowne utworzenie. Brak deduplikacji po nazwie, scalania dawnych losowych kopii i ogólnego porządkowania bibliotek. Quick nadal unikalne24/12.

Usuwanie korzysta z istniejącego LibraryChange/LibraryFiles, kontroli bajtów pliku i globalnego Undo/Redo sesji. Dopiero sukces usuwa ID z roboczych szybkich list i rezerw. Mapa zachowuje źródła i wystąpienia, zapisane presety osadzone kopie; operacja nie przepisuje presetów ani nie oznacza ich dirty. Ostrzeżenie informuje o pominięciu Kosza i granicach odzyskania sesyjnego. PPM kafelka nadal tylko usuwa z quick.

Wiadro ikon zachowuje dotychczasowe granice terenu/wariantu i sąsiedztwo, dodatkowo porównując zamrożony stan `IconEntryId` (awaryjnie `IconId`), null gdy brak ikony. Pusty start obejmuje tylko połączone puste pola; start na innej ikonie zastępuje tylko obszar tej tożsamości; start na wybranej usuwa połączony obszar tej ikony. Stan maluj/usuń i stan startowy są stałe w geście. Jeden gest pozostaje jednym krokiem historii. Inne wiadra bez zmiany.

Przycisk Zapisz preset korzysta wyłącznie z istniejącego WorkingPresetDirty bieżącego presetu. Niebieski ChoiceStyle odpowiada statusowi po zmianie, zapisie częściowym/pełnym, restore i przełączeniu. Inny draft nie podświetla czystego bieżącego. Stan mapy/górnego zapisu pozostaje niezależny.

Kwadratowe kadrowanie: klient640×660 przy100%, widoczny kadr520×520 i otoczenie, wynik512×512 ARGB. Obrót0° nie zmienia pan/zoom. Teren: dotychczasowy klient640×590 i heks, szachownica oraz pełne otoczenie zamiast przycięcia do kwadratu, niebieski obrys. Wspólny CropPreview przelicza tylko rysowanie otoczenia; CropMath i dane transformacji nie są zmieniane. Alpha, contain, budżety8MiB/2048² dla ikon/obiektów i dotychczasowe limity terenu pozostają.

Zmieniony kadr istniejącej grafiki bibliotecznej: nadpisz wskazaną pozycję, nowa z wpisaną nazwą albo Anuluj. Tożsamość wyboru pamiętana słabo w sesji; dla osadzonego wyglądu dopasowanie dokładnych danych, bez podobieństwa/nazwy. W razie wielu identycznych pozycji użytkownik wskazuje cel nadpisania. Nowa pozycja nie otrzymuje automatycznego sufiksu; kolizja nazwy/ścieżki lub obca zmiana pliku pozostawia stary wpis. Zwracany kadr jest bieżącym wyborem formularza. Bezpośrednia edycja biblioteki nie propaguje do terenów/heksów. W edycji terenu aktualizacja mapy i zachowanie rozmieszczenia pozostają dotychczasową jawną transakcją. Zatwierdzony zapis biblioteczny jest osobną operacją sesyjnej historii; późniejsze Anuluj rodzica nie cofa wykonanej operacji plikowej, lecz odrzuca jego draft.

Obszar wariantów terenu: klient540×430, pięć pełnych kolumn i dwa rzędy kafelków88px z marginesem4px (krok96), paddingiem i rezerwą na natywny scrollbar. Dalsze warianty przewijane. Cztery wskazane scrollbary pozostają systemowe: brak istniejącej prostej wspieranej kolorystyki, bez własnego przewijania i globalnego hooka.

Aplikacja0.9.2, FileVersion/ProductVersion0.9.2.0. Map11/preset5, odczyt preset4 i formaty bibliotek bez zmian; brak migracji, zwiększenia limitów i zmian prywatnych danych. Zakres testów i ograniczenia: [raport0.9.2](raport-0.9.2.md). Zaakceptowane ramka, lewy panel, figury, WPF, gumka i autozapis nie są ponownie przebudowywane.

## 50. Wersja 0.9.3 — stan szybkich zestawów

Jawna zmiana zawartości widocznej sekcji Ikony lub Obiekty zapisuje jej roboczą migawkę sesyjną. Dotyczy importu do zestawu i polecenia usunięcia z szybkiego dostępu. Samo używanie zasobu, przesunięcie bez zmiany zawartości, zapis wyłącznie do biblioteki i automatyczne czyszczenie po bibliotecznym usunięciu nie tworzą takiej zmiany. Status, styl przycisku i pytanie przed zamknięciem używają tego samego porównania bieżącego draftu z biblioteką. Zapis/restore rozlicza wybrane sekcje, stan zapisu mapy jest niezależny. Chroniony Domyślny pozwala zapisać roboczy zestaw jako kopię.

Etykieta wersji wykonującej ostatni zapis mapy jest odłożona. Istniejące Map11 i historia ścieżek nie zawierają takiej metadanej. Map11, preset5 i formaty bibliotek zachowane. [Raport 0.9.3](raport-0.9.3.md).

## 51. Wersja 0.10.0 — szczegóły heksa, obiektu i grupy

Prawy panel ma trzy widoki. „Dostosuj” i „Zamknij” na pasku szybkich poleceń są dostępne również przy zwiniętym panelu. Zwijanie zachowuje zaznaczenie i wybraną szerokość. Zmiana zaznaczenia aktualizuje zawartość bez rozwijania. „Dostosuj” zapamiętuje domyślną szerokość 440, a „Zamknij” czyści zaznaczenie i stan zwinięcia. Ołówek edytuje nazwę w miejscu. Enter zatwierdza w jednym kroku historii. Escape i zmiana zaznaczenia odrzucają draft.

Heks pokazuje współrzędne, własną nazwę, teren, ikonę oraz podgląd bez obiektów. Lista obiektów obejmuje punkty położenia wewnątrz heksa oraz obiekty, których widoczna grafika zajmuje co najmniej 20% jego powierzchni. Pomiar w układzie mapy bierze obszar przekształconych pikseli źródłowych o alfie od 96 i część ich powierzchni wspólną z heksagonem. Nadal obowiązują warstwy i maskowanie danych. Miniatury przechodzą do szczegółów obiektu.

Opis heksa zachowuje swój edytor i ma zawijany pasek ikon. Powiększenie opisu ukrywa pozostałe sekcje w tym samym panelu. Wstawianie pliku PNG/JPEG i obsługiwane reprezentacje schowka osadzają grafiki w treści. RTF z wbudowanym PNG/JPEG oraz HTML z danymi obrazu mogą zachować kolejność tekst–obraz–tekst. „Wklej jako zwykły tekst” wstawia wyłącznie tekst. Zewnętrzne odwołania nie są pobierane. Szerokość obrazu zmienia się proporcjonalnie, w zakresie 24–900 jednostek logicznych.

Widok obiektu pokazuje teren pod punktem położenia, stan „Brak terenu” dla niepomalowanego heksa albo „Poza mapą”. Linki między członkiem i grupą zmieniają zaznaczenie. Rozmiar indywidualny 8–1024 ma skróty ×2, ÷2 i reset do 30. Wiersze mgły i widzenia pokazują promień po włączeniu odpowiedniej funkcji. Wartości indywidualne są dostępne również przy aktywnej nakładce grupowej.

Macierz grupy przechowuje osobne wybory członka dla stanu, rozmiaru, odkrywania mgły, pola widzenia i blokady ruchu. Off zachowuje indywidualną wartość, On stosuje grupową, także jeśli jest wyłączona. Nowe członkostwo zaczyna od Off. Klik nagłówka włącza kolumnę dla wszystkich, a przy wszystkich On wyłącza ją. Rozmiar Wspólny ustawia jedną wartość, Przesunięcie dodaje podpisaną różnicę do każdej wartości indywidualnej z limitem 8–1024. Reset ustawia odpowiednio 30 lub 0. Obliczenia mapy używają tych samych reguł co panel.

Odłączenie i rozwiązanie zachowują obiekty na mapie. Można pozostawić wartości indywidualne, zachować bieżące wynikowe albo wybrać je właściwość po właściwości dla poszczególnych obiektów. Usunięcie grupy usuwa jej wystąpienia z mapy. Zatwierdzone operacje są pojedynczymi krokami historii.

Map12 zapisuje i waliduje macierz grupy oraz obrazy opisu. Starsze formaty map są odrzucane z komunikatem. Zapis presetów nadal używa formatu 5, a formaty bibliotek pozostają dotychczasowe. [Raport 0.10.0](raport-0.10.0.md).

## 52. Wersja 0.10.1 — zapis, szczegóły i schowek

Writer mapy wpisuje opcjonalne `LastSavedAppVersion` w istniejącym Map12. Każda udana operacja zapisu publikuje wersję aplikacji wraz z całą mapą. Ostatnie projekty odczytują ograniczony początek pliku w tle. Bez odczytanej wersji etykieta jest pomijana. Przy nieobsługiwanym schemacie komunikat podaje wersję wykonującą ostatni zapis albo jej brak. Presety i biblioteki zachowują formaty.

Trzy widoki szczegółów zachowują polecenia „Dostosuj”, „Zamknij” i zwijanie. Nagłówki nazw są największe. Heks pokazuje teren i ikonę w dwóch wierszach obok wspólnego podglądu. Nazwa ikony pochodzi z pola mapy. Powiększenie opisu znajduje się w wierszu rozmiaru czcionki. Pokazanie promienia lub koloru ramki nie zwiększa wysokości wiersza.

W grupie wspólny stan ma kolorowe pozycje, a tryb rozmiaru wybierają ikony „Wspólny” i „Przesunięcie” obok resetu. Macierz ma równe kolumny właściwości. Przy rozwiązaniu grupy zwykły nagłówek przełącza kwalifikujące się komórki kolumny, „Wszystko” przełącza wiersz albo całą tabelę. Wszystkie On oznaczają wyłączenie na następne kliknięcie, pozostałe konfiguracje oznaczają włączenie. Zmiany pojedynczych komórek odświeżają stan zbiorczy. Wyłączona wartość grupowej funkcji może zostać zachowana. Potwierdzenie rozwiązania stanowi jeden krok historii.

Obraz w opisie ma do 2048 px na dłuższym boku przy zachowaniu proporcji i alfy. PNG/JPEG z pliku lub schowka ma do 8 MiB przed dekodowaniem, do 8192 px na bok i do 24 Mi pikseli. Ten sam limit wymiarów obowiązuje bitmapę ze schowka. Pojedyncze osadzenie ma do 17 MiB PNG, opis do 12 obrazów i 24 Mi znaków modelu, a suma opisów mapy do 64 Mi znaków. Zapis mapy pozostaje ograniczony do 256 MiB. RTF z osadzonym rastrem zachowuje kolejność treści, w tym dane Worda z właściwościami obrazu. Zewnętrzne obrazy pozostają niewczytane.

Schowek jest źródłem importu grafiki terenu, ikony i obiektu. Źródło przechodzi tę samą walidację i to samo kadrowanie co plik. Teren zachowuje maskę heksagonalną, a ikony i obiekty kadr kwadratowy. Zapis i historia zasobów zaczynają się po akceptacji kadru. [Raport 0.10.1](raport-0.10.1.md).

## 53. Wersja 0.10.2

- Zmiana szerokości prawego panelu podczas przeciągania pozycjonuje tylko ten panel. Uchwyt i odsłonięty fragment płótna są odrysowywane w trakcie gestu.
- Obraz w opisie zajmuje własny blok pomiędzy fragmentami tekstu. Zachowuje proporcje i mieści się w bieżącej szerokości. Rozmiar ustawiony przez użytkownika jest zapisywany niezależnie od ograniczenia szerokością panelu. Przy odczycie starszego opisu Map12 edytor stosuje tę samą regułę układu. Model opisu, formaty plików i budżety pozostają dotychczasowe.
- Formatowanie znakowe z kursorem wewnątrz słowa obejmuje znaki słowa. Jawne zaznaczenie zachowuje swój zakres, także świadomie zaznaczone spacje.
- Ostatnie projekty pokazują `LastSavedAppVersion` w nawiasie po prawej, w wierszu nazwy. Przy braku wersji nazwa dostaje całą szerokość. Wielokropek skraca wyłącznie nazwę.
- Nagłówek heksa zaczyna się na wysokości pozostałych widoków i ma wspólną lewą linię z metadanymi. Pole edycji nazwy używa rozmiaru nagłówka. Wiersze promieni mieszczą obramowanie pola przy stałej wysokości. Plus dodawania stanu jest rysowany na środku, a „Ze schowka” w wyborze źródła ikony i obiektu ma styl pozostałych przycisków. [Raport 0.10.2](raport-0.10.2.md).

## 54. Wersja 0.11.0 — karty map

- Jeden dokument na kartę, jedno płótno i jeden zestaw paneli. Dokument ma własną ścieżkę, stan zapisu, historię mapy i opisów oraz kamerę i zaznaczenie. Powrót odtwarza zwinięcie szczegółów. Przy przełączeniu odznacza się materiał, a wspólne narzędzie i szerokości paneli pozostają. Dane widoku są sesyjne.
- Pasek u dołu ma 36 px, jak pasek narzędzi przy skali testowej. Zawiera stały plus i strzałki, karty o szerokości 207 px oraz status mapy. Aktywacja odsłania właściwą kartę. Ołówek uruchamia zmianę nazwy wskazanego pliku. Zamknięcie aktywnej karty wybiera prawą, następnie lewą. Po ostatniej wraca ekran powitalny.
- Otwarcie ścieżki już obsługiwanej aktywuje jej kartę. Porównuje się pełne znormalizowane ścieżki z ignorowaniem wielkości liter. Następne wywołanie tego samego EXE przekazuje ścieżkę do działającego procesu tej kopii. Uruchomienie z argumentem bez wcześniejszego procesu otwiera plik bezpośrednio.
- Plik biblioteczny presetu jest osobny od roboczej palety, zawartości mapy i zachowania szybkiej listy. Powiązane karty współdzielą draft według ścieżki presetu. Brak pliku daje osadzoną kopię roboczą danej karty. Odświeżenie aktualizuje katalog, zachowuje draft i jego ochronę przy zapisie. Użycie ikony lub obiektu zmienia kolejność szybkiego dostępu tylko w bieżącej karcie. Celowe zmiany sekcji współdzielonego presetu są widoczne w kartach, które go używają.
- Ręczny zapis dotyczy wskazanego dokumentu. Ctrl+S i Zapisz jako dotyczą aktywnego. Cykl autozapisu bierze kwalifikujące się dokumenty z plikiem pojedynczo. Każdy zapis ma własny odcisk pliku, rewizję i wynik. Przerwanie wyjścia zachowuje otwarte karty, nieskończone zmiany i wcześniejsze skuteczne zapisy. Formaty pozostają Map12, preset 5 i dotychczasowa biblioteka. [Raport 0.11.0](raport-0.11.0.md).

## 55. Wersja 0.11.1 — poprawki kart i zapisu

- Jeden kafelek ma wspólny obrys i kolor tła. Lewostronna nazwa skraca się do wielokropka przed niezależną gwiazdką. Ołówek i × zachowują własny fokus i akcję. Strzałka po prawej stoi po ostatniej widocznej pełnej karcie. Dostępny kierunek przewijania ma niebieski stan.
- Wspólny termin autozapisu przypada co 5 minut od pierwszej mapy. Zmiany kart i ręczne zapisy nie resetują terminu. Bezpieczny cykl kolejno sprawdza wszystkie karty, zachowując osobne odciski i rewizje. Opóźnione tyknięcia łączą się w jeden cykl. Każdy cykl z próbami zapisu pokazuje jeden wynik sukcesów i błędów.
- Zamknięcie zmienionej karty pokazuje ją przed pytaniem. Anulowanie zostawia ją aktywną. Wyjście zamyka zmienione mapy po ich zapisaniu lub decyzji o odrzuceniu. Anulowanie pozostawia pozostałe karty. Później przeglądane są presety, wspólny draft raz, w podglądzie lewego panelu, także gdy mapy z tym stanem są już zamknięte.
- Dopasuj mapę i Dopasuj wszystko używają szerokości całego płótna za lewym panelem. Prawy panel i uchwyt pozostają na wierzchu. Formaty Map12, preset 5 i biblioteki pozostają dotychczasowe. [Raport 0.11.1](raport-0.11.1.md).

## 56. Wersja 0.12.0 — instalacja, Portable i aktualizacje

- Windows 10/11 z pełnym .NET Framework 4.8 lub 4.8.1. Setup działa dla bieżącego użytkownika, tworzy skrót Start i może udostępnić własny ProgID dla `.hexmap`. Instalator pozostawia wybór domyślny w gestii Windows i użytkownika. Aktualizacja dziedziczy zaznaczenie zadania skojarzenia.
- Plik `deployment.mode` określa tryb. Instalacja zapisuje dane w `%LOCALAPPDATA%\amdesar\HexMapEditor`. Portable używa katalogu EXE i nie rejestruje skojarzeń. Inicjalizacja fabryczna korzysta z generowania w aplikacji. Setup operuje na plikach programu, skrócie i własnych wpisach rejestru. Dane użytkownika są poza zakresem Setup.
- Aktualizator używa jawnie skonfigurowanego publicznego repozytorium wydań GitHub. Pusta konfiguracja wyłącza połączenia. Aktualizator porównuje numery wersji stabilnych i pyta o decyzję. W instalacji weryfikuje oczekiwany EXE według typu, źródła, rozmiaru i SHA-256 z metadanych i przeprowadza zwykłe zamknięcie. Portable otwiera link do ZIP na polecenie użytkownika. Format Map12, preset 5 i formaty bibliotek zachowane. [Raport 0.12.0](raport-0.12.0.md).

## 57. Wersja 0.12.1 — kreator i położenie danych

- Instalacja dla komputera pokazuje kolejno folder programu, Library, zadania i podsumowanie. Domyślny katalog programu to systemowy `Program Files\HexMapEditor`. Library może być przy programie, w systemowych Dokumentach pierwotnego użytkownika Setup lub we wskazanym katalogu. Kolejny Setup zachowuje wybory. Zmiana Library wskazuje inny katalog i pozostawia wcześniejsze dane na miejscu.
- `deployment.mode` rozpoznaje instalację. Chroniona konfiguracja `library-location.txt` zawiera pełną ścieżkę Library. `Data` mieści listę ostatnich projektów oraz podfolder `Hexmaps` dla nowych map zapisywanych z powitania. Portable i uruchomienie samodzielnego EXE trzymają dane obok swojej kopii.
- Skrót Start jest standardowy, a własny skrót instalatora na pulpicie opcjonalny. Skojarzenie udostępnia program dla plików .hexmap bez zmiany UserChoice. Deinstalacja usuwa pliki programu, własną rejestrację i własne skróty. Library, Data i mapy zostają.
- Setup wykrywa jeszcze zainstalowaną kopię 0.12.0 dla bieżącego użytkownika i wyjaśnia, jak ją odinstalować. Jeśli po niej zostały dane, proponuje dobrowolną kopię do pustego celu z zachowaniem oryginałów oraz ścieżek map. Bez odpowiedniego Runtime instalacja jest wstrzymana i pokazuje oficjalną stronę pobrania. [Raport 0.12.1](raport-0.12.1.md).

## 58. Wersja 0.12.2 — wydanie testowe

- Powitanie otwiera adres projektu po kliknięciu „GitHub” po lewej stronie. Aktualizacje mają przycisk po prawej. Nowy projekt z powitania zapisuje jeden plik w `Hexmaps` aktywnej Library. Dotychczasowe mapy i ścieżki pozostają na miejscu.
- Kanał testowy korzysta z listy wydań GitHub i uwzględnia opublikowane wydania oznaczone jako pre-release oraz wydania stabilne. Wybiera najwyższą nowszą wersję numerowaną i wymaga właściwej paczki. Użytkownik decyduje o przejściu do następnej wersji. Portable otwiera link do ZIP. Domyślny kanał stabilny jest planowany dla 1.0.0.
- Setup zachowuje identyfikator instalacji i wybory 0.12.1. Nowy skrót na pulpicie to `HexMapEditor`. Własny skrót o starej nazwie można zastąpić przy wolnej nazwie docelowej. Przy kolizji pozostaje ręczny skrót i dostęp przez menu Start.
- Pod obiektami znajduje się nagłówek Zakładki. Przy zamykaniu roboczy preset jest widoczny w zwykłych kontrolkach lewego panelu, także bez mapy. Współrzędne są w osobnym polu o zmierzonej szerokości. Przejęcie fog w macierzy zależy od efektywnego stanu członka i pozostawia zapisany wybór. [Raport 0.12.2](raport-0.12.2.md).

## 59. Wersja 0.12.3 — instalacja we własnym katalogu

- Instalacja maszynowa proponuje Program Files i chroni zapis plików programu oraz deinstalatora. Zapisywalny katalog można wybrać w trybie bieżącego użytkownika, także na innym dostępnym dysku. Przy świeżej instalacji maszynowej kreator może zaproponować przejście do trybu „Tylko dla mnie” z tą samą ścieżką.
- Instalacja i deinstalacja w trybie bieżącego użytkownika działają z jego zwykłymi uprawnieniami. Aktualizator wskazuje w tym trybie właściwy Setup i oczekiwaną sumę SHA-256. W trybie maszynowym pozostaje weryfikowane przekazanie do instalatora po decyzji użytkownika.
- Upgrade zachowuje dotychczasowy tryb, folder programu i dane. Library nadal wybiera się osobno, a nowe mapy z powitania powstają w jej folderze `Hexmaps`. [Raport 0.12.3](raport-0.12.3.md).

## 60. Wersja 0.14.0 — eksport i Library

Menu Plik → Eksportuj zapisuje niezależne kopie Map12, paczki z użytymi grafikami, obrazy PNG/JPEG oraz informacje o heksach w PDF, DOCX i TXT. Eksport nie przepina aktywnego projektu. Paczki ZIP zawierają obrazy pod nazwami kategorii i informację o ich pochodzeniu. Presety, niewykorzystane warianty i pliki metadanych Library nie wchodzą do paczki.

Obraz wykorzystuje bieżącą widoczność warstw i skaluje geometrię mapy w pikselach na średnicę heksa. Domyślna średnica wynosi 32 px. Dostępne kadry obejmują obwiednię mapy, obwiednię „Dopasuj wszystko” lub aktualny kadr płótna. Zestawienie heksów może zawierać dane zasłonięte w edytorze, co jest wskazane przed jego zapisem.

Presety trafiają do `Library/Presets`. Grafiki terenów i ich metadane znajdują się w `Library/Terrains` i `Library/Terrains/Metadata`. Odczyt obsługuje również dotychczasowe ścieżki, gdy starszego wpisu nie da się przenieść po zweryfikowaniu kopii. Raport odwołań czyta oba układy. Filtr importu z otwartych map używa porównania treści i dostępnych parametrów kadru.

Prawy przycisk na płótnie, przy aktywnej Gumce, stosuje jej wybrany zakres do całej mapy. Przy zakresie innym niż sam Rysik operacja wymaga potwierdzenia. Warstwy, kwalifikacja obiektów i historia podlegają zasadom Gumki. [Raport 0.14.0](raport-0.14.0.md).
