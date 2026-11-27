FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["SubscriberApi.Web/SubscriberApi.Web.csproj", "SubscriberApi.Web/"]

RUN dotnet restore "SubscriberApi.Web/SubscriberApi.Web.csproj"

COPY . .

RUN dotnet build "SubscriberApi.Web/SubscriberApi.Web.csproj" -c Release -o /app/build

WORKDIR /app/build

EXPOSE 8080

ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "SubscriberApi.Web.dll"]