# GestionAcademica

Sistema de Gestión Académica - Academic Management System

Una aplicación web desarrollada en **ASP.NET Web Forms** (.NET Framework 4.7.2) para la gestión integral de instituciones académicas.

## 📋 Descripción

GestionAcademica es una solución empresarial para administrar todos los aspectos de una institución educativa, incluyendo estudiantes, docentes, asignaturas, grupos/clases, departamentos y usuarios del sistema.

## ✨ Características Principales

- **Gestión de Estudiantes**: Crear, actualizar, listar y eliminar información de alumnos
- **Gestión de Docentes**: Administración completa de profesores y su asignación a grupos
- **Gestión de Grupos**: Crear y organizar grupos/clases de estudiantes
- **Asignación de Asignaturas**: Vincular asignaturas a docentes y grupos
- **Gestión de Departamentos**: Organización departamental de la institución
- **Control de Usuarios**: Gestión de usuarios del sistema con autenticación
- **Autenticación Segura**: Forms-based authentication con protección contra accesos no autorizados
- **Interfaz Web Responsiva**: Interfaz moderna usando Bootstrap 5

## 🏗️ Arquitectura

El proyecto implementa una arquitectura de **N-capas (4 capas)** bien definida:

```
┌─────────────────────────────┐
│   PRESENTATION LAYER        │
│   (ASP.NET Web Forms UI)    │
│   - Default.aspx (Login)    │
│   - Index.aspx (Dashboard)  │
│   - WFAlumn.aspx            │
│   - WFTeacher.aspx          │
│   - WFUser.aspx, etc.       │
└──────────┬──────────────────┘
           │
┌──────────▼──────────────────┐
│   LOGIC LAYER               │
│   (Business Logic)          │
│   - AlumnLogic.cs           │
│   - TeacherLogic.cs         │
│   - UserLogic.cs, etc.      │
└──────────┬──────────────────┘
           │
┌──────────▼──────────────────┐
│   DATA LAYER                │
│   (Data Access/Persistence) │
│   - AlumnData.cs            │
│   - TeacherData.cs          │
│   - Persistence.cs, etc.    │
└──────────┬──────────────────┘
           │
┌──────────▼──────────────────┐
│   MODEL LAYER               │
│   (Entity/Domain Models)    │
│   - User.cs                 │
│   - Other domain entities   │
└──────────┬──────────────────┘
           │
┌──────────▼──────────────────┐
│   MySQL Database            │
│   (gestionacademica)        │
└─────────────────────────────┘
```

### Componentes

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| Presentación | `Presentation` | Interfaz web ASP.NET Web Forms |
| Lógica | `Logic` | Reglas de negocio |
| Datos | `Data` | Acceso a base de datos MySQL |
| Modelos | `Model` | Clases de entidad |

## 🛠️ Tecnología

- **Framework**: ASP.NET Web Forms (.NET Framework 4.7.2)
- **Lenguaje**: C#
- **Base de Datos**: MySQL
- **ORM/Acceso Datos**: ADO.NET
- **Frontend**: 
  - Bootstrap 5
  - HTML5
  - CSS3
  - JavaScript
- **Servidor**: IIS (Internet Information Services)

## 📋 Requisitos Previos

Antes de ejecutar la aplicación, asegúrate de tener instalado:

- **Visual Studio 2019 o superior** (Community, Professional, o Enterprise)
- **.NET Framework 4.7.2 o superior**
- **MySQL Server 5.7 o superior**
- **IIS (Internet Information Services)** habilitado en Windows
- **Git** para control de versiones

### Dependencias NuGet

Todas las dependencias están listadas en `packages.config` de cada proyecto:
- MySql.Data
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform
- Google.Protobuf
- BouncyCastle.Cryptography

## 🚀 Instalación y Configuración

### 1. Clonar el Repositorio

```bash
git clone https://github.com/anderson619/gestionAcademica.git
cd gestionAcademica
```

### 2. Configurar la Base de Datos

#### 2.1 Crear la Base de Datos MySQL

```sql
CREATE DATABASE gestionacademica;
USE gestionacademica;

-- Crear tablas necesarias
-- (Por favor, consulta el script de base de datos en la documentación)
```

#### 2.2 Configurar la Cadena de Conexión

Edita `Presentation/Web.config` con tus credenciales MySQL:

```xml
<connectionStrings>
    <add name="Conn" connectionString="server=YOUR_SERVER; database=gestionacademica; uid=YOUR_USER; password=YOUR_PASSWORD;" />
</connectionStrings>
```

**⚠️ IMPORTANTE**: Nunca hagas commit de credenciales reales. Usa `Web.config.example` como referencia.

### 3. Abrir el Proyecto en Visual Studio

1. Abre Visual Studio
2. Selecciona `File → Open → Project/Solution`
3. Navega a `proyectoGestionAcademica.sln`
4. Haz clic en `Open`

### 4. Restaurar Paquetes NuGet

```bash
# En Package Manager Console (View → Other Windows → Package Manager Console)
Update-Package -Reinstall
```

O a través de Visual Studio:
1. `Tools → NuGet Package Manager → Manage NuGet Packages for Solution`
2. Haz clic en `Restore`

### 5. Compilar la Solución

```bash
# En Package Manager Console
Build-Solution
```

O usa `Ctrl+Shift+B` en Visual Studio.

### 6. Configurar IIS (Recomendado para Producción)

1. Abre **IIS Manager**
2. Haz clic derecho en `Sites` → `Add Website`
3. Configura:
   - **Site name**: GestionAcademica
   - **Physical path**: Ruta del proyecto Presentation
   - **Port**: 80 (o el que prefieras)
4. Crea un **Application Pool** (.NET Framework 4.x)
5. Asigna el sitio al Application Pool creado

## ▶️ Ejecución

### Opción 1: Servidor de Desarrollo Visual Studio

1. En Visual Studio, selecciona el proyecto `Presentation` como proyecto de inicio
2. Presiona `Ctrl+F5` o `Debug → Start Without Debugging`
3. Se abrirá automáticamente en `http://localhost` (puerto varía)

### Opción 2: IIS

1. Configura el sitio según la sección "Configurar IIS"
2. Abre tu navegador y accede a `http://localhost` o la URL que hayas configurado

## 🔐 Autenticación

La aplicación incluye autenticación basada en formularios:

- **Página de login**: `Default.aspx`
- **Protección**: Los usuarios no autenticados son redirigidos a login
- **Sesión**: Se mantiene a través de cookies autenticadas
- **Logout**: Disponible en la página `Logout.aspx`

## 📊 Estructura de Carpetas

```
gestionAcademica/
├── Data/                      # Capa de Datos
│   ├── AlumnData.cs
│   ├── TeacherData.cs
│   ├── UserData.cs
│   ├── Persistence.cs
│   └── ...
├── Logic/                     # Capa de Lógica
│   ├── AlumnLogic.cs
│   ├── TeacherLogic.cs
│   ├── UserLogic.cs
│   └── ...
├── Model/                     # Capa de Modelos
│   └── User.cs
├── Presentation/              # Capa de Presentación (ASP.NET Web Forms)
│   ├── Default.aspx (Login)
│   ├── Index.aspx
│   ├── WFAlumn.aspx
│   ├── WFTeacher.aspx
│   ├── WFUser.aspx
│   ├── WFGroup.aspx
│   ├── WFSubject.aspx
│   ├── WTDepartment.aspx
│   ├── Main.Master
│   ├── Web.config
│   ├── Web.config.example
│   └── resources/             # CSS, JS, imágenes
├── packages/                  # Dependencias NuGet
├── .gitignore                 # Git ignore patterns
└── proyectoGestionAcademica.sln
```

## 🔧 Configuración Avanzada

### Variables de Entorno

Para mayor seguridad, puedes usar variables de entorno:

```csharp
// En tu código de Data Layer
string connString = Environment.GetEnvironmentVariable("GESTION_CONN_STRING");
```

### Web.config Transformations

Usa `Web.Debug.config` y `Web.Release.config` para diferentes configuraciones por entorno.

## 📝 Páginas Web Disponibles

| Página | URL | Descripción |
|--------|-----|-------------|
| Login | `Default.aspx` | Autenticación de usuarios |
| Dashboard | `Index.aspx` | Página principal |
| Alumnos | `WFAlumn.aspx` | Gestión de estudiantes |
| Docentes | `WFTeacher.aspx` | Gestión de profesores |
| Usuarios | `WFUser.aspx` | Gestión de usuarios del sistema |
| Grupos | `WFGroup.aspx` | Gestión de grupos/clases |
| Asignaturas | `WFSubject.aspx` | Gestión de cursos/materias |
| Departamentos | `WTDepartment.aspx` | Gestión departamental |
| Logout | `Logout.aspx` | Cierre de sesión |

## 🚨 Seguridad

- ✅ Credenciales de BD no están en version control (configuradas vía variables de entorno)
- ✅ `.gitignore` excluye archivos sensibles (Web.config, bin/, obj/, etc.)
- ✅ Autenticación Forms protege accesos no autorizados
- ✅ Separación clara de capas reduce vulnerabilidades

### Buenas Prácticas Aplicadas

1. **N-tier Architecture**: Separación clara de responsabilidades
2. **Credential Management**: Credenciales NO en código fuente
3. **Git Ignore**: Archivos sensibles y compilados excluidos
4. **.gitignore**: Cubre patrones de .NET Framework
5. **Example Files**: `Web.config.example` como plantilla

## 📚 Documentación Adicional

- [ASP.NET Web Forms Documentation](https://docs.microsoft.com/en-us/aspnet/web-forms/)
- [MySQL Connector/NET](https://dev.mysql.com/doc/connector-net/en/)
- [Bootstrap 5](https://getbootstrap.com/docs/5.0/)

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Haz un **Fork** del proyecto
2. Crea una rama para tu feature: `git checkout -b feature/mi-feature`
3. Commit tus cambios: `git commit -am 'Agrega mi feature'`
4. Push a la rama: `git push origin feature/mi-feature`
5. Abre un **Pull Request**

### Directrices de Código

- Sigue las convenciones de nombres de C# (.NET)
- Mantén la estructura de N-capas
- Documenta código complejo
- Incluye comments en lógica no obvia
- Prueba cambios antes de hacer commit

## 📄 Licencia

Este proyecto está bajo la licencia MIT. Ver el archivo `LICENSE` para más detalles.

## 👨‍💻 Autor

**Anderson** - [@anderson619](https://github.com/anderson619)

## 📧 Contacto y Soporte

Para preguntas, sugerencias o reportar bugs:
- Abre un **Issue** en GitHub
- Envía un **Pull Request** con tu solución

---

**Nota**: Este proyecto fue inicialmente desarrollado como un sistema académico y se ha puesto disponible en GitHub bajo mejores prácticas de seguridad y documentación.

Última actualización: 2026-03-13
