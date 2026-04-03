# Plan De Migracion A WeaponData

## Resumen

La idea es mantener los prefabs de arma para referencias visuales y de runtime, pero mover el balance a `ScriptableObject`. Asi podremos ajustar recoil, dano, cadencia, spread y municion por arma sin seguir modificando `Weapon.cs`.

## Separacion De Responsabilidades

### WeaponData

- Contendra solo datos de balance.
- Permitira crear un asset por arma.
- Sera la fuente de verdad para stats jugables.

### Prefab

- Mantendra animaciones, sonidos, efectos, transforms y wiring de escena.
- Seguira siendo el lugar donde vive el comportamiento runtime del arma.

## Campos De WeaponData

- `fireRate`
- `damagePerShot`
- `hitscanDistance`
- `spread`
- `spreadWhileScoped`
- `pelletsCount`
- `magSize`
- `verticalRecoil`
- `horizontalRecoil`
- `recoilRandomness`
- `scopedRecoilMultiplier`
- `recoilPositionKick`
- `recoilRotationKick`

## Plan De Implementacion

1. Crear la clase `WeaponData` con `CreateAssetMenu`.
2. Conectar `Weapon` a una referencia `weaponData`.
3. Hacer que `Weapon` lea stats desde `weaponData`.
4. Mantener `currentAmmoinMag` como estado runtime.
5. Crear un asset por arma jugable actual.
6. Asignar esos assets al prefab del jugador.

## Pruebas De Validacion

- Confirmar que el archivo existe en `Assets`.
- Verificar que cada arma sigue disparando y recargando.
- Cambiar un valor en un `WeaponData` y comprobar que solo afecta a esa arma.
- Probar varias armas con perfiles distintos de recoil y dano.
- Verificar que un arma sin `weaponData` muestra un error claro.
