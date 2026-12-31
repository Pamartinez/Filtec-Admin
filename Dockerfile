# Versiones fijas, no sdk:10.0 / aspnet:10.0: esos tags flotan a "lo ultimo de hoy", asi que el
# mismo commit compilaria distinto segun el dia. Subirlas es un cambio deliberado, no un accidente.
FROM node:24.4.0-bookworm-slim AS node

FROM mcr.microsoft.com/dotnet/sdk:10.0.400 AS build
# El publish compila las paginas de React y Vue con npm.
COPY --from=node /usr/local/bin/node /usr/local/bin/
COPY --from=node /usr/local/lib/node_modules /usr/local/lib/node_modules
RUN ln -s ../lib/node_modules/npm/bin/npm-cli.js /usr/local/bin/npm
WORKDIR /src

# Solo los .csproj primero para que la capa de restore quede en cache. Agregar un proyecto
# nuevo bajo src/ es agregar una linea aqui.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/Filtec.Admin/Filtec.Admin.csproj                           src/Filtec.Admin/
COPY src/Filtec.Converters/Filtec.Converters.csproj                 src/Filtec.Converters/
COPY src/Filtec.Data.Interface/Filtec.Data.Interface.csproj         src/Filtec.Data.Interface/
COPY src/Filtec.Data.Json/Filtec.Data.Json.csproj                   src/Filtec.Data.Json/
COPY src/Filtec.Data.Sql/Filtec.Data.Sql.csproj                     src/Filtec.Data.Sql/
COPY src/Filtec.Library/Filtec.Library.csproj                       src/Filtec.Library/
COPY src/Filtec.Models/Filtec.Models.csproj                         src/Filtec.Models/
COPY src/Filtec.Services/Filtec.Services.csproj                     src/Filtec.Services/
COPY src/Filtec.Services.Interface/Filtec.Services.Interface.csproj src/Filtec.Services.Interface/

RUN dotnet restore src/Filtec.Admin/Filtec.Admin.csproj

COPY src/ src/

# Sin --no-restore, a proposito. Con el restore hecho arriba cuando solo existian los .csproj, un
# publish --no-restore no registra los static web assets del framework: wwwroot/_framework queda
# vacio, /_framework/blazor.web.js da 404 y la pagina sale en blanco sin un solo error en el log.
# El restore de aqui es barato porque los paquetes ya estan en la capa anterior.
RUN dotnet publish src/Filtec.Admin/Filtec.Admin.csproj -c Release -o /app

# No usar Alpine ni InvariantGlobalization: la app construye un CultureInfo("es-CR") y necesita ICU.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.11
WORKDIR /app
COPY --from=build /app ./

# Antes del USER, o la app no-root no puede escribir y los volumenes heredan dueño root.
RUN mkdir -p /app/Logs /app/keys /app/DataBase && chown -R $APP_UID:$APP_UID /app/Logs /app/keys /app/DataBase

USER $APP_UID
ENTRYPOINT ["dotnet", "Filtec.Admin.dll"]
