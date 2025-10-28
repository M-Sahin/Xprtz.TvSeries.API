# Xprtz.TvSeries - TV Series Tracker API

Een complete ASP.NET Core Web API voor het bijhouden van TV-series, gebouwd volgens clean architecture principes.


##  Functionaliteiten

- **CRUD Operaties** voor TV shows
- **Zoek functionaliteit** op shownaam
- **Paginering** voor GET all shows (standaard 100, max 1000 per pagina)
- **Handmatige data seeding** van TvMaze API (shows uitgezonden na 2014)
- **Rate limiting bescherming** (500ms vertraging tussen API calls)
- **SQLite database** met automatische migraties
- **Swagger UI** voor API documentatie en testen
- **Unit tests** met xUnit en Moq

##  Vereisten

- .NET 9.0 SDK of later
- Visual Studio 2022, VS Code, of JetBrains Rider

##  API Endpoints

### Shows

- `GET /api/shows?page=1&pageSize=100` - Haal alle shows op (gepagineerd)
- `GET /api/shows/{id}` - Haal show op via ID
- `GET /api/shows/search?name={query}` - Zoek shows op naam
- `POST /api/shows` - Maak een nieuwe show aan
- `PUT /api/shows/{id}` - Werk een bestaande show bij
- `DELETE /api/shows/{id}` - Verwijder een show

##  Database

De applicatie gebruikt SQLite met een bestand genaamd `tvseries.db`. De database wordt automatisch aangemaakt bij de eerste run met automatische migraties.

### Entiteit: Show

- `Id` (Guid) - Interne primary key
- `TvMazeId` (int?) - TvMaze API ID (nullable voor handmatig toegevoegde shows)
- `Name` (string) - Show naam
- `Language` (string) - Taal
- `Premiered` (DateTime?) - Première datum
- `Genres` (List<string>) - Opgeslagen als JSON
- `Summary` (string) - Show samenvatting

##  Data Seeding

De applicatie bevat een seeder service (`TvMazeDataSeeder`) die:
- Handmatig gestart kan worden via `POST /api/seed/start`
- Shows ophaalt van de TvMaze API
- Shows filtert die na 2014 zijn uitgezonden
- Controleert op duplicaten voordat ze worden toegevoegd
- Rate limiting implementeert (500ms vertraging tussen requests)
- 404 (einde pagina's) en 429 (rate limiting) netjes afhandelt

