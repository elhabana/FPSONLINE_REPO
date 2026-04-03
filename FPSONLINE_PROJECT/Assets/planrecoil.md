# Plan De Recoil

## Resumen

Anadir un recoil mixto para las armas del proyecto. La idea es combinar un pequeno empuje de camara real con un recoil visual del arma para mejorar la sensacion de disparo sin romper el flujo actual de `Weapon`, `MouseLook` y `Sway`.

## Comportamiento Elegido

- Recoil mixto.
- La camara recibe un pequeno empuje vertical y horizontal en cada disparo.
- El arma recibe un retroceso visual temporal que luego vuelve suavemente a su posicion base.
- El recoil se aplica solo al jugador local.
- Al apuntar, el recoil se reduce.

## Cambios Previsto

### Weapon

- Anadir parametros serializados para recoil vertical, horizontal, aleatoriedad, recuperacion y multiplicador al apuntar.
- Lanzar el recoil local justo despues del disparo.

### MouseLook

- Exponer un metodo `ApplyRecoil(...)`.
- Mantener un estado interno de recoil acumulado.
- Recuperar el recoil progresivamente sin romper el smoothing actual.

### Sway

- Exponer un metodo `ApplyRecoil(...)` para el recoil visual.
- Mezclar el sway por raton con un offset temporal de recoil.
- Volver suavemente al origen.

## Casos De Prueba

- Disparo normal: la camara sube un poco y el arma retrocede visualmente.
- Disparo apuntando: el recoil sigue existiendo, pero reducido.
- Rafaga automatica: el recoil se acumula de forma controlada y recupera al soltar.
- Chat o menu abiertos: no debe aplicarse recoil.
- Cliente remoto: no debe recibir recoil local ni causar desync visible.
