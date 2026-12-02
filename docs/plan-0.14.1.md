# Plan 0.14.1

- Baza `eb1ceda`, czysty indeks i katalog roboczy. Lokalny `origin/master` wskazuje ten sam commit.
- Na kodzie 0.14.0 odtworzono zmianę środka heksa o (48,4974, 42,0000) przy dodaniu wiersza u góry i kolumny z lewej. Rysunek pozostał na poprzednich współrzędnych.
- Wykonano niezależne rozmiary narzędzi, stały panel Pędzla i przesunięcie rysunku w jednej transakcji zmiany siatki. Eksport ma osobne katalogi, wspólne potwierdzenie, skalę zależną od kadru i czytelniejsze raporty. Opis odbiera lokalne PNG i JPEG przez zdarzenie WPF.
- Celowane próby przeszły. Po zauważeniu przyciętej dolnej ramki pola Gumki zwiększono wysokość jej wiersza. Powtórzono kontrolę narzędzi i sprawdzono końcowy EXE rozpakowany z Portable. Próba upuszczenia obejmuje zdarzenie WPF i historię opisu.
- Setup i ZIP zbudowano z tej samej kompilacji. Wyniki, pozostałe próby odbiorcze oraz sumy są w [raporcie](raport-0.14.1.md). Próbne kopie uruchomiono wyłącznie z `tests/_work`.
