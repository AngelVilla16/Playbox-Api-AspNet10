
# Playbox API ASP.NET Core 10

Playbox API is the REST API that powers Playbox, a mobile application for discovering, rating, and writing reviews about video games.


Project in progress. Currently the database is in MySQL connected to Entity Framework Core.



## Stack

**ASP.NET Core** (.NET 10) - Web API

**Entity Framework Core** - ORM and migratrions

**MySQL** Database use with Pomelo.


## Status
[✓] Web API

[✓] Connected to EF

[✓] Entity "Usuario" and Migration "TablaUsuarios"

[  ] First Controller With DTO and Validations

[  ] Games and Reviews

[  ] Signin, Login and JWT

[  ] Videogame API

## Run Locally

#### **Requirements**

- .NET 10 SDK
- MySQL 8 Locally
- EF Core Tools: dotnet tool install --global dotnet-ef

Clone the project

```bash
  git clone https://github.com/AngelVilla16/Playbox-Api-AspNet10
```

Go to the project directory

```bash
  cd Playbox-Api-AspNet10
```

Start the server

```bash
  dotnet run 
```

-- Maybe you need to configure the appsettings.json with the connection string.


## Author

Angel Villa Full Stack developer


