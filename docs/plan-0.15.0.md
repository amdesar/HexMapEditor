# Plan 0.15.0

- Baza `44b46cd`, czysty indeks i katalog roboczy. Lokalny `origin/master` wskazuje ten sam commit.
- Najpierw porównanie odrysowań w 0.14.1 na odizolowanej mapie 60×60 i ocena prawego panelu w trzech widokach. Osobno reprodukcja Rysika w 0.14.0 i 0.14.1 oraz próbka PDF z sekcją na granicy strony.
- Wyodrębniony pomiar bazy zapisany w `tests/_work/patch-0150-baseline-cost/cost.csv`. Mediana: obiekty 2055,93 ms, wszystkie warstwy 2085,89 ms, bez obiektów 10,87 ms. Przed zmianą potwierdzono operację odejmowania wielokątów masek z całej mapy na potrzeby obrysów. Próba PDF `break-4.pdf` z bazy kończy pierwszą stronę etykietą „Opis”, a drugą rozpoczyna jej treścią.
- Osobne lokalne commity pomiaru i wydajności, panelu oraz eksportu. Docelowy build po testach, bez publikacji.
