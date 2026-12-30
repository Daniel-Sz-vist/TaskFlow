# TaskFlow

Konsolowa aplikacja C# do zarządzania projektami i zadaniami małego zespołu. Dane są przechowywane lokalnie w jednym pliku JSON.

## Struktura

* `TaskFlow.Core`: modele, repozytorium i zapis JSON przygotowane w osobnym zakresie pracy.
* `TaskFlow.App`: menu konsolowe i integracja z istniejącymi metodami Core.
* `TaskFlow.Tests`: testy domeny, zapisu i interfejsu konsolowego.

## Wymagania i uruchomienie

SDK obsługujący `net8.0`, środowisko uruchomieniowe .NET 8 oraz dostęp do NuGet przy pierwszym przywróceniu pakietów. Komendy należy wykonać z katalogu repozytorium:

```sh
dotnet restore TaskFlow.Tests/TaskFlow.Tests.csproj
dotnet test TaskFlow.Tests/TaskFlow.Tests.csproj --no-restore
dotnet run --project TaskFlow.App/TaskFlow.App.csproj --no-build
```

Testy kompilują również aplikację. Można uruchomić samą aplikację przez `dotnet run --project TaskFlow.App/TaskFlow.App.csproj`. Użycie ścieżek do projektów nie wymaga obsługi `.slnx` przez SDK.

Domyślny `taskflow.json` jest tworzony w bieżącym katalogu po pierwszej zmianie. Do pokazu można wskazać osobny plik:

```sh
dotnet run --project TaskFlow.App/TaskFlow.App.csproj --no-build -- --data /tmp/taskflow-pokaz.json
```

## Menu

1. `1`: lista projektów; `2`: utworzenie i wybranie projektu; `3`: wybór istniejącego projektu.
2. `5`: dodanie zadania przez istniejącą metodę repozytorium. Wymagane są tytuł i osoba. Status i priorytet wybiera się numerem; Enter przyjmuje wartość domyślną.
3. `4`: tabela z kolumnami Zadanie, Osoba odpowiedzialna, Status, Priorytet. Numer wyboru jest w pierwszej kolumnie. Długie pola są skracane tylko w widoku.
4. `6`, `7`, `8`: formularz edycji, filtry oraz podsumowanie przygotowane po stronie menu. Wymagają podłączenia implementacji logiki aplikacji. Bez niej wyświetlają komunikat o oczekiwaniu na integrację.
5. `9`: ponowienie zapisu po błędzie; `0`: zakończenie. Menu automatycznie zapisuje zmiany przez istniejący magazyn JSON.

## Granica integracji

Zakres tego interfejsu obejmuje menu, tabelę, obsługę wejścia, testy UI i demonstrację. Modele, algorytmy edycji, filtrowania, statystyk i implementacja JSON nie są zmieniane.

`TaskFlow.App/ITaskWorkflow.cs` definiuje punkt podłączenia brakującej logiki. Po przygotowaniu właściwej implementacji należy przekazać ją jako ostatni argument konstruktora `ConsoleApplication`, z tym samym repozytorium, którego używa menu. Interfejs nie implementuje reguł domenowych. Test UI korzysta z obiektu rejestrującego wywołania, aby sprawdzić wyłącznie formularze i przekazywane parametry. Nie jest to dowód działania niegotowej logiki.

## Demonstracja i testy

[Scenariusz demonstracji](docs/demonstracja.md). Testy obejmują istniejącą domenę i JSON oraz tworzenie projektu i zadania przez menu, cztery kolumny tabeli, błędne wejście, zapis, pusty start i przekazanie parametrów do punktu integracji.

## Ograniczenia

Edycja, łączone filtry i statystyki nie są jeszcze podłączone do implementacji domenowej. Brak kont, GUI i równoczesnej pracy wielu osób. Lokalne dane nie są wersjonowane i wymagają osobnej kopii bezpieczeństwa.

`plan.txt` oraz dwa wejściowe PDF-y z instrukcjami są wykluczone z Git.
