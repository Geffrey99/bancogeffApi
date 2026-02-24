# bancogeff
Prueba técnica previa a la entrevista-BancoGeff-Api 
MI API REST desarrollada en .NET 8 

Tecnologías utilizadas ok__
.NET 8  // Entity Framework Core // SQLite //Swagger

*****Cómo ejecutar el proyecto*****
-Clonar el repositorio
-Ejecutar el comando:
-dotnet restore
-dotnet run
-Acceder a:
-https://localhost:xxxx/swagger


*****Endpoints disponibles***** 
***GET /api/movimientos
Permite obtener movimientos con filtros opcionales:
fechaInicio
fechaFin
categoria
page
pageSize


***GET /api/movimientos/resumen
Devuelve un resumen de:
Total de movimientos
Total ingresos
Total gastos


********** La API permite:
+Listar movimientos con filtros dinámicos por fecha y categoría
+Implementar paginación
+Obtener un resumen agregado de ingresos y gastos
Por otro lado he separado la entidad de base de datos del modelo de respuesta usando DTOs para mantener una arquitectura limpia,
También implementé un middleware global para manejo centralizado de errores y añadí un seed inicial de datos para facilitar pruebas. 

Zambrano Zambrano, Geffrey. 
