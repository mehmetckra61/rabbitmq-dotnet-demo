
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY RabbitMqDemo.Worker/RabbitMqDemo.Worker.csproj RabbitMqDemo.Worker/

RUN dotnet restore RabbitMqDemo.Worker/RabbitMqDemo.Worker.csproj

COPY RabbitMqDemo.Worker/ RabbitMqDemo.Worker/

RUN dotnet publish RabbitMqDemo.Worker/RabbitMqDemo.Worker.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "RabbitMqDemo.Worker.dll"]
