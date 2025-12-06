FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ../../src/Net8Aws.MergeHandler/Net8Aws.MergeHandler.csproj ./Net8Aws.MergeHandler/
RUN dotnet restore ./Net8Aws.MergeHandler/Net8Aws.MergeHandler.csproj
COPY ../../src/Net8Aws.MergeHandler/ ./Net8Aws.MergeHandler/
RUN dotnet publish ./Net8Aws.MergeHandler/Net8Aws.MergeHandler.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Net8Aws.MergeHandler.dll"]