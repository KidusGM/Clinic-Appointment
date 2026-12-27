FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore ClinicAppointment.Api.csproj
RUN dotnet publish ClinicAppointment.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 80

ENTRYPOINT ["sh", "-c", "dotnet ClinicAppointment.Api.dll --urls http://0.0.0.0:${PORT:-80}"]
