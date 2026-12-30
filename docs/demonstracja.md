# Demonstracja interfejsu konsolowego

Zakres: menu i integracja z istniejącym repozytorium. Dane są fikcyjne. Wybierz nową ścieżkę pliku danych, aby nie zmieniać prywatnych danych ani wyników wcześniejszego pokazu.

1. Uruchom aplikację według README z osobnym plikiem przez `--data`.
2. Wybierz `2`, nazwij projekt „Projekt demonstracyjny”, wpisz opis „Dane fikcyjne”.
3. Wybierz `5`, tytuł „Przygotować instrukcję”, osoba „Anna”, status `2` (W toku), priorytet `3` (Wysoki).
4. Dodaj drugie zadanie „Sprawdzić zapis”, osoba „Jan”, status `1` (Nierozpoczęte), priorytet `2` (Średni).
5. Wybierz `4`. Oczekuj dwóch wierszy i dokładnie czterech kolumn. Numer wiersza znajduje się wewnątrz kolumny Zadanie.
6. Wybierz `6`, `7`, `8`. Do czasu podłączenia logiki aplikacji każda opcja zgłasza oczekiwanie na integrację i nie modyfikuje zadań.
7. Zakończ przez `0`. Uruchom z tym samym plikiem, wybierz projekt przez `3`, numer `1`, pokaż tabelę przez `4`. Oczekuj zachowania obu zadań.

W powłoce z przekierowaniem wejścia pierwszą sesję można odtworzyć po kompilacji:

```sh
dotnet run --project TaskFlow.App/TaskFlow.App.csproj --no-build -- --data /tmp/taskflow-pokaz-nowy.json < examples/demo-input.txt
```

Przy powtórzeniu użyć nowej nazwy pliku. W PowerShell można wpisać komendy ręcznie. To demonstracja aktualnie podłączonego zakresu menu, a nie odbiór całego produktu.
