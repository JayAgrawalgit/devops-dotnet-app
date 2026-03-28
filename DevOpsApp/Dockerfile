FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
COPY out .

ENV ASPNETCORE_URLS=HTTP://+:80

EXPOSE 80

ENTRYPOINT ["dotnet", "DevOpsApp.dll"]
