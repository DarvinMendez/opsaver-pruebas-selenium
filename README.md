# OPSAVER — Pruebas automatizadas con Selenium

**Información y transparencia para una atención médica más segura.**

## Descripción del proyecto

OPSAVER es una aplicación web desarrollada con ASP.NET Core MVC que busca facilitar el acceso a información sobre profesionales de salud, centros médicos y experiencias de pacientes.

Este repositorio contiene la aplicación y un proyecto independiente de pruebas automatizadas desarrollado con Selenium WebDriver en C#.

## Funcionalidades de la aplicación

- Gestión de médicos.
- Gestión de clínicas.
- Gestión de pacientes.
- Gestión de reseñas.
- Moderación de reseñas.
- Inicio de sesión.

## Tecnologías utilizadas

### Aplicación
- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQL Server
- Bootstrap

### Automatización
- Selenium WebDriver 4.54.0
- C#
- .NET 10
- Microsoft Edge

### Herramientas
- Visual Studio
- SQL Server Management Studio
- Git y GitHub

## Estructura del proyecto

```text
OPSAVER/
├── Controllers/
├── Data/
├── Database/
│   └── Scripts/
├── Evidencias/
│   ├── LOGIN-01.png
│   ├── LOGIN-02.png
│   ├── LOGIN-03.png
│   ├── MEDICO-01.png
│   ├── ...
│   └── ReporteSelenium.html
├── Migrations/
├── Models/
├── Properties/
├── Views/
├── wwwroot/
├── opsaver.SeleniumTests/
│   ├── Program.cs
│   └── opsaver.SeleniumTests.csproj
├── opsaver.csproj
├── opsaver.slnx
└── README.md
```

## Requisitos previos

- Windows.
- .NET SDK 10.
- SQL Server.
- SQL Server Management Studio (SSMS).
- Microsoft Edge.
- Visual Studio (opcional, para trabajar con la solución).

## Instalación y configuración

### 1. Clonar el repositorio

Clonar este repositorio desde GitHub y entrar en su directorio.

### 2. Configurar la base de datos

En SQL Server Management Studio, ejecutar los scripts ubicados en `Database/Scripts` en el siguiente orden:

1. `01_CreateDatabase.sql`
2. `02_CreateLogin.sql`
3. `03_CreateDatabaseUser.sql`
4. `04_InitialCreate.sql`
5. `05_AgregarClinicas.sql`
6. `06_AgregarPacientes.sql`
7. `07_AgregarResenas.sql`

En `02_CreateLogin.sql`, sustituir `REEMPLAZAR_LOCALMENTE` por una contraseña propia antes de ejecutarlo.

### 3. Configurar la conexión

Crear un archivo `appsettings.Local.json` en la raíz del proyecto:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=OPSAVER;User Id=opsaver_app;Password=TU_CONTRASEÑA;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

Sustituir los valores de conexión según la configuración local de SQL Server.

Este archivo contiene información local y no debe publicarse en GitHub.

### 4. Preparar la aplicación

Desde la terminal, ejecutar:

```powershell
dotnet restore
dotnet build
```

Abrir `opsaver.slnx` en Visual Studio o ejecutar la aplicación mediante:

```powershell
dotnet run --project .\opsaver.csproj --launch-profile http
```

La aplicación debe estar disponible en:

```text
http://localhost:5062
```

## Ejecución de las pruebas automatizadas

### 1. Requisitos

Antes de ejecutar Selenium:

- La aplicación OPSAVER debe estar funcionando.
- La base de datos debe estar configurada.
- Debe existir un usuario de prueba válido para iniciar sesión.
- Microsoft Edge debe estar instalado.

### 2. Ejecutar las pruebas

Abrir una segunda terminal, desde la raíz del proyecto, y ejecutar:

```powershell
dotnet run --project .\opsaver.SeleniumTests\opsaver.SeleniumTests.csproj
```

El programa solicitará:

- Correo electrónico de prueba.
- Contraseña de prueba.

Las credenciales se introducen durante la ejecución y no necesitan almacenarse en el código fuente.

### 3. Resultados

Al finalizar, la aplicación de pruebas muestra:

- Identificador de cada escenario.
- Estado de aprobación o fallo.
- Total de pruebas ejecutadas.
- Cantidad de pruebas aprobadas.
- Cantidad de pruebas fallidas.

## Evidencias y reporte

Las evidencias se encuentran en la carpeta `Evidencias`.

Incluyen:

- Capturas de pantalla generadas automáticamente durante los escenarios.
- Reporte HTML con los resultados de la ejecución.

Para consultar el reporte, abrir:

```text
Evidencias/ReporteSelenium.html
```

## Escenarios automatizados

El proyecto contiene 13 escenarios de prueba:

| Módulo | Escenarios |
|---|---|
| Inicio de sesión | LOGIN-01 a LOGIN-03 |
| Médicos | MEDICO-01 a MEDICO-10 |
| **Total** | **13 escenarios** |

## Consideraciones

- Las pruebas utilizan datos de una base de datos local.
- Las credenciales deben configurarse localmente.
- Los resultados pueden variar según el estado de la base de datos y la configuración del entorno.
- Las capturas y el reporte corresponden a la ejecución documentada en la carpeta `Evidencias`.
## Repositorio

Repositorio público en GitHub:

https://github.com/DarvinMendez/opsaver-pruebas-selenium

Para obtener una copia local:

```bash
git clone https://github.com/DarvinMendez/opsaver-pruebas-selenium.git
```
