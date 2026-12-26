# Plan: konsolowy prototyp TaskFlow

## Problem i proponowane podejście

Zbudować niewielką aplikację konsolową w C#/.NET do zarządzania projektami i zadaniami małego zespołu. Aplikacja będzie przechowywać dane lokalnie w jednym pliku JSON, udostępniać proste menu oraz prezentować zadania w tabeli z czterema kolumnami: **Zadanie**, **Osoba odpowiedzialna**, **Status**, **Priorytet**. Wiersze będą odpowiadać zadaniom; wybrany projekt będzie kontekstem widoku.

Rozwiązanie pozostanie minimalistyczne: modele domenowe, logika aplikacji, zapis/odczyt JSON, konsolowy interfejs i testy. Bez bazy danych, GUI, logowania i współbieżnej pracy wielu użytkowników.

## Zakres i kryteria akceptacji

- Można utworzyć i wyświetlić projekty oraz dodawać i edytować ich zadania.
- Zadanie ma tytuł, osobę odpowiedzialną, status, priorytet i projekt.
- Statusy i priorytety są ograniczonymi, czytelnymi wartościami; menu pozwala je przypisać i zmienić.
- Można filtrować zadania co najmniej według projektu, statusu i osoby oraz wyświetlić proste podsumowania liczby zadań według statusu.
- Widok listy ma zawsze cztery wskazane kolumny oraz zmienną liczbę wierszy zależną od liczby zadań.
- Dane można zapisać do JSON i odczytać ponownie po ponownym uruchomieniu.
- Pusty plik/brak pliku danych rozpoczyna pusty stan; błędny JSON zgłasza czytelny błąd bez cichego nadpisania pliku.
- Testy obejmują logikę zadań/projektów, filtrowanie/podsumowania oraz round-trip zapisu i odczytu JSON.

## Podział pracy i kolejność

1. **Daniel Szmelter — model i podstawy repozytorium**
   - Przygotować rozwiązanie i projekt konsolowy .NET oraz ustalić strukturę katalogów.
   - Zdefiniować modele projektu i zadania, statusy oraz priorytety.
   - Skonfigurować repozytorium GitHub i podstawowe instrukcje uruchomienia.
2. **Daniel Szmelter — persystencja JSON**
   - Zaimplementować odczyt i zapis projektów oraz zadań do jednego pliku JSON.
   - Obsłużyć brak pliku i błędne dane zgodnie z kryteriami akceptacji.
3. **Joanna Wysokińska — logika aplikacji**
   - Dodać tworzenie i edycję zadań, przypisywanie osób/statusów/prioritetów oraz łączenie z projektem.
   - Dodać filtrowanie i proste statystyki.
4. **Łukasz Bębnowicz — interfejs konsolowy i integracja**
   - Zbudować menu do obsługi projektów i zadań oraz połączyć je z logiką aplikacji.
   - Wyświetlić tabelę z czterema ustalonymi kolumnami i obsłużyć wybór projektu, filtrów oraz zadań.
5. **Łukasz Bębnowicz — testy i demonstracja**
   - Dodać testy automatyczne dla kluczowych zachowań.
   - Przygotować krótką demonstrację oraz uzupełnić README o wymagania, uruchomienie i przykładowy przebieg.

Kolejność zależności: model → persystencja i logika → interfejs → testy oraz demonstracja. Konfiguracja GitHub może przebiegać równolegle z modelem.

## Założenia do potwierdzenia przy realizacji

- Jedno zadanie ma jedną główną osobę odpowiedzialną; osoby można wpisywać jako proste nazwy, bez kont i uprawnień.
- Projekt wybiera się przed wyświetleniem jego zadań; filtrowanie pozwala zawęzić listę w tym kontekście.
- Priorytet jest widoczny jako osobna, czwarta kolumna; identyfikator zadania nie zajmuje miejsca w tabeli, a wybór/edycja odbywa się przez numerowanie wierszy.
- Użyć wbudowanego `System.Text.Json` oraz oddzielnego projektu testowego .NET z xUnit, o ile istniejące środowisko projektu nie narzuci innego standardu.
