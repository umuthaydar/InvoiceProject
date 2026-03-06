FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HInvoice.sln ./
COPY src/Common/HInvoice.Common/HInvoice.Common.csproj                       src/Common/HInvoice.Common/
COPY src/Api/Core/HInvoice.Domain/HInvoice.Domain.csproj                     src/Api/Core/HInvoice.Domain/
COPY src/Api/Core/HInvoice.Application/HInvoice.Application.csproj           src/Api/Core/HInvoice.Application/
COPY src/Api/Infrastructure/HInvoice.Persistence/HInvoice.Persistence.csproj src/Api/Infrastructure/HInvoice.Persistence/
COPY src/Api/WebApi/HInvoice.API/HInvoice.API.csproj                         src/Api/WebApi/HInvoice.API/

RUN dotnet restore src/Api/WebApi/HInvoice.API/HInvoice.API.csproj

COPY src/ src/

RUN dotnet publish src/Api/WebApi/HInvoice.API/HInvoice.API.csproj \
    -c Release \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

RUN groupadd --system appgroup \
    && useradd --system --gid appgroup --no-create-home appuser \
    && chown -R appuser:appgroup /app

USER appuser
EXPOSE 5001

ENTRYPOINT ["dotnet", "HInvoice.API.dll"]