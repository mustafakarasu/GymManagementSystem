FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GymManagementSystem.sln", "./"]
COPY ["src/GymManagementSystem.Domain/GymManagementSystem.Domain.csproj", "src/GymManagementSystem.Domain/"]
COPY ["src/GymManagementSystem.Application/GymManagementSystem.Application.csproj", "src/GymManagementSystem.Application/"]
COPY ["src/GymManagementSystem.Infrastructure/GymManagementSystem.Infrastructure.csproj", "src/GymManagementSystem.Infrastructure/"]
COPY ["src/GymManagementSystem.Web/GymManagementSystem.Web.csproj", "src/GymManagementSystem.Web/"]
COPY ["tests/GymManagementSystem.Tests/GymManagementSystem.Tests.csproj", "tests/GymManagementSystem.Tests/"]
RUN dotnet restore "GymManagementSystem.sln"
COPY . .
RUN dotnet publish "src/GymManagementSystem.Web/GymManagementSystem.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GymManagementSystem.Web.dll"]
