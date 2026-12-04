# AutoTech - Mantenimiento de vehículos

**Estudiante:** Mateo Topón  
**Curso:** Tercero A Matutina  
**Materia:** Programación Web 1  
**Actividad:** AD02

## Sobre el proyecto

Para este deber continué trabajando con el proyecto AutoTech, realizado en la actividad anterior. En esta ocasión desarrollé un CRUD de mantenimientos de vehículos utilizando C# y SQL Server.

El sistema permite registrar un mantenimiento, seleccionar la placa del vehículo, el tipo de servicio, la fecha, la hora, el kilometraje y su estado. También permite modificar y eliminar los registros.

## Desarrollo

Para organizar mejor el código utilicé la arquitectura de tres capas:

- **Presentación:** controladores, vistas y diseño de la página.
- **Negocio:** validación de los datos ingresados.
- **Datos:** conexión con SQL Server y consultas SQL.

Para el diseño de la página utilicé HTML, CSS, Bootstrap y JavaScript.

## Base de datos

Creé la base de datos AutoTechDB directamente desde SQL Server, sin utilizar migraciones. La base de datos contiene las siguientes tablas:

- Vehiculos
- TiposMantenimiento
- Mantenimientos

Los combobox de vehículos y servicios cargan la información directamente desde la base de datos.

El script de creación se encuentra en la carpeta SQL con el nombre AutoTechDB.sql.

## Cómo ejecutar el proyecto

1. Descargar el proyecto.
2. Ejecutar el archivo AutoTechDB.sql en SQL Server.
3. Abrir el proyecto en Visual Studio.
4. Configurar la conexión a SQL Server en appsettings.json con los datos del servidor local.
5. Restaurar el paquete Microsoft.Data.SqlClient si es necesario.
6. Ejecutar el proyecto con Ctrl + F5.

## Conclusión

Con este deber pude poner en práctica lo aprendido en clases sobre la arquitectura de tres capas, el manejo de consultas SQL desde C# y el funcionamiento de un CRUD conectado a una base de datos.

También aprendí a cargar los combobox desde SQL Server y a realizar validaciones antes de guardar los datos.
