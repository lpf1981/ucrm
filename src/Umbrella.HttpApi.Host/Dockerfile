FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY . ./
COPY authserver.pfx /app/

ENV ASPNETCORE_URLS=https://*:6001
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/app/authserver.pfx
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=rt475k7sjizf

EXPOSE 6001

ENTRYPOINT ["dotnet", "Umbrella.HttpApi.Host.dll"]
