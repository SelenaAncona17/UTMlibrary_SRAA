# Proyecto de Consola - Libros y Autores

Este es un programa de consola simple para gestionar libros y autores.

## Estructura del Proyecto

- **Core/**: Contiene las clases de entidad `Libro` y `Autor`.
- **Application/**: Contiene la lógica de la aplicación, incluyendo el `Program.cs`.

## Cómo compilar y ejecutar

Para compilar y ejecutar este proyecto, necesitarás tener instalado el SDK de .NET.

1.  **Crea un archivo de proyecto (.csproj):**

    Crea un archivo llamado `Application.csproj` en el directorio `Application` con el siguiente contenido:

    ```xml
    <Project Sdk="Microsoft.NET.Sdk">

      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net8.0</TargetFramework>
      </PropertyGroup>

      <ItemGroup>
        <ProjectReference Include="..\Core\Core.csproj" />
      </ItemGroup>

    </Project>
    ```

2.  **Crea un archivo de proyecto para Core:**

    Crea un archivo llamado `Core.csproj` en el directorio `Core` con el siguiente contenido:

    ```xml
    <Project Sdk="Microsoft.NET.Sdk">

      <PropertyGroup>
        <TargetFramework>net8.0</TargetFramework>
      </PropertyGroup>

    </Project>
    ```

3.  **Restaurar dependencias y ejecutar:**

    Abre una terminal en el directorio `Application` y ejecuta los siguientes comandos:

    ```bash
    dotnet restore
    dotnet run
    ```

    Esto restaurará las dependencias, compilará el proyecto y ejecutará la aplicación de consola.
