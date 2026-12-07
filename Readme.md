# Mantel 0 — Backend (API REST)

API REST de **Mantel 0**, aplicación web orientada a reducir el desperdicio alimentario conectando establecimientos de hostelería con organizaciones sociales para la donación y recogida de excedentes gastronómicos.

---

## Stack tecnológico

- **Framework y lenguaje:** .NET 10 (ASP.NET Core) con C#
- **Base de datos:** Microsoft SQL Server 2022
- **Contenedores:** Docker y Docker Compose

---

## Arquitectura y reglas de negocio

- **Gestión de identidades:** Modelo de herencia 1:1 desde `Usuario` hacia `Hosteleria` y `Organizacion`, evitando campos nulos y separando permisos por rol.
- **Catálogo y oferta:** Gestión de `Plato` (productos elaborados) y `Lote_Despensa` (materias primas), apoyados en un catálogo de `Ingrediente` y su relación múltiple con `Alergeno` (`Tener_Alergenos`) y `Plato` (`Tener_Ingredientes`).
- **Control de stock:** Cada plato o lote dispone de `Cantidad_Inicial` y `Cantidad_Stock`. La API valida y descuenta el stock al confirmar un pedido, bloqueando nuevas reservas cuando llega a `0` (`Agotado`).
- **Pedidos:** Pedidos vinculados a una organización y a un único establecimiento de hostelería, desglosados en `Linea_Pedido_Plato` y `Linea_Pedido_Lote`.

---

## Estructura del repositorio

```text
Mantel-0-API/
├── Controllers/                     # Endpoints REST de la API
├── Enums/                           # Enumeraciones (roles, estados, etc.)
├── Models/                          # Entidades del modelo de datos
├── Repository/                      # Capa de acceso a datos (SQL Server)
├── Properties/                      # Configuración de lanzamiento en local
├── appsettings.json                 # Configuración general y cadena de conexión
├── appsettings.Development.json     # Configuración del entorno de desarrollo
├── createDbSqlServer.sql            # Script SQL de creación de BD con datos
├── Dockerfile                       # Definición de imagen Docker para la API
├── docker-compose.yaml              # Orquestación de la API y SQL Server 2022
├── Mantel-0-API.csproj              # Archivo de proyecto .NET
├── Mantel-0-API.http                # Peticiones HTTP para pruebas desde el IDE
├── Mantel-0.postman_collection.json # Colección de Postman con los endpoints
├── Program.cs                       # Punto de entrada, dependencias
├── .gitignore                       # Exclusión de bin/, obj/ y credenciales
└── Readme.md

```
---

## Arranque en local

### Requisitos previos

- [Docker](https://www.docker.com/) y Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/)

### Opción 1: Todo con Docker Compose

Levanta tanto la API (.NET 10) como la base de datos (SQL Server 2022) en contenedores conectados dentro de la misma red:

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/Mantel-0/Mantel-0-API
   cd Mantel-0-API
   ```

2. Construir y arrancar los contenedores:
   ```bash
   docker compose up --build -d
   ```
   - **API:** `http://localhost:9895/scalar` (puerto interno `8080`)
   - **SQL Server:** `localhost,8998` (puerto interno `1433`)

4. Para detener los contenedores y volumenes:
   ```bash
   docker compose down -v
   ```

---

### Opción 2: Base de datos en Docker (`docker run`) + API en local (.NET CLI)

Útil para desarrollar y depurar la API directamente desde tu IDE manteniendo SQL Server aislado en un contenedor:

1. Levantar el contenedor de SQL Server en el puerto `8998`:
   ```bash
   #Setup local db (Sql server)
    docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=yourStrong(!)Password" -p 8998:1433 -d mcr.microsoft.com/mssql/server:2019-CU21-ubuntu-20.04
   ```

2. Conectarse a la base de datos a través de [DBeaver](https://dbeaver.io/download/) o la extensión de SQL Server de Visual Studio Code y Ejecutar `createDbSqlServer.sql` contra `localhost,8998` usando el usuario `sa` y la contraseña `yourStrong(!)Password`.

3. Comprobar que `appsettings.json` apunta a la instancia local:
   ```json
   "ConnectionStrings": {
     "Mantel0": "Server=localhost,8998;Database=Mantel0;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=True;"
   }
   ```

4. Restaurar dependencias y ejecutar la API en local.


> **Nota:** No ejecutes los dos contenedores de SQL Server a la vez para evitar conflictos en el puerto `8998`.

---

## Pruebas de la API

- **Postman:** Importar el archivo `Mantel-0.postman_collection.json` incluido en la raíz del repositorio.
- **IDE (VS Code / Visual Studio):** Ejecutar directamente las peticiones definidas en `Mantel-0-API.http`.

---

## Equipo

<table align="center">
  <tr>
    <td align="center">
      <a href="https://github.com/NereaV04">
        <img src="https://github.com/NereaV04.png" width="100px;" style="border-radius: 50%" alt="Avatar Nerea"/><br />
        <sub><b>Nerea</b></sub>
      </a><br />
    </td>
    <td align="center">
      <a href="https://github.com/LauraLG2000">
        <img src="https://github.com/LauraLG2000.png" width="100px;" style="border-radius: 50%" alt="Avatar Laura"/><br />
        <sub><b>Laura</b></sub>
      </a><br />
    </td>
  </tr>
</table>