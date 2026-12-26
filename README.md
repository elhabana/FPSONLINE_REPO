# FPS Online

Online first-person shooter prototype made with **Unity 6** and **Photon PUN 2**. Players create or join a room, fight with hitscan weapons, respawn and keep playing.

[![Two players facing each other in FPS Online](docs/gameplay.jpg)](https://www.youtube.com/watch?v=CwL49L6E-d4)

**[Watch the gameplay](https://www.youtube.com/watch?v=CwL49L6E-d4)** · [Project page on The Rookies](https://www.therookies.co/projects/96706)

## What it does

- **Rooms:** live room list, player names, and create or join by name.
- **Weapons:** rifle, shotgun and scoped sniper. Fire rate, damage, spread, pellets, magazine and recoil are set per weapon in a ScriptableObject.
- **Online combat:** hits, damage, deaths and respawns are sent between players, along with weapon changes, shots and animations.
- **Match info:** text chat, killfeed, hit markers and a leaderboard with score, kills and deaths.

## Controls

| Action | Key |
|---|---|
| Move | WASD |
| Sprint / jump | Left Shift / Space |
| Shoot / scope (sniper) | Left click / right click |
| Reload | R |
| Change weapon | Number keys or mouse wheel |
| Leaderboard | Hold Tab |
| Chat | T |
| Menu | Esc |

## Code

All in [`Assets/Scripts`](FPSONLINE_PROJECT/Assets/Scripts):

| Script | Role |
|---|---|
| [`RoomList`](FPSONLINE_PROJECT/Assets/Scripts/Settings/RoomList.cs) and [`RoomManager`](FPSONLINE_PROJECT/Assets/Scripts/Settings/RoomManager.cs) | Connection, lobby, rooms and spawning |
| [`Weapon`](FPSONLINE_PROJECT/Assets/Scripts/Player/Weapon/Weapon.cs) and [`WeaponData`](FPSONLINE_PROJECT/Assets/Scripts/Player/Weapon/WeaponData.cs) | Shooting, recoil, reload and weapon settings |
| [`PlayerHealth`](FPSONLINE_PROJECT/Assets/Scripts/Player/PlayerHealth.cs) | Damage, death and respawn |
| [`KillfeedManager`](FPSONLINE_PROJECT/Assets/Scripts/Settings/KillfeedManager.cs) and [`LeaderboardManager`](FPSONLINE_PROJECT/Assets/Scripts/Leaderboard/LeaderboardManager.cs) | Kills and scores |

## Open the project

1. Clone the repository: `git clone https://github.com/elhabana/FPSONLINE_REPO.git`
2. Open `FPSONLINE_PROJECT` with Unity **6000.2.10f1**.
3. Create a free Photon PUN app and paste its App ID in `PhotonServerSettings`.
4. Open `Assets/Scenes/Map.unity` and press Play.

To test the online part alone, run a build and the editor at the same time.

## Credits

Made by [Cristian Habana](https://github.com/elhabana) as a personal learning project.

Built on third-party assets: [Photon PUN 2](https://www.photonengine.com/pun), AllSky Free and the Bananadev pack, whose movement and camera scripts I extended. Character and weapon models by DJMaesen and Cransh (CC BY 4.0); full list in [`Model Credits.txt`](FPSONLINE_PROJECT/Assets/_PACKS/_Bananadev%20(Pack)/Models/Model%20Credits.txt).
