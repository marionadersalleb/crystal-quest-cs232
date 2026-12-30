# Crystal Quest

A complete 2D side-scrolling platformer built in **C# Windows Forms (.NET Framework)** for the **CS232 Multimedia Programming** course at MSA University, Fall 2026.

The project scored **100 / 100** in the final discussion.

![Intro screen](docs/screenshots/1-intro.png)

## The story

The Warlord shattered the village crystal and stole it. You fight your way through three levels and collect the crystal shards that open each level's gate. At the end you face the Warlord himself.

## Screenshots

| Level 1 | Level 2: flyer laser |
|---|---|
| ![Level 1](docs/screenshots/2-level1.png) | ![Level 2](docs/screenshots/3-level2-flyer-laser.png) |

| Boss fight: the angry Warlord's laser | Win screen |
|---|---|
| ![Boss laser](docs/screenshots/4-boss-laser.png) | ![Win](docs/screenshots/5-win.png) |

A full gameplay recording is in [`docs/gameplay.mp4`](docs/gameplay.mp4).

## Controls

| Key | Action |
|---|---|
| Left / Right arrows | Move |
| Up arrow | Jump (press again in the air for a double jump), climb ladders up |
| Down arrow | Climb ladders down |
| Space / left mouse click | Shoot (hold to keep shooting) |
| X / right mouse click | Triple shot |
| C (hold) | Laser (uses energy, recharges when released) |
| P | Pause / resume |
| Enter | Start / play again |

## How to play

- **Levels 1 and 2:** collect **3 crystal shards** to unlock the gate, then reach the flag.
- **Level 3:** defeat the **Warlord** boss to win.
- You have 3 lives. Enemies, bullets, lasers, spikes and falling off the map cost a life. Hearts give lives back, and a shield blocks one hit.

## Features

| Requirement | How it appears in the game |
|---|---|
| **Design** | Three levels, a parallax background, animated hero, enemies and flag, a HUD with score, lives, energy and a progress bar, and intro, pause, win and lose screens |
| **Scrolling** | A camera follows the hero through levels that are much wider than the screen |
| **Jumping** | Gravity, double jump, gaps, high platforms, springs for extra-high jumps, and jumping over the boss laser |
| **Enemies** | Five kinds with different behaviors: a patrolling ground enemy, a flying enemy, a chaser that follows the hero, a stationary shooting frog, and the Warlord boss |
| **Bullets** | A single shot and a triple-spread shot. Enemies and the boss also shoot back |
| **Laser** | The hero's laser hurts enemies and is the only way to break cracked walls. Flyers fire a laser down from level 2, and the enraged boss fires a horizontal laser. Both enemy lasers blink as a warning first |
| **Ladder** | Ladders lead to high platforms that hold shards and coins |
| **Elevator** | Vertical elevators move the hero between heights. Horizontal moving platforms carry him over gaps |
| **Game flow** | Intro story, a goal in each level (shards, gate, flag), a boss finale, a win condition and a lose condition |
| **Creativity** | Crystal shards and locked gates, cracked walls, shield power-up, springs, spikes, stomping enemies, boss rage mode, pause, a best score, and enemy lasers that make later levels harder |

## How to run

**With Visual Studio**
1. Open `project CS232 fall 2026.sln`.
2. Build and run (F5).

**Without Visual Studio**
1. Download the repository (Code → Download ZIP).
2. Open `project CS232 fall 2026/bin/Debug/`.
3. Run `project CS232 fall 2026.exe`. The images must stay in the same folder as the exe.

Requires Windows with .NET Framework 4.x.

## Code structure

Everything is in `Form1.cs`, in the course's lecture style.

**Classes**
- `tile`: ground, platforms and elevators, drawn with `drawmytile`.
- `cladder`: ladders.
- `cbox`: walls, springs, spikes and the gate.
- `cimage`: items and bullets.
- `cimageframe`: the hero and the enemies. It holds a list of images (`limgs`) and the current frame (`ind_img`).

**Game loop**
- A `Timer` runs every 20 ms and calls `T_Tick`.
- `T_Tick` updates the game and then draws it.
- Drawing uses a double buffer: `DrawDBuffer` draws the scene with `Drawscene` onto an off-screen bitmap, then scales it onto the window.

**Main parts**
- **Movement:** `movehero`, `jump`, `fall`, `climb`, `onladder`, `movetiles`.
- **Enemies:** `moveenemies`, `moveenemy`, `frogshoot`, `flyerlaser`, `bossshoot`, `touchenemy`.
- **Combat:** `shoot`, `shoottriple`, `movebullets`, `uselaser`, `laserhit`.
- **Game flow:** `restart`, `setlevel`, `setlevel1`, `setlevel2`, `setlevel3`, `checkflag`, `checkboss`.

## Team

- Mario Nader Salleb Hanna
- Mostafa Ashraf
