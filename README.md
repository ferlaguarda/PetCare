# PetCare

Aplicación de escritorio para administrar propietarios, mascotas, veterinarios y consultas. Usa C# y .NET 8, Windows Forms, ADO.NET y SQL Server Express.

## Proyectos

- PetCare.Entities: entidades del dominio.
- PetCare.DataAccess: acceso a SQL Server mediante consultas parametrizadas.
- PetCare.Business: operaciones de la aplicación.
- PetCare.WinForms: interfaz gráfica; sus formularios se pueden editar en el diseñador de Visual Studio.

## Requisitos

- Visual Studio 2022 o posterior con la carga de trabajo Desarrollo de escritorio con .NET.
- .NET 8 SDK.
- SQL Server Express con una instancia llamada SQLEXPRESS.

## Configurar la base de datos

1. Abrir SQL Server Management Studio y conectarse a .\SQLEXPRESS con autenticación de Windows.
2. Ejecutar Database/01_CreateDatabase.sql.
3. Ejecutar Database/02_CreateTablesAndSampleData.sql.

Los scripts crean las tablas y cargan un propietario, un veterinario y una mascota de ejemplo.

## Configurar la conexión

La aplicación lee PetCare.WinForms/conexion.txt desde la carpeta de ejecución. El archivo incluido apunta a:

    Data Source=.\SQLEXPRESS;Initial Catalog=PetCare;Integrated Security=True;TrustServerCertificate=True

Editar ese archivo si la instancia usa otro nombre. No guardar credenciales dentro del código fuente.

## Compilar y ejecutar

Abrir PetCare.sln en Visual Studio, seleccionar PetCare.WinForms como proyecto de inicio y ejecutar. También se puede compilar con:

    dotnet build PetCare.sln

La restauración requiere el paquete NuGet Microsoft.Data.SqlClient 5.2.1.

## Alcance inicial

Incluye ABM de propietarios, mascotas y veterinarios; registro y listado de consultas asociadas a una mascota y un veterinario.

No incluye cierre ni cancelación de consultas, reportes ni validaciones adicionales: quedan reservados para el parcial.