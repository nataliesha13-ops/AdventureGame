# Adventure Game

Proyecto de consola para COMP2400, reconstruido siguiendo las lecciones 01–10 y el capstone. La solución separa el juego (`src/AdventureGame`) de las pruebas automatizadas (`tests/AdventureGame.Tests`).

## Requisitos

- .NET SDK 10.0
- Git

## Clonar, compilar y ejecutar

```powershell
git clone <URL-del-repositorio>
cd AdventureGame
dotnet restore AdventureGame.slnx
dotnet build AdventureGame.slnx --no-restore
dotnet test AdventureGame.slnx --no-build
dotnet run
```

La aplicación inicia en **Entrance**. Los comandos no distinguen mayúsculas de minúsculas:

| Comando | Uso |
|---|---|
| `GO <direction>` | `GO NORTH`, `GO SOUTH`, `GO EAST`, `GO WEST` |
| `LOOK` | Describe la habitación visible |
| `TAKE <item>` / `DROP <item>` | Transfiere un objeto entre el suelo y el inventario |
| `INVENTORY` | Muestra los objetos que llevas |
| `USE <item> [ON <target>]` | Usa una lámpara/poción o un arma contra un Goblin |
| `OPEN <object>` | Abre una puerta o el cofre con la llave compatible |
| `INTERACT <object>` | Activa la palanca |
| `MAP` | Muestra habitaciones, conexiones y estado de puertas |
| `QUIT` | Termina la partida |

## Recorrido ganador de demostración

Introduce estos comandos, uno por uno. El recorrido abre la puerta desbloqueada, ilumina Archive, recoge la llave correcta, activa la palanca, cura al jugador, derrota al Goblin y obtiene el tesoro:

```text
GO EAST
TAKE LAMP
USE LAMP
OPEN OAK DOOR
GO NORTH
TAKE IRON KEY
GO SOUTH
GO EAST
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
TAKE POTION
USE POTION
GO EAST
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE TREASURE
TAKE CHEST KEY
OPEN TREASURE CHEST
OPEN TREASURE CHEST
TAKE TREASURE
```

En Inner Hall, el primer `OPEN TREASURE CHEST` falla porque falta la llave y `TAKE TREASURE` confirma que sigue inaccesible. Con `TAKE CHEST KEY`, el cofre libera el mismo objeto Treasure una sola vez; el segundo OPEN no duplica el objeto y la victoria solo ocurre al tomarlo.

## Escenarios alternos

- **Retirada segura del Grue:** sin lámpara, abre Oak Door, entra en Archive y vuelve de inmediato con `GO SOUTH`.
- **Entrada oscura y salida voluntaria:** entra en Archive sin luz y ejecuta `QUIT`; el Grue no interrumpe QUIT.
- **Reactivar la lámpara en oscuridad:** entra en Archive llevando la lámpara apagada y ejecuta `USE LAMP`; `LOOK` permite inspeccionar después. Apagar la última luz es seguro durante ese comando; la siguiente acción no segura activa al Grue.
- **Derrota por Goblin:** llega a Workshop sin curarte ni usar el arma y ejecuta `GO EAST` dos veces.
- **Inventario y objetos:** en Gallery ejecuta `TAKE OLD COIN`, `TAKE COPPER RING`, `INVENTORY`, `DROP OLD COIN`, `LOOK` y `TAKE OLD COIN`.
- **Movimiento inválido:** en Entrance ejecuta `GO NORTH`; permaneces en Entrance.
- **Abandono voluntario:** ejecuta `QUIT`, incluso en una habitación oscura.
- **Mapa:** ejecuta `MAP` en una habitación iluminada.

## Diseño y responsabilidades

- `ICommand` y las clases de comando validan y ejecutan acciones; `Game` coordina el bucle, el peligro previo a la ejecución y las condiciones terminales.
- `Player` administra salud, movimiento e inventario; `Room` mantiene conexiones y objetos del mundo.
- `Item` y `Creature` son clases abstractas; Lamp, Potion, Weapon y Goblin aportan comportamiento polimórfico.
- `IOpenable` e `IInteractable` representan capacidades compartidas sin acoplar Door, TreasureChest y Lever a una jerarquía artificial.
- El cofre transfiere el objeto Treasure al cuarto al abrirse. La condición de victoria se deriva de que el jugador lleve esa misma referencia.

## Estructura

```text
AdventureGame.slnx
AdventureGame.csproj       Aplicación de consola (ejecutable desde la raíz)
src/AdventureGame/          Código fuente del juego
tests/AdventureGame.Tests/  Pruebas xUnit
RTM.MD                      Matriz de trazabilidad del GDD
```

## Ramas e historial

- `lesson-03-darkness-grue` y `lesson-04-command-refactoring` conservan los checkpoints previos.
- `feature/lessons-05-10-capstone` contiene la reconstrucción acumulativa y sus pruebas.
- `lesson-10-treasure-victory` conserva el checkpoint final de implementación.
- `main` integra el capstone, esta guía, el RTM y CI.

Estas ramas están en el repositorio local. No hay un remoto configurado; publica el repositorio en GitHub y configura su visibilidad antes de entregar el enlace del curso.
