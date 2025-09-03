# ChatSolution (CQRS + RabbitMQ)
This is a generated skeleton implementing the requirements requested: a chat web app (SignalR), a decoupled bot that consumes stock requests and posts chat messages via RabbitMQ, and CQRS for commands using MediatR.

Run locally:
- Start RabbitMQ (e.g. `docker compose up -d rabbitmq` with env vars in a .env file)
- From `src/Chat.Web` run `dotnet run`
- From `src/Chat.Bot` run `dotnet run`
- Open the web app, login as alice@example.com / Pass!123 and bob@example.com / Pass!123 in two browser windows.

Files were created to be a good starting point; you may need to `dotnet restore` in each project before running.
