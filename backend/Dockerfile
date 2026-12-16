FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/src/SchoolHub.Api/SchoolHub.Api.csproj src/SchoolHub.Api/
COPY backend/src/SchoolHub.Infrastructure/SchoolHub.Infrastructure.csproj src/SchoolHub.Infrastructure/
COPY backend/src/SchoolHub.Application/SchoolHub.Application.csproj src/SchoolHub.Application/
COPY backend/src/SchoolHub.Domain/SchoolHub.Domain.csproj src/SchoolHub.Domain/

RUN dotnet restore src/SchoolHub.Api/SchoolHub.Api.csproj


COPY ./backend/src ./src
RUN dotnet publish src/SchoolHub.Api/SchoolHub.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER app

ENTRYPOINT [ "dotnet", "SchoolHub.Api.dll" ]