# System Magazynowy

Aplikacja desktopowa do ewidencji towarów stworzona w technologii **WPF (.NET Framework)**. 

## Główne Funkcjonalności
* **Zarządzanie produktami:** Dodawanie nowych towarów oraz edycja istniejących (na podstawie kodu EAN).
* **Usuwanie danych:** Możliwość trwałego usunięcia zaznaczonego produktu z bazy.
* **Wyszukiwarka dynamiczna:** Filtrowanie listy produktów w czasie rzeczywistym podczas wpisywania nazwy.
* **Walidacja danych:** System sprawdza, czy pola nie są puste oraz czy cena i ilość są poprawnymi liczbami.
* **Trwałość danych:** Zapis i odczyt bazy danych z pliku lokalnego `magazyn_baza.json`.

## Technologie
* **Język:** C#
* **Interfejs:** XAML (WPF)
* **Biblioteki:** Newtonsoft.Json
* **Model danych:** ObservableCollection (zapewnia automatyczne odświeżanie widoku)

## Jak uruchomić projekt?
1. Pobierz lub sklonuj repozytorium.
2. Otwórz plik `.sln` w programie Visual Studio.
3. Jeśli biblioteka JSON nie jest widoczna, użyj komendy: `Install-Package Newtonsoft.Json`.
4. Skompiluj i uruchom projekt (F5).
