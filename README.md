# Leñador Adrian-Bot - Gestor de citas oficinas empleo Madrid

## Descripción
Aplicación de consola en .NET que permite solicitar cita previa en cualquier oficina de empleo de la Comunidad de Madrid, cubriendo tanto citas presenciales como telefónicas. El script guía al usuario paso a paso: código postal, selección de área (gestión de prestaciones o área de empleo), subárea (formación o trámites de la demanda), DNI, tipo de cita, oficina elegida, datos personales y verificación por código SMS.

## Características
- Interfaz en español, inglés, bable, andaluz, valenciano, euskera, alemán, marroquí y árabe (soporte de etiquetas en la consola).
- Guardado automático del código de cita en un archivo de texto en la carpeta de documentos.
- Selección de oficina por código postal.
- Posibilidad de elegir entre gestión de prestaciones o área de empleo.
- Opciones de formación dentro de la oficina o trámites de la demanda.
- Generación de código de cita único y confirmación.

## Requisitos
- .NET 8 (o superior) Runtime instalado.
- Visual Studio Code o Visual Studio (opcional).
- Conexión a red para posibles futuras integraciones con APIs reales.

## Cómo ejecutar
1. Clona o descarga este repositorio.
2. Abre una terminal en la carpeta `LeñadorAdrianBot`.
3. Ejecuta:
   ```bash
   dotnet run
   ```
4. Sigue las instrucciones en pantalla.

## Construir el ejecutable
Para crear un archivo ejecutable (`LeñadorAdrianBot.exe` en Windows, `LeñadorAdrianBot` en Linux/Mac):
```bash
dotnet publish -c Release -r win-x86 --self-contained true -o publish/win
```
Cambia `win-x86` por `osx-x64`, `osx-arm64`, `linux-x64`, etc., según la plataforma.

## Idiomas soportados
El menú principal y mensajes muestran el nombre del proyecto en español. Los mensajes de error y confirmación pueden ser fácilmente traducidos añadiendo recursos de lenguaje.

## Próximos pasos
- Integración con la API oficial de la Comunidad de Madrid para reservar citas reales.
- Interfaz gráfica (WPF / MAUI) para una experiencia más amigable.
- Almacenamiento seguro de DNI y datos personales.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Artefactos (según el proyecto)
- `*-linux-portable.zip` / `.tar.gz`: paquete portable para Linux (scripts/JAR/binarios incluidos cuando aplica).
- `*_all.deb` / `*_amd64.deb`: paquete Debian/Ubuntu.
- `*-windows-x64.zip`: ejecutable/paquete para Windows x64 (cuando aplica).
- `*-linux-x64.zip`, `*-linux-arm64.zip`, `*-linux-armhf.zip`: binarios Linux (cuando aplica).
- `*.jar`: ejecutable Java (requiere JRE 8+), opción ligera para equipos antiguos.

### Recomendaciones para equipos antiguos / bajos recursos
- Preferir el binario/script/ JAR más simple (menor RAM/CPU).
- En Linux usar `.deb` o el paquete portable `.tar.gz`.
- Evitar modos con historial completo o ejecución paralela masiva; usar opciones de límite cuando existan.
- No requiere GPU ni servicios en segundo plano.
