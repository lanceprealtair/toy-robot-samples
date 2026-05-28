# Toy Robot Simulator

REA Coding exercise

## Prerequisites

Building/running requires a system with [Microsoft .NET SDK](https://dotnet.microsoft.com/en-us/download) version 8.0

To download the dependencies required to run the tests, use the `dotnet` CLI commands.

```sh
dotnet restore
```

## Building and Running

To both build and run the application, use the `dotnet` CLI commands given below.
Alternatively, you could open the project inside an IDE like Visual Studio.

Run from solution root

```sh
dotnet run --project ToyRobotApp
```

Or, run from project folder

```sh
cd ToyRobotApp
```

```sh
dotnet run
```

Once the build has completed, it will run the program.

## Running Tests

To run the tests, use the `dotnet` CLI commands from the project root directory.

```sh
dotnet test
```

## Using Docker Compose

Run these commands from the **repository root** (the folder that contains `docker-compose.yml`).  
You do not need a local .NET installation.

### Run the application interactively

Starts the Toy Robot Simulator directly in your terminal.

```sh
docker compose run app
```

### Open a development shell

Use this when you want to build, run tests, or execute manual `dotnet` commands inside the container.

```sh
docker compose run --rm dev
```

After the shell opens, you can run commands such as:

Build the application

```sh
dotnet build
```

Run the tests

```sh
dotnet test
```

Run the Toy Robot Simulator

```sh
dotnet run --project ToyRobotApp
```

---

## Using Docker Directly

Run these commands from the **repository root** (where the `Dockerfile` exists).

### Build and run in one step (PowerShell)

```sh
docker build -t toy-robot . ; docker run -it toy-robot
```

### Or run separately

Build the Docker image with the tag "toy-robot"

```sh
docker build -t toy-robot .
```

Run the Docker container interactively

```sh
docker run -it toy-robot
```

This will start the Toy Robot Simulator and allow you to interact with it in the terminal.
