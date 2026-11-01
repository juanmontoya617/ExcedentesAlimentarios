# Plataforma de Gestión y Redistribución de Excedentes Alimentarios

Solución web y API REST desarrollada en **.NET 10** bajo una arquitectura por capas y principios de diseño limpio. El sistema conecta a donantes de alimentos, organizaciones beneficiarias y administradores para registrar, reservar y trazar entregas de excedentes alimentarios de manera controlada y auditada.

---

##  Integrantes del Equipo

| # | Nombre Completo | Usuario de GitHub | Rol / Módulo Asignado |
| :-: | :--- | :--- | :--- |
| **1** | Juan Manuel Cataño Montoya | `juanmontoya617` | Arquitectura base, Seguridad, Identity y SeedDb |
| **2** | Jhon Jairo Valencia Mejía | `jhonjairo071612` | Gestión de Donantes y Sedes (`Establecimiento`) |
| **3** | Sebastián Herrera Restrepo | `sebastianhr77` | Inventario y Stock (`ExcedenteAlimentario`) |
| **4** | Santiago Ramírez Muñoz | `sramzm` | Transacciones y Entregas (`Solicitud`, `RegistroEntrega`) |
| **5** | Alex Geovanny Araujo Delgado | `geoAraujo23` | Clasificación y Catálogo (`CategoriaAlimento`) |

*Docente evaluador invitado como colaborador:* `@orlapez`

---

##  Arquitectura de la Solución

El proyecto sigue una separación clara de responsabilidades en tres proyectos:

* **`PlataformaExcedentesAlimentarios.API`**: Servicio ASP.NET Core Web API con Entity Framework Core, persistencia en SQL Server, autenticación/autorización con ASP.NET Core Identity, documentación interactiva en Swagger UI y sembrado automático de datos con `SeedDb`.
* **`PlataformaExcedentesAlimentarios.Shared`**: Biblioteca de clases de dominio cruzada que expone las entidades, enumerados de estado y reglas de validación (Data Annotations) sin acoplamiento a la base de datos.
* **`PlataformaExcedentesAlimentarios.WEB`**: Cliente web interactivo basado en Blazor Web App para el consumo y operación visual de la plataforma.

---

##  Modelo del Dominio

1. **`User`** (`IdentityUser<string>`): Extensión de identidad con nombres, apellidos y foto.
2. **`CategoriaAlimento`**: Familias de alimentos y sus condiciones de conservación obligatorias.
3. **`Establecimiento`**: Sedes y puntos donantes vinculados por NIT único y código de sede.
4. **`ExcedenteAlimentario`**: Lotes de alimentos disponibles, fechas límite de consumo y balance de stock.
5. **`Solicitud`**: Radicación y estado de los pedidos de beneficiarios.
6. **`DetalleSolicitud`**: Ítems y cantidades reservadas por solicitud (índice único compuesto por solicitud y excedente).
7. **`RegistroEntrega`**: Acta de entrega física y validación de entrega (relación 1:1 estricta con la solicitud).

---

##  Tecnologías Utilizadas

* **Framework:** .NET 10.0 (C# 14)
* **ORM:** Entity Framework Core 10
* **Motor de BD:** Microsoft SQL Server / LocalDB (`(localdb)\mssqllocaldb`)
* **Seguridad:** ASP.NET Core Identity con `IdentityRole<string>`
* **Documentación:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
* **Herramientas de pruebas:** Postman y Swagger UI

---

##  Flujo de Trabajo en Git (Feature Branch Workflow)

Para asegurar la trazabilidad individual y evitar conflictos en la rama principal, el equipo trabaja bajo el siguiente flujo:

1. **Rama principal protegida:** `main` contiene el código estable y compilable.
2. **Ramas de funcionalidad:** Cada integrante crea su rama desde `main`:
   * `feature/seguridad-seeddb`
   * `feature/establecimientos`
   * `feature/excedentes`
   * `feature/solicitudes-entregas`
   * `feature/categorias`
3. **Integración:** Todo cambio se somete a revisión mediante **Pull Request** antes de integrarse a `main`.


##  Enlace al video explicativo
https://youtu.be/S_Sp9t9ZPKc
