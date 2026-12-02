# Plan 0.15.0

- Baza `44b46cd`, czysty indeks i katalog roboczy. Lokalny `origin/master` wskazuje ten sam commit.
- Najpierw porównanie odrysowań w 0.14.1 na odizolowanej mapie 60×60 i ocena prawego panelu w trzech widokach. Osobno reprodukcja Rysika w 0.14.0 i 0.14.1 oraz próbka PDF z sekcją na granicy strony.
- Wyodrębniony pomiar bazy zapisany w `tests/_work/patch-0150-baseline-cost/cost.csv`. Mediana: obiekty 2055,93 ms, wszystkie warstwy 2085,89 ms, bez obiektów 10,87 ms. Przed zmianą potwierdzono operację odejmowania wielokątów masek z całej mapy na potrzeby obrysów. Próba PDF `break-4.pdf` z bazy kończy pierwszą stronę etykietą „Opis”, a drugą rozpoczyna jej treścią.
- Osobne lokalne commity pomiaru i wydajności, panelu oraz eksportu. Docelowy build po testach, bez publikacji.
- Wydajność, odrysowanie panelu i eksport są rozdzielone na commity `a38db86`, `1eaeed0` i `c3a18c6`. Mierzone odstępy po rysowaniu płótna, wynik odtwarzania trasy i próby zwykłego EXE opisuje [raport](raport-0.15.0.md).
- W końcowym EXE sprawdzono fizyczne przesunięcie odkrywcy z obiema maskami, geometrię trzech widoków po zmianie szerokości panelu oraz rzeczywisty wynik eksportu ZIP. Podgląd w trakcie przytrzymania myszy i fizyczny łuk Rysika pozostają do odbioru. Kod Rysika pozostał bez zmian.
- Kontrole przy zbliżeniu ukończone. Przy pojedynczych maskach użyto po czterech położeniach ze względu na wielosekundowe odrysowania bazy. Identyczność wyniku mgły potwierdzono dla wszystkich porównywanych tras.
- Ponowiono próbę Setup po przygotowaniu brakującego folderu starej kategorii w bibliotece próbnej. Lokalny upgrade 0.13.6 → 0.15.0 i otwarcie starszej mapy w zwykłym EXE przeszły. Kampania aktualizatora online pozostaje do odbioru po publikacji.
- Główny EXE podmieniono po porównaniu ze sprawdzonym Portable. Paczki i dane prób są w ignorowanym `tests/_work`.
