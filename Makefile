restore:
	dotnet restore

build:
	dotnet build --no-restore

test:
	dotnet test --no-build

run:
	dotnet run --project src/BackendChallenge.Api

docker-build:
	docker build -t backend-challenge .

docker-run:
	docker run --rm -p 8080:8080 backend-challenge
