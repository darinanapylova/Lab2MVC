# MojePrzepisy

Aplikacja do zarządzania kolekcją przepisów kulinarnych.

Projekt wykonany w ramach przedmiotu **„Wzorzec MVC w tworzeniu aplikacji internetowych”**.

---

## Spis treści

1. Opis projektu
2. Funkcjonalności
3. Wykorzystane technologie
4. Uruchomienie projektu lokalnie
5. Uruchomienie przy użyciu Dockera
6. Dane przykładowe

---

## 1. Opis projektu

MojePrzepisy to aplikacja internetowa stworzona w technologii ASP.NET Core MVC, umożliwiająca zarządzanie własną bazą przepisów kulinarnych.

Użytkownik może:

- przeglądać przepisy,
- wyszukiwać przepisy po nazwie,
- filtrować przepisy według kategorii,
- dodawać własne przepisy do kolekcji.

Aplikacja wykorzystuje wzorzec architektoniczny **Model–View–Controller (MVC)**.

---

## 2. Funkcjonalności

### Zarządzanie przepisami

- dodawanie nowych przepisów,
- edycja przepisów utworzonych przez użytkownika,
- usuwanie własnych przepisów,
- wyświetlanie szczegółów przepisu.

### Wyszukiwanie i filtrowanie

- wyszukiwanie po nazwie,
- filtrowanie według kategorii:
  - Śniadanie
  - Obiad
  - Kolacja

### System ulubionych

- oznaczanie przepisów jako ulubione,
- przeglądanie listy ulubionych,
- usuwanie z listy ulubionych.

### Walidacja danych

- walidacja po stronie klienta,
- walidacja po stronie serwera,
- sprawdzanie wymaganych pól formularzy.

---

## 3. Wykorzystane technologie

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQLite
- Razor Views
- HTML5
- CSS3
- Bootstrap 5
- Docker
- Docker Compose

---

## 4. Uruchomienie projektu lokalnie

### Wymagania

- .NET 8 SDK

### Uruchomienie

```bash
dotnet restore
dotnet run
```

Aplikacja będzie dostępna pod adresem:

```text
http://localhost:5000
```

---

## 5. Uruchomienie przy użyciu Dockera

```bash
docker compose up --build
```

Po uruchomieniu aplikacja będzie dostępna pod adresem:

```text
http://localhost:5005
```

---

## 6. Dane przykładowe

Przy pierwszym uruchomieniu baza danych zostaje automatycznie uzupełniona przykładowymi przepisami:

- Jajecznica ze szczypiorkiem
- Spaghetti Carbonara
- Sałatka Cezar
- Pancakes
- Gulasz wołowy
- Zupa pomidorowa

Dane przechowywane są w bazie SQLite.