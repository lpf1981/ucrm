FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY . ./

ENV ASPNETCORE_URLS=http://*:5001

EXPOSE 5001

ENTRYPOINT ["dotnet", "Umbrella.HttpApi.Host.dll"]
