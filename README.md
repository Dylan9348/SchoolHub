# SchoolHub

SchoolHub is a web application for schools that don't have a management system yet, built for teachers, students, and staff.

## Features

- No finished features yet ;)

## Getting Started

### Prerequisites

 - .NET SDK 10
 - Docker and Docker Compose

### Installation

```bash
git clone https://github.com/Dylan9348/SchoolHub
cd SchoolHub
cp .env.example .env
docker compose up --build
```

The API will be available at `http://localhost:8000`.

## Usage

To test the API you can use [RAT](https://github.com/Dylan9348/RAT)

```bash
rat send register-user
```

### Fast guide to install RAT

```bash
git clone https://github.com/Dylan9348/RAT
cd RAT
pip install . # Then you can safely remove the RAT directory
```

Read the RAT documentation for more info about its usage.

## Running Tests

```bash
dotnet test # you must be in SchoolHub/backend
```

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.