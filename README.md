# Galeria-Musical-MAUI

Aplicación desarrollada con **.NET MAUI** para explorar y gestionar una galería musical multiplataforma (Android, iOS, Windows y macOS).

## 🎵 Descripción
Proyecto multiplataforma construido con C# y XAML enfocado en la visualización y organización de contenido musical (canciones, álbumes, artistas o pistas), aplicando navegación entre vistas, enlace de datos (Data Binding) y una interfaz adaptable.

## ✨ Funcionalidades
- Catálogo/galería de música en interfaz gráfica adaptable (`CollectionView` / `ListView`).
- Vista de detalle de cada elemento musical (título, artista/álbum, información adicional).
- Navegación entre páginas mediante Shell / NavigationPage.
- Gestión de datos y estado mediante modelos y servicios / ViewModels.
- Diseño responsivo con recursos compartidos en XAML (estilos, colores, fuentes).

## 🛠️ Tecnologías utilizadas
- C#
- .NET MAUI
- XAML
- Patrón MVVM / Data Binding
- Visual Studio 2022

## 📁 Estructura del proyecto
- `Models/` — Clases de modelo (canción, álbum, artista, etc.).
- `Views/` — Páginas XAML de la interfaz.
- `ViewModels/` — Lógica de presentación (si aplica).
- `Services/` — Acceso a datos o servicios de la aplicación.
- `Resources/` — Imágenes, fuentes, estilos y colores.
- `MauiProgram.cs` — Configuración e inyección de dependencias.
- `App.xaml` / `AppShell.xaml` — Punto de entrada y navegación.

## 🚀 Cómo ejecutar
1. Clona el repositorio:
   git clone https://github.com/elfhotel24/Galeria-Musical-MAUI.git
2. Abre la solución (`.sln`) en **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (MAUI)** instalada.
3. Restaura los paquetes NuGet.
4. Selecciona la plataforma destino (Windows Machine, Android Emulator, etc.).
5. Compila y ejecuta con F5.

También desde terminal:
   dotnet build
   dotnet run

## ⚠️ Notas
- Las carpetas de compilación (`bin/`, `obj/`), configuración local de Visual Studio (`.vs/`) y paquetes generados están excluidos mediante `.gitignore`.

## 👤 Autor
- GitHub: @elfhotel24
