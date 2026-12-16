FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY RabbitMqDemo.Api/RabbitMqDemo.Api.csproj RabbitMqDemo.Api/

RUN dotnet restore RabbitMqDemo.Api/RabbitMqDemo.Api.csproj

COPY RabbitMqDemo.Api/ RabbitMqDemo.Api/

RUN dotnet publish RabbitMqDemo.Api/RabbitMqDemo.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT [ "dotnet", "RabbitMqDemo.Api.dll" ]