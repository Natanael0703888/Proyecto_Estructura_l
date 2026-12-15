# Sistema de Reserva de Espacios de Estudio

Sistema de escritorio en C# WinForms para la gestión de reservas de espacios
de estudio (cabinas, cubículos y aulas) con distintos roles de usuario y
prioridades.

## Roles de usuario

| Rol | Prioridad |
|-----|-----------|
| Administrador | 0 |
| Docente | 1 |
| Estudiante con discapacidad | 2 |
| Estudiante | 3 |
| Invitado | 4 |

## Credenciales de administrador (demo)

- Usuario: `admind`
- Contraseña: `admin123`

## Requisitos

- Visual Studio 2019 o superior
- .NET Framework 4.7.2

## Cómo compilar y ejecutar

1. Abrir `SistemaReservaEspaciosEstudio.sln` en Visual Studio.
2. Compilar con `Ctrl + Shift + B`.
3. Ejecutar con `F5`.

## Estructura del proyecto

- `Clases/` — Modelo de dominio
- `Formularios/` — Interfaz de usuario
- `Properties/` — Configuración y recursos