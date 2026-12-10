# Arquitectura y modelo de PetCare

## Dependencias

La solución mantiene cuatro proyectos y referencias en una sola dirección:

    PetCare.WinForms -> PetCare.Business -> PetCare.DataAccess -> PetCare.Entities

- Entities contiene las clases Owner, Pet, Veterinarian y Consultation.
- DataAccess conecta con SQL Server y ejecuta las consultas parametrizadas.
- Business ofrece los métodos usados por la interfaz.
- WinForms contiene MainForm y los formularios de cada módulo. Cada formulario tiene archivo .cs y .Designer.cs.

## Relaciones

- Un propietario puede tener varias mascotas.
- Una mascota pertenece a un propietario.
- Una consulta refiere una mascota y un veterinario.
- Una consulta almacena fecha y hora, motivo y observaciones.

## Operaciones implementadas

- Propietarios: crear, listar, modificar y eliminar.
- Mascotas: crear, listar, modificar y eliminar.
- Veterinarios: crear, listar, modificar y eliminar.
- Consultas: registrar y listar.

Las operaciones de consulta se limitan a registro y consulta del listado.

## Configuración y persistencia

PetCare.DataAccess usa Microsoft.Data.SqlClient y comandos con parámetros tipados. El texto de conexión se lee desde PetCare.WinForms/conexion.txt en la carpeta de ejecución; si el archivo no está, se usa la instancia local .\SQLEXPRESS con autenticación integrada.

Los scripts de Database crean la base PetCare y sus tablas. Las claves foráneas conservan las relaciones entre los datos.