WellnessApi Project

Welcome to the WellnessApi project! This is a RESTful API built with ASP.NET Core
to manage wellness challenges and track participant progress. It uses PostgreSQL 
as the database, Entity Framework Core for ORM, and RabbitMQ for asynchronous 
message processing.




Table of Contents

 .Overview

 .Features

 .Prerequisites
 
 .Required Packages
 
 .Installation

 .Configuration

 .Running the Application

 .API Endpoints

 .Database Schema

 .Troubleshooting

 .Contributing
 
 .License
 
 
 
 Overview

WellnessApi allows users to create challenges, submit progress updates, and view 
leaderboards. The application leverages a microservices-like architecture with 
RabbitMQ to handle progress submissions asynchronously, ensuring scalability 
and reliability.




Features

 .Create and manage wellness challenges.

 .Submit participant progress updates via API.

 .Retrieve leaderboards for specific challenges.

 .Cache leaderboard data using Redis for performance.

 .Asynchronous processing of progress data using RabbitMQ.
 
 
 Prerequisites

   .NET 8.0 SDK

 .PostgreSQL 15+

 .RabbitMQ Server (via Docker recommended)

 .Redis Server (via Docker recommended)

 .Docker (for RabbitMQ and Redis)

 .pgAdmin (optional, for database management)

 .Postman or similar API testing tool

 .Visual Studio 2022 or VS Code with C# extension
 
 
 Required Packages

To build and run the project, install the following NuGet packages in the 
WellnessApi project using the Package Manager Console or dotnet add 
package command:

 .Microsoft.EntityFrameworkCore - Core EF functionality.

 .Microsoft.EntityFrameworkCore.Design - Tools for EF Core CLI.

 .Npgsql.EntityFrameworkCore.PostgreSQL - PostgreSQL provider for EF Core.

 .Microsoft.Extensions.Caching.StackExchangeRedis - Redis caching support.

 .RabbitMQ.Client - RabbitMQ client library for message queuing.

 .Microsoft.Core.Mvc.NewtonsoftJson - JSON serialization with Newtonsoft (optional, for better control).

 .Microsoft.Extensions.Logging.Console - Console logging support.
 

 Installation

1. Clone the Repository

git clone https://github.com/yourusername/WellnessApi.git
cd WellnessApi



 2. Set Up Docker Containers

Run RabbitMQ and Redis using Docker:

docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
docker run -d --name redis -p 6379:6379 redis:latest


3. Set Up the Database

Install PostgreSQL and create a database (e.g., WellnessDb).

Apply migrations to create tables:

dotnet ef database update --project WellnessApi --startup-project WellnessApi


Configuration

Copy appsettings.json.example to appsettings.json and update the connection strings:

{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=WellnessDb;Username=postgres;Password=yourpassword"
  },
  "RedisConnection": "localhost:6379",
  "RabbitMQConnection": "amqp://guest:guest@localhost:5672"
}

.Ensure the WellnessDbContext is correctly configured in Program.cs.


Running the Application

1.Build the solution:

dotnet build

2.Run the API:

dotnet run --project WellnessApi


API Endpoints
1. Create Challenge

 .URL: POST /api/challenges
 .Description: Create a new challenge.
 .Request Body:
{
  "name": "Run 10000 step atlest.",
  "startDate": "2025-10-01T00:00:00Z",
  "endDate": "2025-10-30T00:00:00Z",
  "goal": "complete atleast 4000 step in a day."
}
 .Response:
{
  "challengeId": "01997b9d-b303-7df5-9e42-647ba208d76f",
  "name": "Run 10000 step atlest.",
  "startDate": "2025-10-01T00:00:00Z",
  "endDate": "2025-10-30T00:00:00Z",
  "goal": "complete atleast 4000 step in a day.",
  "createdDate": "2025-09-24T12:05:56.5783386Z"
}


2. Submit Progress
 .URL: POST /api/challenges/{challengeId}/progress
 .Description: Submit progress for a participant in a challenge.
 .Request Body:
 {
  "challengeId": "01997b9d-b303-7df5-9e42-647ba208d76f",
  "participantId": "550e8400-e29b-41d4-a716-446655440000",
  "progressValue": "15.0",
  "timestamp": "2025-09-24T15:00:00Z"
}
 .Response:
 {
  "success": true,
  "message": "Progress submitted"
}


3. Get Leaderboard

 .URL: GET /api/challenges/{challengeId}/leaderboard
 .Description: Get the top progress leaderboard for a challenge.
 .Response:
 [
  {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "totalProgress": 15.0
  }
]


4. Get Active Challenges for User

 .URL: GET /api/users/{userId}/challenges/active
 .Description: Get a list of active challenges for the specified user.
 .Response:
 []


Database Schema

 .Participants: participantid (PK), username, firstname, lastname

 .Challenges: challengeid (PK), name, startdate, enddate, goal, createddate

 .ProgressEntries: progressid (PK), challengeid (FK), participantid (FK), progressvalue, createddate
 
 
 Contributing

 .Fork, branch, commit, and submit a PR. 
 
 License

 .MIT License. See LICENSE. 