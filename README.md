# Fake Data Generator

## Purpose
Sample C# ASP.NET Core REST API that generates fake data of nonexistent Danish persons.

## Dependencies
- First name, last name, and gender are loaded from `data/person-names.json`.
- Postal code and town are loaded from the MariaDB/MySQL database `addresses`.

## Usage
- Start: `docker compose up --build -d`
- Stop: `docker compose down -v`

The API is available at `http://localhost:8080`.

## API Endpoints
| Method | Endpoint |
| ------ | -------- |
| GET | /cpr |
| GET | /name-gender |
| GET | /name-gender-dob |
| GET | /cpr-name-gender |
| GET | /cpr-name-gender-dob |
| GET | /address |
| GET | /phone |
| GET | /person |
| GET | /person?n=<number_of_fake_persons> |

## Error Responses
- Non-GET request: `405` with `{"error":"Incorrect HTTP method"}`
- Unknown endpoint: `404` with `{"error":"Incorrect API endpoint"}`
- Invalid `n` parameter (`0`, non-integer, or `>100`): `400` with `{"error":"Incorrect GET parameter value"}`

## Stack
- .NET 8 (ASP.NET Core Minimal API)
- MariaDB