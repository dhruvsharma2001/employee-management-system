# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY EmployeeManagementSystem.slnx .
COPY src/EMS.Domain/EMS.Domain.csproj src/EMS.Domain/
COPY src/EMS.Application/EMS.Application.csproj src/EMS.Application/
COPY src/EMS.Infrastructure/EMS.Infrastructure.csproj src/EMS.Infrastructure/
COPY src/EMS.API/EMS.API.csproj src/EMS.API/

RUN dotnet restore src/EMS.API/EMS.API.csproj

COPY . .

RUN dotnet publish src/EMS.API/EMS.API.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "EMS.API.dll"]
