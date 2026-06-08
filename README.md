# CRUD sin Entity Framework — ADO.NET + SQLite

Proyecto de la **Unidad 6** de Programación 3 (2026). Es un CRUD completo de
`animales` hecho **a mano con ADO.NET** sobre **SQLite**, sin ningún ORM.

El objetivo no es que esta sea la forma definitiva de trabajar, sino la
contraria: **sentir el trabajo repetitivo y los riesgos** de hacer persistencia
cruda, para entender después qué nos resuelve **Entity Framework** (Unidad 7).

## Por qué SQLite

Para que sea fácil de levantar en cualquier máquina sin instalar un servidor de
base de datos. SQLite vive en **un solo archivo** (`animales.db`) que se crea
solo la primera vez que la app se conecta. El **modelo de conexión de ADO.NET**
(conexión, comando, parámetros, reader) es idéntico al de PostgreSQL o SQL
Server: solo cambian las clases del driver (`Sqlite*` en vez de `Npgsql*`).

## Cómo correrlo

Necesitás el **SDK de .NET 8**.

```bash
dotnet run
```

Abrí la URL que imprime la consola (por ejemplo `http://localhost:5xxx`) y vas
directo al listado de animales. La base `animales.db` se crea sola con una tabla
y unos datos de ejemplo la primera vez.

## Estructura

| Pieza | Archivo | Qué hace |
|---|---|---|
| Entidad | `Models/Animal.cs` | La clase tipada que representa una fila. |
| DTO | `Models/AnimalFormDto.cs` | Lo que el usuario carga en el formulario, con validación. |
| Repositorio | `Repositories/AnimalRepository.cs` | Todo el acceso a la base (CRUD a mano con ADO.NET). |
| Controller | `Controllers/AnimalesController.cs` | Las acciones MVC; traduce DTO ↔ entidad. |
| Vistas | `Views/Animales/*.cshtml` | Index, Details, Create, Edit, Delete. |
| Schema | `schema.sql` | Referencia del schema (la app lo aplica sola al arrancar). |

## Los tres "dolores" que justifican Entity Framework

1. **El mapeo manual** fila ↔ objeto, propiedad por propiedad, en cada lectura y
   escritura (ver `MapearAnimal` y los `INSERT`/`UPDATE`).
2. **El schema vive divorciado del código**: la tabla se define aparte de la
   clase `Animal` y mantenerlas sincronizadas es trabajo manual → migraciones.
3. **El boilerplate**: cada método del repositorio repite conexión, comando,
   parámetros y mapeo.

EF resuelve los tres: mapea solo, genera el schema con migraciones, y reduce el
CRUD a un par de líneas.
