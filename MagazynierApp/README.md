#Magazynier 1.0 - System Zarządzania Magazynem

Aplikacja desktopowa typu ERP służąca do ewidencji towarów, stworzona w technologii **WPF (.NET Framework)**. Projekt realizuje pełną funkcjonalność zarządzania zasobami (CRUD) oraz trwałość danych.

##Główne Funkcje
* **Ewidencja towarów:** Dodawanie, edycja i usuwanie produktów z bazy.
* **Wyszukiwarka dynamiczna:** Filtrowanie produktów w czasie rzeczywistym po nazwie.
* **Walidacja danych:** Zabezpieczenie przed błędnym wprowadzaniem danych (np. litery w cenie, puste pola).
* **Baza danych:** Trwałe przechowywanie danych w formacie JSON (`magazyn_baza.json`).
* **Automatyczne ładowanie:** Program wczytuje ostatni stan magazynu przy starcie.

##Technologie
* **Język:** C#
* **Interfejs:** XAML (WPF)
* **Framework:** .NET Framework 4.7.2/4.8
* **Biblioteki:** Newtonsoft.Json (zarządzanie danymi)

##Instalacja i uruchomienie
1. Sklonuj repozytorium lub pobierz pliki ZIP.
2. Otwórz plik `MagazynierApp.sln` w Visual Studio.
3. Przywróć pakiety NuGet (`Install-Package Newtonsoft.Json`).
4. Uruchom projekt (F5).