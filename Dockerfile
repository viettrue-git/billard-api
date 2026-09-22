# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY billard-api/BilliardManagement.sln ./
COPY billard-api/src/BilliardManagement.API/BilliardManagement.API.csproj src/BilliardManagement.API/
COPY billard-api/src/BilliardManagement.Application/BilliardManagement.Application.csproj src/BilliardManagement.Application/
COPY billard-api/src/BilliardManagement.Domain/BilliardManagement.Domain.csproj src/BilliardManagement.Domain/
COPY billard-api/src/BilliardManagement.Infrastructure/BilliardManagement.Infrastructure.csproj src/BilliardManagement.Infrastructure/
COPY billard-api/src/BilliardManagement.Shared/BilliardManagement.Shared.csproj src/BilliardManagement.Shared/
# Chi restore rieng project API va cac project no tham chieu.
# Khong restore ca solution: solution con chua project test, ma test khong duoc copy vao image.
RUN dotnet restore src/BilliardManagement.API/BilliardManagement.API.csproj

COPY billard-api/src/ src/
RUN dotnet publish src/BilliardManagement.API/BilliardManagement.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "BilliardManagement.API.dll"]
