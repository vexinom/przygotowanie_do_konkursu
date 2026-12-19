# MathScroll
Autorstwa:
- Martyna Plenzler
- Piotr Suchoń
- Franciszek Wiatr
- Łukasz Woźniak

--- 

## Nowości:
- Nauczyciel może utworzyć zadanie bez zestawu i wykorzystać je w wielu zestawach. Do własnego zestawu może wybrać zadania publiczne i własne.
- Listy zadań i zestawów można przeszukiwać (`Search`) i ograniczyć do własnych materiałów (`OwnedByMe`). Dla zestawów dodano filtr `PublicOnly`, a dla zadań filtr `ProblemSetId`.
- Właściciel grupy może przypinać i odpinać własne lub publiczne zestawy do ćwiczeń. Członkowie grupy pobierają ich listę przez `GET /api/groups/{groupId}/problem-sets`.
- Właściciel grupy może też zadać zestaw z terminem wykonania (`Assignment`) bez przypinania go do ćwiczeń. API obsługuje tworzenie, edycję, usuwanie i przeglądanie takich prac. Termin jest zapisywany, ale aplikacja jeszcze go nie egzekwuje podczas rozwiązywania.


* na razie nie ma weryfikacji rozwiązania "assignmentu"

### Zmiany techniczne

- W danych zadania pole `problemSetId` zastąpiono tablicą `problemSetIds`. Zaktualizowano frontend i dodano w nim metodę `GroupService.getProblemSets()`. **(zmiany na frontendzie dotyczą jedynie zmian contest -> problemSets)**
- Dodano migracje `AddAssignments` i `ProblemSetManyToMany`.
- zmieniono konkurs na ProblemSet


## Uruchamianie

Wymagany jest Docker z Docker Compose. Frontend, API i PostgreSQL działają w osobnych kontenerach. Nginx serwuje frontend i przekazuje żądania API oraz dokumentacji Scalar do backendu.

Utwórz plik `.env` w katalogu repozytorium:
```env
POSTGRES_DB=konkursy
POSTGRES_USER=konkursy_admin
POSTGRES_PASSWORD=zmien_to_haslo
```

Uruchom cały projekt jednym poleceniem:
```bash
docker compose up --build
```

Aplikacja będzie dostępna pod adresem `http://localhost:8080`, a dokumentacja API pod `http://localhost:8080/scalar`. Migracje bazy danych i dane startowe są wykonywane przy uruchomieniu backendu. Zatrzymanie: `Ctrl+C`; uruchomienie w tle: `docker compose up --build -d`.

Opcjonalnie dodaj `EMAIL_PASSWORD` do `.env`, aby skonfigurować hasło SMTP dla wysyłania e-maili. Jeśli aplikacja jest wystawiana pod innym adresem, ustaw również `FRONTEND_BASE_URL` na jej publiczny adres.

### Uruchamianie deweloperskie

Frontend można uruchomić lokalnie przez `cd Frontend && npm install && npm run dev`, a API przez `cd Backend/App && dotnet run --launch-profile https`. W tym trybie wymagany jest .NET 10 SDK, Node.js i uruchomiona baza danych (`docker compose up -d db`).