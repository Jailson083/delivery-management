# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia csprojs (sem ../)
COPY DeliveryRental.Domain/DeliveryRental.Domain.csproj DeliveryRental.Domain/
COPY DeliveryRental.Application/DeliveryRental.Application.csproj DeliveryRental.Application/
COPY DeliveryRental.Infrastructure/DeliveryRental.Infrastructure.csproj DeliveryRental.Infrastructure/
COPY DeliveryRental.Api/DeliveryRental.Api.csproj DeliveryRental.Api/

# Restaura dependências
RUN dotnet restore DeliveryRental.Api/DeliveryRental.Api.csproj

# Copia o restante do código
COPY . .

# Publica
WORKDIR /src/DeliveryRental.Api
RUN dotnet publish DeliveryRental.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Etapa final (runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DeliveryRental.Api.dll"]

