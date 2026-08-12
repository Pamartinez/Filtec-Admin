FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Solo los .csproj primero para que la capa de restore quede en cache. Agregar un proyecto
# nuevo bajo src/ es agregar una linea aqui.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/Filtec.Admin/Filtec.Admin.csproj                           src/Filtec.Admin/
COPY src/Filtec.Converters/Filtec.Converters.csproj                 src/Filtec.Converters/
COPY src/Filtec.Data.Interface/Filtec.Data.Interface.csproj         src/Filtec.Data.Interface/
COPY src/Filtec.Data.Sql/Filtec.Data.Sql.csproj                     src/Filtec.Data.Sql/
COPY src/Filtec.Library/Filtec.Library.csproj                       src/Filtec.Library/
COPY src/Filtec.Models/Filtec.Models.csproj                         src/Filtec.Models/
COPY src/Filtec.Services/Filtec.Services.csproj                     src/Filtec.Services/
COPY src/Filtec.Services.Interface/Filtec.Services.Interface.csproj src/Filtec.Services.Interface/

RUN dotnet restore src/Filtec.Admin/Filtec.Admin.csproj

COPY src/ src/
RUN dotnet publish src/Filtec.Admin/Filtec.Admin.csproj -c Release -o /app --no-restore

# No usar Alpine ni InvariantGlobalization: la app construye un CultureInfo("es-CR") y necesita ICU.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./

# Antes del USER, o la app no-root no puede escribir y los volumenes heredan dueño root.
RUN mkdir -p /app/Logs /app/keys && chown -R $APP_UID:$APP_UID /app/Logs /app/keys

USER $APP_UID
ENTRYPOINT ["dotnet", "Filtec.Admin.dll"]
