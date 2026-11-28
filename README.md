# Tienda Electrónica - Laboratorio III
Arquitectura N-Capas: Domain, Infrastructure, Business, WinForms. Entity Framework Core (code first).
Base de datos: SQL Server en Docker.

    docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Tienda_2026" -p 1433:1433 --name sqltienda -d mcr.microsoft.com/mssql/server:2022-latest

Usuario inicial: admin / admin123
Abrir TiendaElectronica.sln en Visual Studio 2022 (.NET 8) y ejecutar el proyecto WinForms.
