# Используем официальный образ SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем csproj и восстанавливаем зависимости
COPY tcp_server.csproj .
RUN dotnet restore

# Копируем весь код и собираем приложение
COPY . .
RUN dotnet publish -c Release -o /app

# Финальный образ – только runtime
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .

# Открываем порт, который слушает сервер
EXPOSE 13000

# Запускаем сервер
ENTRYPOINT ["dotnet", "MyTcpServer.dll"]