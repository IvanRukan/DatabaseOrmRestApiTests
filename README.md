# DatabaseOrmRestApiTests

DatabaseOrmRestApiTests is a .NET test automation project that exercises a REST API and a MySQL-backed data-access layer. It uses JSONPlaceholder as the external API target and local MySQL repositories for persistence-related test scenarios.

## What the tests cover

- Retrieves and validates post and user resources from the REST API, including successful lookups, a not-found response, and post creation.
- Prepares database records required by the test scenario and records test execution results.
- Creates copies of selected test records, simulates updates to them, verifies that their values changed, and removes the copies during cleanup.

The API target is a public test service. The database scenarios use the locally configured MySQL database and may insert or update records;

## Structure and approach

- **Services** encapsulate REST API calls.
- **Repositories** implement database operations using Dapper and MySQL Connector.
- **Business and database models** represent API payloads and persisted entities.
- **NUnit** provides the test framework and assertions.

## Configuration

- `Resources/projectConfig.json` configures the API base URL and generated data.
- `Resources/databaseConfig.json` configures the local MySQL server and database.
- `Resources/repositoriesConfig.json` contains metadata used when recording test results.
- `Resources/testData.json` contains API test fixtures.
- The database password is read from the local `.env` file as `DB_PASSWORD`.

## Technology

- .NET 10
- NUnit
- Dapper
- MySqlConnector
- Aquality.Selenium.Core
