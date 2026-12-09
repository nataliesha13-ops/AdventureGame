# Matriz de trazabilidad de requisitos

Fuente: Game Design Document v1.7.0. “Implementado” describe el comportamiento presente en el código; las referencias de prueba identifican verificaciones automatizadas. La demostración completa del capstone también requiere el recorrido manual documentado en [README.md](README.md).

| ID | Estado | Evidencia de implementación | Verificación |
|---|---|---|---|
| AGB-FR-001 | Implementado | `Game` crea y conecta seis habitaciones | `CoreTests` |
| AGB-FR-002 | Implementado | `Game.DescribeRoom`, `LookCommand` | Pruebas de oscuridad y recorrido |
| AGB-FR-003 | Implementado | `Player.TryMove`, `Door` | Recorrido ganador; puertas |
| AGB-FR-004 | Implementado | `Player.TryMove` | `CoreTests` |
| AGB-FR-005 | Implementado | `Room.IsDark`, `Program.HasLight`, `Game.DescribeRoom` | Pruebas de luz y Grue |
| AGB-FR-006 | Implementado | Validación en `Game.ProcessCommand` antes de `ICommand.Execute` | Pruebas de acción fatal, excepciones y sintaxis |
| AGB-FR-007 | Implementado | `Lamp.Toggle`, `Lamp.TryUse` | Pruebas de reactivación y lámpara colocada |
| AGB-FR-008 | Implementado | `Room.Items` | Pruebas de transferencia |
| AGB-FR-009 | Implementado | `Player.TryTake`, `TakeCommand` | Pruebas de recorrido e inventario |
| AGB-FR-010 | Implementado | `Player.Inventory`, `InventoryCommand` | Pruebas de inventario |
| AGB-FR-011 | Implementado | `Player.TryDrop`, `DropCommand` | Pruebas de transferencia |
| AGB-FR-012 | Implementado | `Item.TryUse`, `UseCommand` | Recorrido ganador |
| AGB-FR-013 | Implementado | `Lamp`, `Potion`, `Weapon` | Pruebas de poción y arma |
| AGB-FR-014 | Implementado | `Door`, `TreasureChest` | Recorrido ganador y cofre |
| AGB-FR-015 | Implementado | Coincidencia por referencia de llave en `Door` y `TreasureChest` | Recorrido ganador |
| AGB-FR-016 | Implementado | `IOpenable`, `OpenCommand` | Pruebas de puerta y cofre |
| AGB-FR-017 | Implementado | `IInteractable`, `Lever`, `InteractCommand` | Recorrido ganador |
| AGB-FR-018 | Implementado | `Room.Creatures` | Pruebas de Goblin |
| AGB-FR-019 | Implementado | `Creature`, `Grue`, `Goblin` | Pruebas de oscuridad y Goblin |
| AGB-FR-020 | Implementado | `Player.ReceiveGoblinAttack`, `Room.FindGuard` | Pruebas de herida y derrota |
| AGB-FR-021 | Implementado | `TreasureChest`, `Room.PlaceChest` | Prueba del recorrido ganador |
| AGB-FR-022 | Implementado | `TreasureChest.TryOpen` libera la referencia de Treasure | Pruebas de cofre |
| AGB-FR-023 | Implementado | `Game.ProcessCommand` deriva victoria de `Player.Carries(Treasure)` | Pruebas de victoria y salida anticipada |
| AGB-FR-024 | Implementado | `HealthState`, `Game.ProcessCommand` | Pruebas de Grue y segundo ataque |
| AGB-FR-025 | Implementado | `QUIT` en `Game.ProcessCommand` | Prueba de cofre abierto y salida |
| AGB-RULE-001 | Implementado | Colecciones encapsuladas en `Room` y `Player`; transferencias por referencia | Pruebas de identidad |
| AGB-RULE-002 | Implementado | `Player.TryTake`, `Player.TryDrop` | Pruebas de transferencia |
| AGB-RULE-003 | Implementado | Estado persistente en objetos del mundo | Recorrido ganador |
| AGB-RULE-004 | Implementado | Operaciones específicas y validación por capacidad | Pruebas de comandos |
| AGB-RULE-005 | Implementado | `IOpenable` y `Item.TryUse` polimórficos | Pruebas de puerta, cofre y objetos |
| AGB-NFR-001 | Implementado | Aplicación de consola en `Program` | Ejecución manual |
| AGB-NFR-002 | Implementado | Mensajes de comandos, combate y oscuridad | `CoreTests` |
| AGB-NFR-003 | Implementado | Validación estructural y feedback de fallos | Pruebas de comandos |
| AGB-NFR-004 | Implementado | Recorrido reproducible y escenarios alternos en `README.md` | `CoreTests` y demostración manual |
| AGB-NFR-005 | Implementado | Solución, proyectos y comandos de construcción en `README.md` | `dotnet build` y `dotnet test` |
| AGB-NFR-006 | Implementado | Narración contextual en `Game.DescribeGrueAttack` | Prueba de ataque del Grue |

## Cobertura automatizada

El conjunto xUnit comprueba conexiones y transferencias por identidad; rechazos sintácticos; precedencia del Grue, reactivación segura de lámpara y retirada; lámparas activas en habitaciones; recorrido ganador y no-victoria al abrir solo el cofre; derrota del Goblin; y el comando `MAP`.
