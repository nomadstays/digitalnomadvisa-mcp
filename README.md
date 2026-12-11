# Digital Nomad Visa MCP Server

A Model Context Protocol (MCP) server exposing digital nomad visa data — searchable by country, income requirement, and minimum stay length — for use by AI assistants (Claude, ChatGPT, etc.).

Built with the official [ModelContextProtocol C# SDK](https://github.com/modelcontextprotocol/csharp-sdk) on ASP.NET Core 10, using the HTTP transport (`/mcp` endpoint via `MapMcp()`).

This is a **read-only** view of the `nomadvisa-prod` database. The database is owned and migrated by the [digitalnomadvisa](https://github.com/nomadstays/digitalnomadvisa) site (private repo) — this server does not run migrations or write data.

## Tools

- `SearchByCountry(country)` — partial-match visa search by country name
- `GetVisaBySlug(countrySlug)` — full visa detail including FAQs
- `ListAllCountries()` — every country currently offering a digital nomad visa
- `SearchByMonthlyIncome(maxMonthlyIncome)` / `SearchByAnnualIncome(maxAnnualIncome)` — filter by income requirement
- `SearchByMinLength(minMonths)` — filter by minimum stay length
- `FindVisaExperts(country)` — consultants and lawyers currently advertising for a country (paid, sponsored listings; always labelled as such)
- `HowToAdvertise()` — link to the advertising page (returns a link only)

`GetVisaBySlug` also returns the country page URL and a country photo URL when one is set.

## Payments

This server cannot pay for, book or change anything. Payments are always made by a person entering their own card details on the digitalnomadvisa.com page, the same as on nomadstays.com. The server's `instructions` tell AI clients never to ask for card details.

## Database access

The read-only login needs `SELECT` on `dbo.Adverts`, `dbo.AdvertCountries` and `dbo.Countries` (new with the advertising feature) in addition to the visa tables. It never reads `AdvertImages`, billing columns or the Identity tables.

## Running locally

```bash
cp src/appsettings.Development.json.example src/appsettings.Development.json
# fill in the real connection string
dotnet run --project src/DigitalNomadVisaMcp.csproj
```

Server listens on `https://localhost:5xxx` (or set `ASPNETCORE_URLS`). MCP endpoint: `/mcp`. Health check: `/health`.

## Deployment

Deployed via Docker to Coolify (Hetzner). Set `SQL_CONNECTION_STRING` as an environment variable in Coolify:

```text
Server=tcp:<host>,<port>;Initial Catalog=nomadvisa-prod;User ID=<read-only login>;Password=<password>;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;
```

Container listens on port 8080 (see `Dockerfile`).

## Adding to MCP directories

Once deployed, this server can be listed in public MCP directories pointing at `https://<your-subdomain>/mcp`.
