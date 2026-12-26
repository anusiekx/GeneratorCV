Cześć, z tej strony Ania, tutaj parę wskazówek a propos mojego generatora.

To prosta aplikacja okienkowa do robienia CV w C# z użyciem Windows Forms. Chciałam, żeby wszystko działało od razu bez pobierania żadnych dodatkowych bibliotek, dlatego projekt kompiluje się wbudowanym w Windows kompilatorem csc.exe z .NET Framework 4.

Co potrafi program:
- pokazuje podgląd strony A4 na żywo podczas pisania
- ma trzy szablony do wyboru: Klasyczny, Dwie kolumny i Nowoczesny
- pozwala wybrać wzór tła: Gładki, Kropki, Paski albo Kratka
- ma osiem kolorów do ustawienia osobno dla koloru głównego i akcentu
- zawiera przycisk z moimi przykładowymi danymi, żeby łatwo zobaczyć jak wygląda układ
- zapisuje gotowe CV jako obraz PNG albo plik PDF w formacie A4 (PDF tworzony ręcznie bez zewnętrznych paczek, z obrazkiem JPEG w środku)

Co jest potrzebne:
- system Windows (64-bit)
- .NET Framework 4 (na Windows 10 i 11 jest już wbudowany)

Jak to odpalić:
1. Pobierz pliki z repozytorium.
2. Kliknij dwa razy w plik kompiluj.bat.
3. Skrypt sam skompiluje Program.cs i zrobi gotowy plik GeneratorCV.exe.
4. Otwórz GeneratorCV.exe i gotowe.

Co jest w folderze:
- Program.cs, czyli cały kod aplikacji
- kompiluj.bat, czyli skrypt do szybkiej kompilacji jednym kliknięciem
- .gitignore, żeby nie wrzucać niepotrzebnych plików wykonywalnych i systemowych
