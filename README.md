# Silksong Ultimate Mod

Proyecto de mod para Hollow Knight: Silksong usando BepInEx 5.4.23.4.

## Estado actual

- [x] Estructura inicial del plugin.
- [x] Menú en pantalla con tecla F4.
- [x] Pestañas Jugador, Combate, Rosarios y TPA.
- [x] Diagnóstico de tipos del juego para preparar integraciones seguras.
- [ ] Curación de una máscara por pulsación.
- [ ] Multiplicador de daño.
- [ ] Modificación de rosarios.
- [ ] Teletransporte mediante mapa.

**Importante:** las funciones de juego aparecen como pendientes hasta identificar y probar las clases/métodos reales de esta versión de Silksong. El menú inicial no altera partidas ni inventarios.

## Requisitos

- Windows x64.
- .NET SDK 8.
- BepInEx 5.4.23.4 instalado en la carpeta del juego.

## Compilar

Abre PowerShell en esta carpeta:

```powershell
.\build.ps1 -GameDir "C:\ruta\a\Hollow Knight Silksong"
```

El archivo generado estará en:

`bin\Release\netstandard2.1\SilksongUltimate.dll`

El parámetro debe apuntar a la carpeta que contiene `Silksong.exe`.

## Instalar

Copia `SilksongUltimate.dll` a:

`<carpeta del juego>\BepInEx\plugins\`

Inicia el juego y pulsa **F4**.

## Diagnóstico

Al iniciar, el plugin registra en `BepInEx\LogOutput.log` los tipos cuyo nombre contiene términos relacionados con Player, Hero, Health, Rosary o Currency. Esos nombres nos permitirán implementar las acciones reales sin asumir campos incorrectos.
