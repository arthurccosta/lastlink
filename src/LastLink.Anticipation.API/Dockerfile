FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/LastLink.Anticipation.Domain/*.csproj LastLink.Anticipation.Domain/
COPY src/LastLink.Anticipation.Application/*.csproj LastLink.Anticipation.Application/
COPY src/LastLink.Anticipation.Infrastructure/*.csproj LastLink.Anticipation.Infrastructure/
COPY src/LastLink.Anticipation.API/*.csproj LastLink.Anticipation.API/
RUN dotnet restore LastLink.Anticipation.API/LastLink.Anticipation.API.csproj

COPY src/ .
RUN dotnet publish LastLink.Anticipation.API/LastLink.Anticipation.API.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "LastLink.Anticipation.API.dll"]
