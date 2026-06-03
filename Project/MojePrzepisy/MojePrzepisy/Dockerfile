FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MojePrzepisy/MojePrzepisy.csproj", "MojePrzepisy/"]
RUN dotnet restore "MojePrzepisy/MojePrzepisy.csproj"
COPY . .
WORKDIR "/src/MojePrzepisy"
RUN dotnet publish "MojePrzepisy.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /app
COPY --from=build /app/publish .

RUN mkdir -p /app/data && chmod 777 /app/data
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080
ENTRYPOINT ["dotnet", "MojePrzepisy.dll"]