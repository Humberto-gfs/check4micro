# Dockerfile — SessionApiMvcMySql
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SessionApiMvcMySql/SessionApiMvcMySql.csproj SessionApiMvcMySql/
RUN dotnet restore SessionApiMvcMySql/SessionApiMvcMySql.csproj
COPY . .
RUN dotnet publish SessionApiMvcMySql/SessionApiMvcMySql.csproj -c Release -o /app/out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/out ./
EXPOSE 8080
ENV MYSQL_HOST=db
ENV MYSQL_PORT=3306
ENV MYSQL_DB=ecommerce
ENV MYSQL_USER=appuser
ENV MYSQL_PASSWORD=appsecret
ENV REDIS_CONN=redis:6379
ENV SESSION_TTL_MINUTES=15
ENTRYPOINT ["dotnet", "SessionApiMvcMySql.dll"]
