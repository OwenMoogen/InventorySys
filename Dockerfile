# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /source

# copy csproj and restore as distinct layers
COPY *.sln .
COPY SMSv1/*.csproj ./SMSv1/
RUN dotnet restore

# copy everything else and build app
COPY SMSv1/. ./SMSv1/
WORKDIR /source/SMSv1
RUN dotnet publish -c release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
EXPOSE 5000
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "SMSv1.dll", "--urls", "http://*:5000"]