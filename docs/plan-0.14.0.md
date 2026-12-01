# Plan 0.14.0

- Baza `4d2b845`, czysty indeks i katalog roboczy. Lokalny `origin/master` wskazuje ten sam commit.
- Połącz zakres Gumki z globalnym czyszczeniem. Uporządkuj ścieżki i zachowaj odczyt układu mieszanego.
- Użyj wspólnego porównania grafik dla importu i filtrowania. Wyprowadź kopie map, archiwa zasobów, obraz i informacje o heksach bez zmiany dokumentu.
- Sprawdź operacje na izolowanych danych w `tests/_work`. Osobne przypadki obejmą starsze mapy, eksport 200×200, chroniony zapis, Library i Gumkę.
- Po weryfikacji przygotuj EXE, paczki, raport, checklistę i jeden lokalny commit.

Zapis i odczyt obrazów 200×200 przeszedł dla czterech połączeń orientacji i formatu. Limit to 16 384 px na bok i 48 Mi pikseli po pomiarze pamięci. Próby zgodności użyły osobnych plików zapisanych kodem trzech wcześniejszych wersji. Końcowy Portable potwierdził ciemny filtr importu i zapis PDF. Próba odczytu warstwy tekstowej PDF oraz zapis edytowanego DOCX przeszły. Fizyczne Ctrl+F zatrzymała weryfikacja adresu w Computer Use. Zbudowano obie paczki i potwierdzono zgodność głównego EXE z kopią z ZIP. Wyniki i kroki końcowego odbioru są w [raporcie](raport-0.14.0.md).
