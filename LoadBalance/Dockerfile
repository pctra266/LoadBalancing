# Giai đoạn 1: Build source code
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["LoadBalance.csproj", "./"]
RUN dotnet restore "LoadBalance.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "LoadBalance.csproj" -c Release -o /app/build
RUN dotnet publish "LoadBalance.csproj" -c Release -o /app/publish

# Giai đoạn 2: Tạo image để chạy (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "LoadBalance.dll"]