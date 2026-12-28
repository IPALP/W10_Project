# Little Harbor

Little Harbor is a small, relaxing 3D game about delivering cargo by boat. You pick up crates at the green dock, carry them across the water, drop them off at the red dock and earn coins. With those coins, you can upgrade your engine and make the boat faster.

There are no enemies and no timer. It is just you, your boat and the sea.

**Play it in your browser:** https://ipalp.itch.io/w10

<img width="3838" height="2128" alt="Screenshot 2026-12-28 at 18 31 22" src="https://github.com/user-attachments/assets/4f6f1b0f-d993-4f3d-9e0a-d358840cbaa4" />
<img width="3830" height="2126" alt="Screenshot 2026-12-27 at 10 40 25" src="https://github.com/user-attachments/assets/52c2938e-b996-4437-9394-40741725090b" />
<img width="3830" height="2128" alt="Screenshot 2026-12-28 at 18 32 13" src="https://github.com/user-attachments/assets/d5416d99-ab41-47aa-8d7a-e14680b2f4bc" />
<img width="3836" height="2130" alt="Screenshot 2026-12-28 at 18 31 55" src="https://github.com/user-attachments/assets/1cb36345-24e4-4f01-84cd-afd69b948f41" />


## Contents

- [How to play](#how-to-play)
- [Controls](#controls)
- [Features](#features)
- [How I built it](#how-i-built-it)
- [How the code works](#how-the-code-works)
- [Problems I ran into](#problems-i-ran-into)
- [How to run it](#how-to-run-it)
- [What's next](#whats-next)

## How to play

1. Press **Play** in the main menu.
2. Drive to the **green dock** and press **E** to pick up a crate.
3. Drive to the **red dock** and press **E** to deliver it. Each delivery earns 10 coins.
4. After three deliveries, click the upgrade button to buy a faster engine.
5. Keep delivering!

The text on the screen always tells you which dock to go to next.

## Controls

| Key | Action |
| --- | --- |
| W | Drive forward |
| S | Reverse |
| A / D | Steer (only works while the boat is moving) |
| E | Use a dock |
| Mouse | Click the upgrade button |

## Features

- **Boat physics:** the boat speeds up slowly, drifts in turns and glides to a stop
- **Follow camera:** moves smoothly behind the boat
- **Delivery loop:** pick up cargo at one dock and deliver it at another
- **Visible cargo:** the crates appear on the boat when you pick them up and disappear when you deliver them
- **Coins and upgrades:** earn coins and spend them on a faster engine
- **Main menu**
- **My own 3D models:** low-poly boat, cargo, dock and islands

## How I built it

| Tool | Used for |
| --- | --- |
| Unity 6.2 (6000.2.13f1) | Game engine |
| C# | Gameplay code |
| Blender | 3D models |

I started with grey cubes instead of real models. First I made the boat drive, then I added the docks, the coins and the upgrade. I only replaced the cubes with my Blender models when the full loop worked. This way, I always had a version of the game that I could play.

## How the code works

| Script | What it does |
| --- | --- |
| `BoatController` | Reads the input and moves the boat |
| `CameraFollow` | Keeps the camera behind the boat |
| `GameManager` | Stores the coins and whether the boat has cargo |
| `Dock` | Detects the boat and handles pickup and delivery |
| `HarborUI` | Shows the coins and instructions, and sells the upgrade |
| `MainMenu` | Starts the game |

### Boat movement

The boat uses a Rigidbody. `AddForce` pushes it forward and `AddTorque` turns it. The script uses `Vector3.Dot` to measure how fast the boat moves forward and sideways. The forward speed controls how well it can turn, so it can't spin on the spot. The sideways speed is used to reduce sliding, which creates the drift.

### Docks

Both docks use the same script. A dropdown in the Inspector sets each one to **Pick Up** or **Drop Off**. Each dock has a trigger area, and the player can only press E while the boat is inside it.

### Coins and UI

`GameManager` has an event called `Changed`. When the coins or the cargo change, it calls this event and the UI updates itself. The UI doesn't need to check the values every frame.

## Problems I ran into

- **The docks did nothing.** Autocorrect had changed `OnTriggerEnter` to `OggerEnter`. Unity gave no error, because it was still valid C#. It just never called the method.
- **The E key stopped working.** I had put the code for leaving a dock inside `OnTriggerEnter`, so the game always thought the boat was out of range.
- **GitHub showed no changes.** My repository was inside the wrong folder, so I had to move it to the root of the Unity project.
- **My first island was tall and spiky.** The Displace modifier in Blender was too strong for the shape I wanted.

## How to run it

### In the browser

Open the itch.io link at the top of this page.

### In Unity

1. Download or clone this repository.
2. In Unity Hub, choose **Add > Add project from disk** and select the folder.
3. Open it with **Unity 6000.2.13f1**. Other versions may work, but I haven't tested them.
4. Open the `MainMenu` scene in `Assets/Scenes`.
5. Press **Play**.

## What's next

- More islands and docks
- Heavy cargo that slows the boat down
- Fragile cargo that breaks if you crash
- Engine, water and coin sounds
- Saving your progress

---

Made by Alex for Hack Club Terra, week 10.
