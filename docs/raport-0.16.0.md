# HexMapEditor 0.16.0 — raport stabilizacji

## 1. Stan odbioru

Przygotowano kandydata 0.16.0, obie paczki i trwałe próbki zgodności. Portable z końcowego ZIP-a przeszedł próbę zapisu, ponownego otwarcia i eksportu. Świeża instalacja i aktualizacja lokalna przeszły w rzeczywistych instalatorach testowych z izolowaną tożsamością. **Odbiór produkcyjnego Setup ma status BLOKADA.** Przed publikacją potrzebna jest próba dokładnie tego pliku Setup, który będzie załącznikiem.

0.16.0 stabilizuje zachowanie z 0.15.1. Zmiany produkcyjne dotyczą wersji aplikacji i paczek. Zachowano Map12, preset 5 z wagami, formaty Library i mechanizm aktualizacji. Mapy zapisane przez 0.16.0 wyznaczają początek obowiązkowej zgodności odczytu w przyszłych wydaniach.

## 2. Środowisko, buildy i wyniki E1–E3

Próby wykonano na Windows x64, kompilacja systemu 26300.9974, z pełnym .NET Framework Release 534296. Użyto systemowego kompilatora .NET Framework 14.8.10001.0 i Inno Setup 6.7.4. Kod bazowy E1–E3 to `f3c60f5` (0.15.1). Build bazowy miał FileVersion/ProductVersion `0.15.1.0` i SHA-256 `4E7F2477DDAD91AE0CB1AAD927895FE7D2CC4CA463DE8BAF8E5A7967DDA10928`. Kod i binarium builda E4 utrwala `0b5e1d69390bcc33e8701ec95dd54cea2341e63b`.

| Etap | Próby automatyczne | Zwykły EXE i osobne obserwacje |
|---|---|---|
| E1 — dane | Produkcyjny zapis i odczyt złożonej mapy oraz kopii. Porównanie zawartości i ochrony oryginału przy błędzie zapisu. Sprawdzono konflikt pliku i odrzucenie nieaktualnej rewizji autozapisu. | Świeży Portable, nowy projekt, „Zapisz jako” do osobnego katalogu i ponowne otwarcie obu plików. SHA-256 oryginału pozostał ten sam. |
| E2 — edycja | Pędzel, wiadro, operacje na obiektach i grupach, porównanie mapy po siedmiu krokach Undo i Redo. Rysik i Gumka, zapis i odrysowanie kopii. Ruch Rączką we wszystkich czterech kombinacjach Widoku masek. | Ruch sojusznika z obiema maskami przemieścił pole widzenia, odkrył 79 pól na trasie i zachował bazę ograniczenia. Potwierdzono efekty Undo/Redo oraz fizyczne gesty Rysika i Gumki. |
| E3 — interfejs i eksport | Fokus, maskowanie nazw i podpowiedzi oraz geometria panelu. Granice stron PDF, znaczniki DOCX, treść TXT i trzy stany metadanych. Odczyt PNG/JPEG i ZIP, ochrona plików i granice jednostek rozmiaru. | Powitanie, Tab i Shift+Tab, maskowanie i odmaskowanie, położenie kontrolek po puszczeniu myszy. PDF i DOCX obejrzano w podglądzie oraz w Wordzie, odpowiednio. Sprawdzono akcje okna wyniku, anulowanie i błąd zapisu. Kopiowanie długiej ścieżki potwierdzono odrębnie w automacie kontrolki. |

Pomiar bazowy E2 dotyczy mapy Pointy Top 60×60. W głównej próbie widok zawierał 977 środków heksów przy zoomie 61%, promieniach 4 i obu maskach włączonych. Dla 31 odstępów pomiędzy kolejnymi obserwowanymi zdarzeniami `Paint` płótna mediana wyniosła **23,23 ms**, p95 **32,00 ms**, maksimum **32,42 ms**. To pomiar odrysowania, bez pomiaru FPS i bez stwierdzenia nowego przyspieszenia. Wyniki kontroli poszczególnych masek, kroki, przyczyny powtórzeń i logi są w dzienniku. [Dziennik E1–E4](testy-0.16.0.md).

## 3. E4 — finalny build i dystrybucja

| Próba | Status | Wynik |
|---|---|---|
| Build i pakowanie | PASS | Jedna kompilacja EXE użyta w produkcyjnym Setup i Portable. Aplikacja zgłasza 0.16.0, jej FileVersion i ProductVersion to 0.16.0.0. Obie wersje pliku Setup po usunięciu dopełnienia wynoszą 0.16.0.0. EXE i Setup bez podpisu Authenticode. |
| Zwykły EXE z końcowego ZIP | PASS | Czyste powitanie 0.16.0, Library obok EXE, MRU w `Portable/recent-projects.json`. Mapa Flat Top 15×10 zachowała Wodę w C3 po Ctrl+S i otwarciu z MRU. PDF wyeksportowany z tej kopii pokazuje 0.16.0 jako ostatni zapis i jako wersję eksportera w dwóch osobnych wierszach. |
| Świeży lokalny Setup testowy i jego EXE | PASS | Inno Setup, tryb bieżącego użytkownika, izolowany identyfikator `HME0160FreshA`. Odrębna Library, MRU w `Fresh/Program/Data`. Zainstalowany edytor utworzył mapę Pointy Top 15×10, zapisał pomalowane A1 i ponownie otworzył mapę z MRU. |
| Aktualizacja lokalnym Setup testowym | PASS | Izolowany identyfikator `HME0160UpgradeA` wspólny dla obu wersji. Rzeczywiste przejście z 0.15.1.0 na 0.16.0.0 bez nadpisywania ustawień ścieżek. Porównano sumy mapy, grafiki, metadanych, presetu, MRU i plików konfiguracji ścieżek przed i po. Zwykły EXE 0.16.0 otworzył dotychczasową mapę z MRU, a „Paleta E1” pozostała zgodna z zapisanym presetem. |
| Świeża instalacja produkcyjnym Setup oraz jego upgrade | **BLOKADA** | Produkcyjny `AppId=HexMapEditor.Windows` używa wspólnych wpisów rejestracji, wykrywania wcześniejszej instalacji i integracji z profilem. Wskazanie innego katalogu nie izoluje tych operacji. Brak dostępnego Windows Sandbox i odizolowanego profilu. `Get-VM` poza piaskownicą zwrócił odmowę uprawnień, więc nie udało się potwierdzić dostępności odizolowanej maszyny wirtualnej. Produkcyjnego Setup nie uruchamiano. Potrzebny jest dostęp do oddzielnego testowego Windows z prawem do instalacji i aktualizacji. |
| Publiczny aktualizator | NIE WYKONANO | Osobny odbiór po publikacji v0.16.0. Wymaga wykrycia wydania, pobrania i weryfikacji paczki przez wcześniej wydanego klienta. |

`fc.exe /b` potwierdził identyczność głównego EXE z kandydatem, EXE z końcowego ZIP-a i EXE obu **testowych** instalacji. Porównanie z EXE zainstalowanym przez **produkcyjny** Setup pozostaje częścią zablokowanej próby. Oba warianty testowe powstały z tego samego kodu instalatora z opcją `-Fixture`, która nadaje odrębną tożsamość i izoluje konfigurację. Próby odbyły się na tym samym komputerze, w nowych katalogach. Logi i uruchamiane kopie są w `tests/_work/stabilizacja-0160-e4`. Klucze, ścieżki i dowody opisuje [dziennik E4](testy-0.16.0.md#e4--finalny-build-dystrybucja-i-próbki-zgodności).

### Wznowienie odbioru produkcyjnego — 03.12.2026

Obie końcowe paczki istnieją i mają SHA-256 zgodne z sekcją 6. Główny EXE ma FileVersion i ProductVersion `0.16.0.0` i tę samą sumę co w raporcie. Do próby upgrade odnaleziono produkcyjny Setup 0.15.1 w `tests/_work/patch-0151-ready/packages`. Jego SHA-256 to `CC1676AF8DFCBB7DC85559318E3D274F2F8E97078271B4C103FCB8EB5CD36AF9`, zgodnie z [raportem 0.15.1](raport-0.15.1.md#6-paczki-i-git). Użycie tej kopii jest przewidziane dopiero po uzyskaniu dostępu do odizolowanego Windows.

| Próba produkcyjna | Status po wznowieniu | Dowód i pozostałe sprawdzenie |
|---|---|---|
| Świeża instalacja, zapis i ponowne otwarcie mapy | **BLOKADA** | Produkcyjnego Setup nie uruchomiono. Brakuje dowodu zapisu i odczytu mapy oraz porównania wersji i SHA-256 zainstalowanego EXE. |
| Lokalny upgrade z 0.15.1 bez deinstalacji | **BLOKADA** | Oba produkcyjne instalatory są dostępne z właściwymi sumami. Próba wymaga osobnego stanu Windows. Brakuje potwierdzenia zachowania ścieżek, mapy, grafiki, presetu, Library i otwarcia mapy z MRU oraz porównania wersji i SHA-256 zainstalowanego EXE. |

Odczyt Hyper‑V przez CIM pokazał wyłącznie host, bez zarejestrowanego gościa. `Get-VM` nadal zwraca brak uprawnień. Nie znaleziono pliku uruchomieniowego ani pakietu Windows Sandbox. Odczyt stanu funkcji opcjonalnej wymaga podniesienia uprawnień. Kontrolę wykonano bez zmian konfiguracji hosta. Brakuje dostępu do jednorazowego Windows lub maszyny wirtualnej z dwoma niezależnymi stanami. [Dowody wznowienia w dzienniku](testy-0.16.0.md#e4-06--wznowienie-odbioru-produkcyjnego-setup).

## 4. Mapy referencyjne 0.16.0

Trwały zestaw zawiera prostą mapę Flat Top 15×10 i złożoną Pointy Top 9×8. Pierwszą zapisano w zwykłym Portable, drugą końcowym writerem uruchomionym z dokładnego EXE przez runner. Automatyczny odczyt bez zawartości Library i ponowny zapis kopii potwierdziły oczekiwane dane. Obie ponownie odczytane kopie dały tę samą serializację co wejścia. SHA-256 obu oryginałów pozostał ten sam. Osobno zwykły EXE z dołączoną testową Library otworzył złożoną próbkę z teksturą, ikoną, tłem, rysunkiem, dwiema instancjami, maskami i właściwym presetem. W A1 pokazano tekst i osadzony obraz.

Zestaw zawiera manifest SHA-256, listę oczekiwanych danych, pasujący preset i grafikę terenu oraz instrukcję odtworzenia Library. Stara mapa 0.15.1 w E4 służy wyłącznie próbie aktualizacji testowej instalacji. [Próbki i instrukcja](../tests/references/0.16.0/README.md).

## 5. Ograniczenia i checklista ręcznego odbioru

Kanciastość Rysika pozostaje znaną, zaakceptowaną cechą obecnego efektu. Chwilowe artefakty na prawej krawędzi Heksa i Grupy są otwarte. W E3 sprawdzono efekt zmiany szerokości po puszczeniu, a obraz podczas ruchu i pauzy z wciśniętą myszą ma status NIE WYKONANO. Dół etykiety „Obiekt ukryty przez mgłę” może wyglądać na przycięty. Nie stwierdzono utraty danych w wykonanych próbach. Zgodność całej macierzy wydań sprzed 0.16.0 pozostaje poza kryterium odbioru.

| Czynność | Oczekiwany wynik | Status |
|---|---|---|
| Rozpakuj finalny Portable. Utwórz, zapisz i ponownie otwórz mapę. Wyeksportuj jej opis. | Dane przy własnej kopii. W raporcie wersja eksportera 0.16.0. | PASS, zwykły EXE |
| Otwórz obie kopie map referencyjnych, złożoną także po dodaniu dołączonej Library. | Dwie orientacje, zgodne dane i grafiki. Złożona próbka zachowuje opis z obrazem, obiekty i grupę, maski oraz wagi. | PASS, automat i odrębna obserwacja zwykłego EXE |
| Uruchom produkcyjny Setup na testowym Windows bez wcześniejszego edytora. Utwórz, zapisz i otwórz mapę. | 0.16.0.0. EXE identyczny z SHA-256 w tabeli poniżej. Library i MRU w wybranych lokalizacjach. | BLOKADA, wymaga odizolowanego Windows |
| W odrębnym stanie testowym zainstaluj 0.15.1, przygotuj własne dane i użyj finalnego Setup 0.16.0. Uruchom aplikację i otwórz mapę z MRU. | Przejście bez deinstalacji. Ta sama tożsamość, ścieżki, mapa, grafiki, preset i MRU. | BLOKADA, wymaga odizolowanego Windows |
| Po publikacji sprawdź aktualizację z wydanej 0.15.1 w izolowanej instalacji. | Oferta 0.16.0, pobranie i zweryfikowanie Setup, udana instalacja bez utraty map i Library. | NIE WYKONANO, osobny odbiór online |

## 6. Pliki, SHA-256 i Git

| Plik | Bajty | SHA-256 |
|---|---:|---|
| [HexMapEditor-0.16.0-Setup.exe](../tests/_work/stabilizacja-0160-e4/packages/HexMapEditor-0.16.0-Setup.exe) | 3 001 062 | `854968F8022FBA4611035FA0C82AD50853995207E14A08B9216F8AD0F8F591B4` |
| [HexMapEditor-0.16.0-Portable.zip](../tests/_work/stabilizacja-0160-e4/packages/HexMapEditor-0.16.0-Portable.zip) | 781 741 | `369C396B2BB6CA6C69B178272C768C352112DD22277C65E179842880012CC952` |
| [HexMapEditor.exe](../HexMapEditor.exe) | 1 846 272 | `6E32E87B202A64D3AA629A11168C7F476BC4C85C3A9DFFBB92FF4B6380050792` |

ZIP zawiera `HexMapEditor.exe`, `deployment.mode`, `README-Portable.txt` i `LICENSE`. Nazwy w README odpowiadają obu paczkom i zaplanowanemu tagowi `v0.16.0`. Paczki i logi pozostają ignorowane. Zestaw map i runner trafiły do Git.

Commity kampanii to E1 `55f80ed`, E2 `8a6e274`, E3 `b3b2c2c`, build i EXE 0.16.0 `0b5e1d6` oraz przygotowanie kandydata E4 `b5a8d41`. Wznowienie rozpoczęło się na czystym lokalnym `master` z HEAD `b5a8d41`, pięć commitów przed lokalnym `origin/master`. Aktualny commit docelowy materiału do wydania ustala `git log -1 --format=%H -- docs/raport-0.16.0.md`. Nie wykonano pushu, tagowania ani publikacji. [Gotowiec opisu GitHub Release](release-0.16.0.md).
