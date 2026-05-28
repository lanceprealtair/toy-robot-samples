# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ToyRobot.sln ./
COPY ToyRobotApp/ToyRobotApp.csproj ToyRobotApp/
COPY ToyRobotTests/ToyRobotTests.csproj ToyRobotTests/

# Copy all source code
COPY ToyRobotApp/ ToyRobotApp/
COPY ToyRobotTests/ ToyRobotTests/

# Restore, build, and test
RUN dotnet restore ToyRobot.sln
RUN dotnet build ToyRobot.sln -c Release --no-restore
RUN dotnet test ToyRobot.sln -c Release --no-build --verbosity normal

# Publish
RUN dotnet publish ToyRobotApp/ToyRobotApp.csproj -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ToyRobotApp.dll"]
