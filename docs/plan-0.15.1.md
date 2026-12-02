# Plan 0.15.1

- Baza `1439078`, czysty indeks i katalog roboczy. Lokalny `origin/master` wskazywał ten sam commit.
- Powitanie mierzone osobno dla nowego projektu, MRU i otwarcia w edytorze. Wyniki bazowe zapisane przed zmianami w `tests/_work/patch-0151-startup/baseline.csv`. Odczyt mapy, konstrukcja okna, biblioteka, gospodarz WPF i pierwsze rysowanie mają oddzielne odcinki pomiarowe.
- Bazowy profil mapy 60×60 przy 977 heksach i dwóch maskach dał medianę 23,41 ms oraz p95 31,47 ms. Porównać ten sam gest po poprawkach.
- Poprawki maskowania, Tab, układu panelu i eksportu zakończone. Sekwencja Nazwa → Kolumny → Wiersze odtworzona przed i po. Ponowiono próbę po lokalnej zmianie fokusu oraz po ustawieniu kolejności parametrów Pędzla.
- Pomiary gotowości powtórzono po dodaniu znacznika samego rysowania oraz końcowej zmianie kolejności Pędzla. Porównanie 60×60 powtórzono bez równoległego pakowania. Zestawienia i checklista są w [raporcie](raport-0.15.1.md).
- Ograniczenia odbioru to obraz panelu przy wciśniętym przycisku w rzeczywistym geście oraz fizyczny łuk i szybki zakręt Rysika. W zwykłym Portable sprawdzono oba kierunki ruchu panelu, maskowanie, Tab, TXT i ruch sojusznika z Undo/Redo. Mechanizm Setup i aktualizacji zachowany.
- Paczki zbudowane w `tests/_work/patch-0151-ready`. Główny EXE podmieniono po sprawdzeniu wersji, SHA-256 i zgodności bajtowej z Portable.
