# Biblioteca API (ASP.NET Core y SQL Server)

API REST para administrar el catálogo de una biblioteca: libros, revistas, libros de colección, enciclopedias y periódicos. Guarda los datos en SQL Server y permite consultarlos, crearlos, actualizarlos y eliminarlos.



## Tecnologías
- C# / .NET 9
- ASP.NET Core Web API (controladores)
- SQL Server Express, con ADO.NET (`Microsoft.Data.SqlClient`) y consultas parametrizadas
- Patrón Repository con inyección de dependencias

## Endpoints

| Verbo | Ruta | Qué hace | Respuestas |
|-------|------|----------|------------|
| GET | `/materiales` | Lista todos los materiales | 200 |
| GET | `/materiales/{id}` | Devuelve un material | 200, 404 |
| POST | `/materiales` | Crea un material | 201, 409 si el código ya existe |
| PUT | `/materiales/{id}` | Actualiza un material | 204, 404, 409, 400 si se intenta cambiar el tipo |
| DELETE | `/materiales/{id}` | Elimina un material | 204, 404 |

Al ejecutar la API, la documentación interactiva está en /scalar. Conviene aclarar que usa Scalar versión 2.x porque el proyecto es .NET 9.

## Ejemplo: crear un libro

El campo `tipo` debe ir **primero** en el JSON y puede ser `Libro`, `Revista`, `LibroColeccion`, `Enciclopedia` o `Periodico`.

```json
{
  "tipo": "Libro",
  "titulo": "Dune",
  "codigo": "L-001",
  "autor": "Frank Herbert"
}
```

## Cómo ejecutarlo
1. Instala el SDK de .NET 9 y SQL Server Express.
2. Crea la base de datos y la tabla con este script:

```sql
CREATE DATABASE Biblioteca;
GO
USE Biblioteca;
GO
CREATE TABLE Materiales (
    Id  int IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR (200) NOT NULL CONSTRAINT CHK_Tipo CHECK (Tipo IN ('Libro', 'Revista', 'Periodico','LibroColeccion','Enciclopedia')),
    Codigo NVARCHAR(200) NOT NULL UNIQUE  CONSTRAINT CK_Materiales_Codigo_NoVacio CHECK (LEN(TRIM(Codigo)) > 0),
    Titulo NVARCHAR (200) NOT NULL CONSTRAINT CK_Materiales_Titulo_NoVacio CHECK (LEN(TRIM(Titulo)) > 0), 
    Autor NVARCHAR (200) NULL,
    NumeroEdicion int NULL,
    Volumen int NULL,
    Fecha DATE NULL
)
```

3. Revisa la cadena de conexión en `appsettings.json` (sección `ConnectionStrings`) y ajústala a tu servidor.
4. Ejecuta:

```
dotnet run
```

## Decisiones de diseño
- El controlador depende de la interfaz `IMaterialRepositorio`, no de SQL Server, así que se puede cambiar la base de datos sin tocar los endpoints.
- Los errores se responden con el código HTTP que corresponde (por ejemplo, 409 para un código duplicado) y no con un 500 genérico.
- La tabla impone restricciones (`UNIQUE` en el código y `CHECK` en el tipo) como segunda línea de defensa.

## Próximos pasos
Documentación con Swagger/OpenAPI, pruebas automáticas con xUnit, Entity Framework Core y autenticación con JWT.