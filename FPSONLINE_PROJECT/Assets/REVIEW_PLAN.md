# Revision Tecnica Del Proyecto

## Resumen

Proyecto Unity con Photon PUN orientado a FPS multijugador. La base actual funciona como prototipo jugable, pero tiene debilidades importantes en autoridad de red, consistencia de gameplay, acoplamiento entre componentes y validacion.

El objetivo de este documento es dejar por escrito los puntos debiles principales y el plan recomendado para estabilizar el proyecto antes de seguir ampliando funcionalidades.

## Puntos Debiles Prioritarios

### Criticos

- La autoridad del dano, los impactos y las kills esta en el cliente que dispara. Eso hace posible el desync y facilita cheats.
- El combate usa `RpcTarget.AllBuffered` para aplicar dano, lo que puede dejar eventos historicos en buffer y producir efectos no deseados en clientes que entren mas tarde.
- Un jugador puede evitar dano al abrir el chat o el menu, porque la recepcion del impacto depende del estado local de input.
- Hay singletons acoplados a prefabs o componentes de jugador, lo que vuelve fragil la referencia global y puede apuntar al objeto equivocado en una partida real.

### Altos Y Medios

- El ownership local/remoto no esta blindado del todo. Scripts de input, arma, camara o control pueden quedar activos donde no corresponde.
- El flujo de sala, nombre de jugador y respawn es fragil y esta duplicado en varios puntos del codigo.
- La lista de salas no parece gestionar bien altas, bajas y actualizaciones completas.
- La UI de leaderboard y chat tiene trabajo repetitivo y poco escalable para crecer en numero de jugadores o mensajes.
- No hay una base minima de tests automatizados ni una verificacion tecnica clara fuera de la prueba manual en Unity.

## Plan Recomendado

### 1. Combate Y Red

- Mover la resolucion de dano y muerte a una autoridad clara por `PhotonView`, preferiblemente el objeto danado o el `MasterClient`.
- Eliminar `RpcTarget.AllBuffered` de todo lo relacionado con combate y revisar que solo quede bufferizado el estado que realmente deba persistir.
- Hacer que el tirador no decida la kill ni actualice el score final por su cuenta.
- Separar mejor efectos visuales locales de estado real de partida.

### 2. Ownership Y Prefabs

- Desactivar explicitamente en instancias remotas todos los componentes de input, camara, movimiento, armas y control local.
- Reducir dependencia de singletons montados sobre objetos de jugador.
- Mantener managers globales solo a nivel escena, con responsabilidad clara y ciclo de vida estable.

### 3. Salas Y UI

- Unificar el flujo de conexion, entrada a sala, asignacion de nombre y spawn inicial.
- Corregir la cache y actualizacion de la lista de salas para que refleje correctamente altas, bajas y cambios.
- Evitar reconstruir UIs completas en bucle cuando baste con actualizar datos puntuales.
- Revisar el chat para que no acumule historico innecesario ni dependa de RPCs bufferizados si no hace falta.

### 4. Validacion Y Tests

- Definir una lista corta de pruebas manuales repetibles para combate, respawn, scoreboard, cambio de arma y entrada tardia a la sala.
- Introducir una base minima de tests o checks donde tenga sentido, empezando por logica aislable y flujos propensos a romperse.
- Usar esta fase para asegurar que los cambios anteriores no generan regresiones visibles.

## Orden De Ejecucion

1. Corregir autoridad del combate y RPCs de dano.
2. Blindar ownership local/remoto y reducir acoplamiento en prefabs de jugador.
3. Estabilizar flujo de salas, spawn, nombres y listas de salas.
4. Optimizar UI de leaderboard y chat.
5. Dejar una capa minima de validacion y pruebas.

## Verificacion

- Comprobar que el archivo existe en `Assets/REVIEW_PLAN.md`.
- Abrir el archivo desde el proyecto y verificar que el contenido coincide con el diagnostico acordado.
- Confirmar que el orden de trabajo queda claro para una siguiente fase de implementacion.
