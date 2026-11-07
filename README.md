# Plataforma de Gestión y Redistribución de Excedentes Alimentarios

Solución web y API REST desarrollada en **.NET 10** bajo una
arquitectura por capas y principios de diseño limpio. El sistema conecta
a donantes de alimentos, organizaciones beneficiarias y administradores
para registrar, reservar y trazar entregas de excedentes alimentarios de
manera controlada y auditada.

------------------------------------------------------------------------

## Integrantes del equipo

  --------------------------------------------------------------------------------
        \#       Nombre completo    Usuario de GitHub   Rol / módulo asignado
  -------------- ------------------ ------------------- --------------------------
      **1**      Juan Manuel Cataño `juanmontoya617`    Arquitectura base,
                 Montoya                                Seguridad, Identity y
                                                        SeedDb

      **2**      Jhon Jairo         `jhonjairo071612`   Gestión de Donantes y
                 Valencia Mejía                         Sedes (`Establecimiento`)

      **3**      Sebastián Herrera  `sebastianhr77`     Inventario y Stock
                 Restrepo                               (`ExcedenteAlimentario`)

      **4**      Santiago Ramírez   `sramzm`            Transacciones y Entregas
                 Muñoz                                  (`Solicitud`,
                                                        `RegistroEntrega`)

      **5**      Alex Geovanny      `geoAraujo23`       Clasificación y Catálogo
                 Araujo Delgado                         (`CategoriaAlimento`)
  --------------------------------------------------------------------------------

*Docente evaluador invitado como colaborador:* `@orlapez`

------------------------------------------------------------------------

## Objetivo del sistema

Facilitar la gestión y redistribución de excedentes alimentarios
mediante una plataforma que permite administrar usuarios, categorías de
alimentos, establecimientos, excedentes disponibles, solicitudes y
registros de entrega.

La solución está compuesta por una API REST que centraliza la lógica y
el acceso a los datos, una biblioteca compartida de entidades y DTO, y
una aplicación web que consume los servicios de la API.

## Funcionalidades y módulos

De acuerdo con los controladores y páginas identificados en la solución,
el sistema incluye los siguientes módulos:

-   **Cuentas y autenticación:** registro, inicio de sesión y gestión de
    la sesión mediante ASP.NET Core Identity y tokens JWT.
-   **Categorías de alimentos:** administración del catálogo de
    categorías y sus condiciones de conservación.
-   **Establecimientos:** gestión de sedes y puntos donantes.
-   **Excedentes alimentarios:** administración de los lotes de
    alimentos disponibles, sus fechas y cantidades.
-   **Solicitudes:** gestión de las solicitudes de alimentos.
-   **Registros de entrega:** registro de las entregas asociadas al
    proceso de redistribución.

La disponibilidad de acciones específicas depende de los permisos y de
la implementación de cada módulo.

------------------------------------------------------------------------

## Arquitectura de la solución

El proyecto se divide en tres proyectos:

-   **`PlataformaExcedentesAlimentarios.API`**: servicio ASP.NET Core
    Web API. Gestiona los controladores, la persistencia con Entity
    Framework Core, la autenticación y autorización, Swagger y la
    inicialización de datos.
-   **`PlataformaExcedentesAlimentarios.Shared`**: biblioteca compartida
    que contiene entidades, DTO y enumeraciones utilizadas por la API y
    la aplicación web.
-   **`PlataformaExcedentesAlimentarios.WEB`**: aplicación web basada en
    Blazor que consume la API y presenta los módulos de la plataforma.

### Estructura del repositorio

``` text
PlataformaExcedentesAlimentarios/
│
├── PlataformaExcedentesAlimentarios.API/
│   ├── Controllers/
│   │   ├── AccountsController.cs
│   │   ├── CategoriasController.cs
│   │   ├── EstablecimientosController.cs
│   │   ├── ExcedentesAlimentariosController.cs
│   │   ├── RegistrosEntregaController.cs
│   │   └── SolicitudesController.cs
│   ├── Data/
│   │   ├── DataContext.cs
│   │   └── SeedDb.cs
│   ├── DTOs/
│   ├── Helpers/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Properties/
│   ├── wwwroot/
│   ├── appsettings.json
│   └── Program.cs
│
├── PlataformaExcedentesAlimentarios.Shared/
│   ├── DTOs/
│   │   ├── ChangePasswordDTO.cs
│   │   ├── LoginDTO.cs
│   │   ├── TokenDTO.cs
│   │   └── UserDTO.cs
│   ├── Entities/
│   │   ├── CategoriaAlimento.cs
│   │   ├── DetalleSolicitud.cs
│   │   ├── Establecimiento.cs
│   │   ├── ExcedenteAlimentario.cs
│   │   ├── RegistroEntrega.cs
│   │   ├── Solicitud.cs
│   │   └── User.cs
│   └── Enums/
│       ├── EstadoExcedente.cs
│       └── EstadoSolicitud.cs
│
└── PlataformaExcedentesAlimentarios.WEB/
    ├── Components/
    │   ├── Layout/
    │   │   ├── MainLayout.razor
    │   │   ├── NavMenu.razor
    │   │   └── ReconnectModal.razor
    │   ├── Pages/
    │   │   ├── Accounts/
    │   │   ├── Categorias/
    │   │   ├── Establecimientos/
    │   │   ├── Excedentes/
    │   │   ├── RegistrosEntrega/
    │   │   ├── Solicitudes/
    │   │   ├── Home.razor
    │   │   └── ...
    │   └── Shared/
    ├── Services/
    ├── wwwroot/
    │   ├── lib/
    │   ├── app.css
    │   ├── favicon.png
    │   └── index.html
    ├── _Imports.razor
    ├── App.razor
    ├── Routes.razor
    ├── appsettings.json
    └── Program.cs
```

------------------------------------------------------------------------

## Modelo del dominio

1.  **`User`** (`IdentityUser<string>`): extensión de Identity con
    nombres, apellidos y foto.
2.  **`CategoriaAlimento`**: familias de alimentos y sus condiciones de
    conservación obligatorias.
3.  **`Establecimiento`**: sedes y puntos donantes vinculados por NIT
    único y código de sede.
4.  **`ExcedenteAlimentario`**: lotes de alimentos disponibles, fechas
    límite de consumo y balance de stock.
5.  **`Solicitud`**: radicación y estado de los pedidos de
    beneficiarios.
6.  **`DetalleSolicitud`**: ítems y cantidades reservadas por solicitud.
7.  **`RegistroEntrega`**: acta de entrega física y validación de
    entrega.

------------------------------------------------------------------------

## Tecnologías utilizadas

-   **Framework:** .NET 10.0 (C# 14).
-   **Interfaz web:** Blazor.
-   **API:** ASP.NET Core Web API.
-   **ORM:** Entity Framework Core 10.
-   **Motor de base de datos:** Microsoft SQL Server.
-   **Seguridad:** ASP.NET Core Identity y autenticación JWT.
-   **Documentación de API:** Swagger / OpenAPI
    (`Swashbuckle.AspNetCore`).
-   **Herramientas de pruebas manuales:** Swagger UI y Postman.
-   **Control de versiones:** Git y GitHub.

------------------------------------------------------------------------

## Requisitos previos

Antes de ejecutar el proyecto, se requiere:

1.  **.NET SDK 10.0** instalado.
2.  **Microsoft SQL Server** instalado y en ejecución.
3.  **Visual Studio** con las herramientas de desarrollo de ASP.NET y
    web, o un editor compatible con .NET.
4.  **Git**, para clonar el repositorio.
5.  **Postman** (opcional), para probar los endpoints de la API.

Puedes comprobar la instalación del SDK desde una terminal:

``` bash
dotnet --version
```

La versión instalada debe corresponder con el SDK requerido por la
solución.

------------------------------------------------------------------------

## Configuración del entorno

### 1. Obtener el proyecto

Clona el repositorio desde GitHub:

``` bash
git clone <URL_DEL_REPOSITORIO>
```

Entra en la carpeta de la solución:

``` bash
cd PlataformaExcedentesAlimentarios
```

> Reemplaza `<URL_DEL_REPOSITORIO>` por la dirección real del
> repositorio del equipo.

### 2. Configurar la conexión a SQL Server

Abre el archivo `appsettings.json` del proyecto
**`PlataformaExcedentesAlimentarios.API`** y verifica la cadena de
conexión `DefaultConnection`.

Ejemplo de referencia:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PlataformaExcedentesAlimentariosDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Adapta `Server` al nombre de la instancia de SQL Server instalada en tu
equipo. Si utilizas autenticación SQL, configura la cadena de conexión
de acuerdo con las credenciales de tu entorno.

No compartas contraseñas ni credenciales personales en el repositorio.

### 3. Configuración de la dirección de la API

La aplicación WEB debe consumir la dirección HTTPS o HTTP en la que se
esté ejecutando la API.

Verifica la propiedad `BaseAddress` del `HttpClient` en `Program.cs` del
proyecto WEB y ajústala para que coincida con la dirección de la API en
tu equipo.

También verifica la política CORS configurada en `Program.cs` de la API.
Los orígenes permitidos deben coincidir con la dirección desde la que se
ejecuta la aplicación WEB.

------------------------------------------------------------------------

## Instalación y ejecución

### 1. Restaurar dependencias

Desde la carpeta que contiene la solución, ejecuta:

``` bash
dotnet restore
```

### 2. Compilar la solución

``` bash
dotnet build
```

Verifica que la compilación finalice correctamente antes de iniciar los
proyectos.

### 3. Ejecutar la API

Desde una terminal:

``` bash
dotnet run --project PlataformaExcedentesAlimentarios.API
```

La API utiliza la cadena `DefaultConnection` definida en su
`appsettings.json`.

**Migraciones y datos iniciales:** según la configuración actual de
`Program.cs`, al iniciar la API se ejecuta `context.Database.Migrate()`
para aplicar las migraciones pendientes y luego `SeedDb.SeedAsync()`
para inicializar los datos.

Por este motivo, SQL Server debe estar disponible y la cadena de
conexión debe ser válida antes de iniciar la API.

### 4. Consultar Swagger

Cuando la API esté en ejecución, utiliza la dirección HTTPS indicada en
la salida de la terminal o en el perfil de ejecución de Visual Studio y
agrega:

``` text
/swagger
```

Swagger permite consultar los endpoints disponibles y ejecutar
solicitudes HTTP. Para los endpoints protegidos, utiliza el botón
**Authorize** e ingresa el token JWT con el esquema Bearer, según la
configuración de autenticación de la API.

### 5. Ejecutar la aplicación WEB

En otra terminal, inicia el proyecto WEB:

``` bash
dotnet run --project PlataformaExcedentesAlimentarios.WEB
```

Abre en el navegador la dirección que indique la salida de ejecución de
la aplicación WEB.

También puedes establecer ambos proyectos como proyectos de inicio en
Visual Studio, si la configuración de la solución lo permite.

------------------------------------------------------------------------

## Guía de pruebas funcionales

Las siguientes verificaciones permiten comprobar manualmente el
funcionamiento general de la plataforma. Deben realizarse con la API y
la base de datos disponibles.

  -----------------------------------------------------------------------
  Módulo                              Verificación
  ----------------------------------- -----------------------------------
  Cuentas                             Registrar un usuario e iniciar
                                      sesión con credenciales válidas.

  Autenticación                       Comprobar el acceso a las
                                      operaciones protegidas y el
                                      comportamiento al cerrar sesión.

  Categorías                          Consultar el listado y probar las
                                      operaciones disponibles de
                                      creación, edición y eliminación.

  Establecimientos                    Consultar y probar las operaciones
                                      disponibles para gestionar
                                      establecimientos.

  Excedentes                          Consultar y probar las operaciones
                                      disponibles para gestionar
                                      excedentes alimentarios.

  Solicitudes                         Consultar y probar las operaciones
                                      disponibles para gestionar
                                      solicitudes.

  Registros de entrega                Consultar y probar las operaciones
                                      disponibles para registrar
                                      entregas.
  -----------------------------------------------------------------------

### Pruebas desde Swagger

1.  Inicia la API y abre Swagger.
2.  Identifica el controlador y el endpoint que deseas probar.
3.  Ejecuta primero las consultas disponibles (`GET`).
4.  Para operaciones que requieren autenticación, inicia sesión y copia
    el token JWT.
5.  Selecciona **Authorize** e ingresa el token con el formato Bearer
    solicitado.
6.  Prueba las operaciones de creación, actualización o eliminación con
    datos de prueba.
7.  Comprueba los códigos de respuesta y verifica los cambios en la base
    de datos.

### Pruebas desde la aplicación WEB

1.  Inicia la API y la aplicación WEB.
2.  Accede al sistema con un usuario de prueba.
3.  Recorre los módulos disponibles desde el menú lateral.
4.  Verifica que los listados carguen y que los formularios permitan
    realizar las operaciones implementadas.
5.  Comprueba los mensajes de validación y respuesta.
6.  Accede al perfil y prueba el cierre de sesión.

> Esta guía describe pruebas manuales. No representa la existencia de un
> proyecto de pruebas automatizadas.

------------------------------------------------------------------------

## Flujo de trabajo en Git (Feature Branch Workflow)

Para asegurar la trazabilidad individual y evitar conflictos en la rama
principal, el equipo trabaja bajo el siguiente flujo:

1.  **Rama principal:** `main` contiene el código integrado y estable.
2.  **Ramas de funcionalidad:** cada integrante trabaja en una rama
    propia creada a partir de `main`, por ejemplo:
    -   `feature/seguridad-seeddb`
    -   `feature/establecimientos`
    -   `feature/excedentes`
    -   `feature/solicitudes-entregas`
    -   `feature/categorias`
3.  **Integración:** los cambios se integran mediante Pull Request
    después de su revisión.

Comandos básicos para actualizar el repositorio y crear una rama:

``` bash
git checkout main
git pull origin main
git checkout -b nombre-de-la-rama
```

Para guardar y publicar los cambios:

``` bash
git add .
git commit -m "Descripción del cambio"
git push -u origin nombre-de-la-rama
```

------------------------------------------------------------------------

## Solución de problemas frecuentes

-   **Error de conexión a SQL Server:** comprueba que el servicio de SQL
    Server esté iniciado y que `DefaultConnection` utilice el nombre
    correcto de la instancia.
-   **Error al aplicar migraciones:** verifica que la base de datos sea
    accesible y que el usuario de conexión tenga permisos suficientes.
-   **Error de CORS:** confirma que el origen de la aplicación WEB esté
    incluido en la política `WebAssemblyPolicy` de la API.
-   **Error al consumir la API:** comprueba que el `BaseAddress`
    configurado en el proyecto WEB coincida con la dirección real de la
    API.
-   **Error de autenticación:** verifica que el token JWT sea válido y
    que la configuración `Jwt` de la API esté correctamente definida.

------------------------------------------------------------------------

## Enlace al video explicativo

https://youtu.be/S_Sp9t9ZPKc
