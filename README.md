# Matchmaking-Test
Matchmaking solution for backend with usage of Kafka, Redis, Docker

Requirements:
> 1. Installed Docker
> 2. Cloned repo

How to run:
1. From Terminal/Command Promt (cmd,exe) move inside 
`DockerSetup` folder of cloned repo
2. Run command:
First time:
 `docker compose up -d --build`
Next times:
   `docker compose up -d`

If there is no issues you can test service with next command 
**To add player for matchmaking:**

    curl -i -X POST http://localhost:5000/match/lookup -H 'Content-Type: application/json' -d '{"UserId":"u17","Query":"any"}'
   Where
> localhost

address of server with running Matchmaking.Service instance
>5000

Port of service for communication. Can be changed inside `config.json`, which located here:
`DockerSetup/service/`

`match/lookup`- API address to make a request for matchmaking. Required Post method.

> UserId

  id of user, who sent match search request

**To retrieve match information:**

    curl -X POST "http://localhost:5000/match/info" -H "Content-Type: application/json" -d '{"UserId":"u17"}'

Where
> localhost

address of server with running Matchmaking.Service instance
>5000

Port of service for communication. Can be changed inside `config.json`, which located here:
`DockerSetup/service/`

`match/info`- API address to make a request for matchmaking. Required Post method.

> UserId

  id of user, for who requested match information

To stop docker container:

    docker compose down
