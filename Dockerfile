FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["SubscriberApi.Web/SubscriberApi.Web.csproj", "SubscriberApi.Web/"]
RUN dotnet restore "SubscriberApi.Web/SubscriberApi.Web.csproj"

COPY . .
RUN dotnet publish "SubscriberApi.Web/SubscriberApi.Web.csproj" \
	-c Release \
	-o /app/publish \
	--no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
RUN mkdir -p /app/logs && chown app:app /app/logs

USER app

EXPOSE 8080
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "SubscriberApi.Web.dll"]