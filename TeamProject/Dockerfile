# Этап 1: сборка в тяжёлом образе с SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Сначала только файл проекта: слой с пакетами кэшируется, пока они не изменились
COPY TeamProject.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# Этап 2: запуск в лёгком образе только с runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Папка для ключей шифрования cookie (том подключается в docker-compose.yml)
RUN mkdir -p /keys && chown $APP_UID /keys
# Не запускаем приложение от root
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "TeamProject.dll"]
