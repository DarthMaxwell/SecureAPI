# Quick start quide
1. Start the docker container holding Seq and the database
´´´bash
docker compose up -d
´´´
2. Visit Seq web interface and create the api keys for the API and Proxy servers: http://localhost:8081/
## sub list
1. On the nab bar click on settings and then API Keys
2. Click the ADD API KEY Button and then fill it out somthing like this: (Respective attached properties)
ADD IMAGE

3. Now the we have the api keys we can add them to there respective appsetting. Remeber to copy the Example file or rename it to appsettings.Development.json
4. Then you just need to run the proxy and api and you can start sending requests
´´´bash
dotnet run
´´´

The Proxy and API both use Serilog to log to the terminal and Seq serer

# Seq
This is the logging server i use to hold all the logs in 1 place.

Seq runs in the docker compose where u can also find/change login creds. By defualt seq will accept any indjest resquests but for this project services must authenticate with seq and to do this u need to log into seq page and create api keys for each server. Would also recemend adding a extra attribute for which server this log is from in the api key. Add the api keys to there respective appsettings.

# Proxy

## Middlewares
### CheckContentTypeMiddleware
This middleware check if a request has content-type header it must contain 'application/json' as this api only accepts json.

## Transform added to YARP
This adds headers to the Poxy request from the route metadata's allow list. There are other headers that YARP creates and will add to the request like the content-length. This also will create a log with the valid and original request headers.

# API

## Database
On start of the api if the tables arnt there migrations will be applied.
Just to store the Identity tables for authenticatino. This is runnin in the docker compose all you need to do is add the connection string in the appsettings. SHOW FORMAT/DEFUALT STRING

## Identiy 
makes it simple easy as its build in
Very simple and lax password options for easer teting

## JWT tokens
This is for somone to authenticate with the backend not just the api. Will need to add a key in appsettings.

## AuthenticationController
We have 1 controller with three end points "register", "login" and "checkauth". "Register" and "login" both take in json data that then gets pass through a DTO for some validation before using the imput. "Checkauth" just checks that u have a valid JWT token in you headers.

# [APILogging]

A learning project exploring logging in a backend architecture, combining a YARP reverse proxy, an ASP.NET Core Identity API, and centralized Serilog/Seq logging.

## Table of Contents

- [Overview & Tech Stack](#overview--tech-stack)
  - [Logging: Seq](#logging-seq)
  - [Proxy](#proxy)
  - [API](#api)
- [Quick Start Guide](#quick-start-guide)

---

## Overview & Tech Stack

This project is made up of three main pieces that run together: a **Proxy** (YARP-based reverse proxy), a backend **API** (ASP.NET Core with Identity and JWT authentication), and **Seq** for centralized logging. All services log through Serilog, and both the Proxy and API authenticate with Seq using per-service API keys.

**Stack summary:**

- **.NET 10** — Proxy and API
- **YARP** — reverse proxy / gateway layer
- **ASP.NET Core Identity** — user authentication tables and logic
- **JWT** — token-based authentication for clients calling the backend
- **Serilog** — structured logging from both Proxy and API
- **Seq** — log aggregation and search UI
- **Docker Compose** — runs Seq and the database locally
- **PostgreSQL** — application database

### Logging: Seq

Seq is the logging server used to collect all logs from the Proxy and API in one place.

Seq runs as part of the Docker Compose setup, where you can also find or change the default login credentials (see the `docker-compose.yml` file).

By default, Seq accepts ingestion requests from anyone. For this project, however, services are required to authenticate with Seq. To set this up:

1. Log into the Seq web UI.
2. Create a separate API key for each service (Proxy and API).
3. It's recommended to add an extra attribute to each API key (e.g. `Service` or `App`) indicating which server the log came from, so logs can be filtered by source in Seq.
4. Add each generated API key to the corresponding service's `appsettings` file.

### Proxy

The Proxy is built on YARP and is responsible for routing, request validation, and enriching requests before they reach the API.

#### Middlewares

- **`CheckContentTypeMiddleware`** — Verifies that incoming requests including a `Content-Type` header contain `application/json`, since this API only accepts JSON payloads. Requests without it are rejected.

#### YARP Transforms

A custom transform adds headers to the proxied request based on an allow-list defined in the route metadata. YARP also adds its own headers automatically (e.g. `Content-Length`). Every proxied request is logged, showing both the original incoming headers and the final (transformed) outgoing headers, so you can see exactly what changed.

### API

The API handles authentication and is backed by a database for storing Identity data.

#### Database

On startup, the API automatically applies any pending EF Core migrations if the required tables don't already exist. The database currently only stores ASP.NET Core Identity tables (users, roles, etc.).

The database itself runs inside the Docker Compose setup, using PostgreSQL. To connect the API to it, add the connection string to your `appsettings` file. A default/example connection string is provided in `appsettings.Example.json` — copy it from there and adjust host, credentials, or database name as needed.

#### Identity

Authentication is built on ASP.NET Core Identity, so most of the user/role/password infrastructure is provided out of the box.

For local development and easier testing, password requirements are intentionally simple and lax (short minimum length, no complexity requirements).

#### JWT Tokens

JWTs are used so that a client can authenticate with the backend directly, not just through the Proxy. Simple defaults for the JWT key, issuer, and audience are provided in `appsettings.Example.json` — these are fine for local testing.

#### AuthenticationController

Exposes three endpoints:

| Endpoint | Method | Description |
|---|---|---|
| `/register` | POST | Accepts JSON, validated via a DTO, creates a new user. |
| `/login` | POST | Accepts JSON, validated via a DTO, returns a JWT on success. |
| `/checkauth` | GET | Checks that the request contains a valid JWT in the headers. |

---

## Quick Start Guide

### Prerequisites

- Docker / Docker Compose
- .NET 10 SDK

### Steps

1. **Start the Docker containers** for Seq and the database:

   ```bash
   docker compose up -d
   ```

2. **Create API keys in Seq.**

   Visit the Seq web interface at [http://localhost:8081/](http://localhost:8081/):

   1. In the navbar, click **Settings**, then **API Keys**.
   2. Click **Add API Key** and fill it out. For example, for the Proxy's key:

      ![Seq Add API Key form](docs/images/seq-api-key-example.png)

      - **Title**: a descriptive name, e.g. `Proxy`.
      - **Permissions**: `Ingest`.
      - **Minimum level**: `Information` (events below this level are discarded on arrival).
      - **Filter**: leave blank unless you want to restrict which events this key accepts.
      - **Attached properties**: add a property such as `SeqKeyFrom = 'Proxy'` so every event ingested with this key is tagged with its source service. This is what lets you filter logs by service in Seq later.
      - Click **Save Changes**, then repeat for the API's key (e.g. `SeqKeyFrom = 'Api'`).
   3. Create one key for the API and one for the Proxy, each with an added attribute identifying the source service (see [Logging: Seq](#logging-seq)).

3. **Configure appsettings.**

   Copy the example settings file (or rename it) to `appsettings.Development.json` for both the Proxy and the API. Add the following to each:

   - The Seq API key for that service

4. **Run the Proxy and API:**

   ```bash
   dotnet run
   ```

   Once both are running, you can start sending requests. Logs from both services will appear in the terminal and in the Seq web interface.

5. **Request body example**

    `/register`
    {
        "Username": "Maxwell",
        "Password": "Ab23456!",
        "ConfirmPassword": "Ab23456!"
    }

    `/login`
    {
        "Username": "Maxwell",
        "Password": "Ab23456!"
    }
