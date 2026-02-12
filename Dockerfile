FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["BetssonChallenge.csproj", "./"]
RUN dotnet restore "BetssonChallenge.csproj"
COPY . .
RUN dotnet build "BetssonChallenge.csproj" -c Release -o /app/build

FROM build AS test
WORKDIR /app
COPY --from=build /src .

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

RUN dotnet tool install --global SpecFlow.Plus.LivingDoc.CLI
ENV PATH="${PATH}:/root/.dotnet/tools"

ENTRYPOINT ["sh", "-c", "dotnet test --logger:console;verbosity=normal && livingdoc test-assembly bin/Debug/net7.0/BetssonChallenge.dll -t bin/Debug/net7.0/TestExecution.json --output /app/reports/LivingDoc.html"]
