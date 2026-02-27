# Unity Game Systems Portfolio

A collection of gameplay systems written in C# for Unity, extracted from two commercial and prototype projects. These scripts represent core mechanics I designed and built independently.

---

## About the Projects

### Evil Neighbor Ghost Escape
A first-person mobile horror survival game in the style of Granny — players must escape a haunted house while being hunted by an enemy AI. Released on Google Play and later the App Store, the game reached **1 million organic downloads in its first month** and was actively supported for two years with post-launch content including new enemies, puzzles, and a full additional location.

I was the primary developer responsible for the core gameplay systems.

### Untitled Boomer Shooter (Prototype)
A PC first-person shooter prototype inspired by classic arena shooters. Development was frozen at prototype stage. The weapon systems below were built for this project.

---

## Scripts

### 🎮 Character Movement — `RBMovement.cs`
Rigidbody-based character controller with ground detection, air control, crouching, and a momentum-based slide system. Features a queued enhanced jump that triggers automatically at the end of a slide.

**From:** Evil Neighbor Ghost Escape

---

### 👁️ Enemy AI — `EnemyAI.cs`
Enemy controller with field-of-view detection, raycast line-of-sight checks, last-known-position investigation, and a catch/kill state machine. Supports two enemy variants: a standard enemy and a wraith with 360-degree rear detection.

**From:** Evil Neighbor Ghost Escape

---

### 📍 Closest Waypoint — `FindNextWaypoint.cs`
Utility component that caches patrol waypoints on startup and returns the nearest one on demand. Used to re-enter the patrol loop after enemy teleportation events without expensive per-frame scene searches.

**From:** Evil Neighbor Ghost Escape

---

### 🔫 Hitscan Shooting — `HitscanShooting.cs`
Handles instant raycast-based shooting including single shot, burst fire, and shotgun spread. Applies damage to enemies, spawns bullet decals on surfaces, and supports camera recoil via a dedicated camera script.

**From:** Untitled Boomer Shooter Prototype

---

### 🚀 Projectile Shooting — `ProjectileShooting.cs`
Physics-based projectile system for standard and rocket projectiles. Instantiates prefabs at the weapon spawn point and launches them with configurable force using Rigidbody velocity changes.

**From:** Untitled Boomer Shooter Prototype

---

### ⚙️ Weapon Manager — `WeaponManager.cs`
Central weapon controller that delegates firing to either the hitscan or projectile system based on the equipped weapon. Supports primary and secondary fire modes, shotgun spread, burst fire, and rocket launchers. Loads weapon stats dynamically from WeaponBase data objects.

**From:** Untitled Boomer Shooter Prototype

---

## Notable Systems (Not Included)

**Portal System** — Evil Neighbor Ghost Escape included a working portal system using Unity render textures, with per-portal cameras rendering to materials in real time and a trigger-based teleporter preserving player orientation. The implementation was adapted from an existing technique and is not included here.

---

## Notes

These scripts reference other project-specific components (`EnemyHealth`, `BulletCounter`, `WeaponBase`, etc.) that are not included. They are presented as isolated systems for portfolio purposes and will not compile standalone without those dependencies.
