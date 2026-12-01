# Budowanie i pakowanie HexMapEditor

Na Windows z pełnym .NET Framework 4.8 albo 4.8.1 uruchom poniższe polecenia z katalogu repozytorium. Do instalatora potrzebny jest Inno Setup 6 oraz jego kompilator `ISCC.exe`.

```powershell
.\Build.ps1 -Output 'tests/_work/build-0.14.0/HexMapEditor.exe'
.\packaging\Build-Packages.ps1 -AppExe 'tests/_work/build-0.14.0/HexMapEditor.exe' `
    -InnoCompiler 'C:\ścieżka\do\ISCC.exe' -Output 'tests/_work/build-0.14.0'
```

Skrypt buduje instalator i Portable z jednego EXE. Do paczek trafiają wyłącznie pliki wymagane do dystrybucji oraz licencja kodu. Grafiki startowe generuje edytor. Przy samodzielnym uruchomieniu bez znacznika instalacji EXE używa danych obok siebie. Próby uruchamiaj z odrębnej kopii w `tests/_work`, żeby nie korzystać z roboczej Library.

Eksport PDF korzysta z PDFsharp GDI 1.50.5147 na licencji MIT. Kompilacja weryfikuje sumę dostarczonego DLL i osadza go w głównym EXE. Build nie pobiera zależności, a generowanie PDF, DOCX i TXT nie wymaga Worda ani drukarki. [Źródło i licencja PDFsharp](../third_party/PDFsharp/README.md).

Portable aktualizuje się ręcznie po zamknięciu edytora. Rozpakuj nowe ZIP osobno i skopiuj do istniejącej kopii pliki z paczki. Zachowaj Library, własne mapy, MRU i ustawienia.

Wersja 0.14.0 używa kanału testowego GitHub bez poświadczeń. Plan dla 1.0.0 przewiduje domyślny kanał stabilny. [Raport 0.14.0](raport-0.14.0.md).

## Publikacja pre-release’u

Commit wydaniowy zawiera już README z właściwym numerem i oboma odnośnikami. Opublikuj pre-release `v0.14.0` z paczkami o nazwach podanych w README. Po publikacji pobierz oba pliki bez logowania i porównaj SHA-256 z raportem.
