# Handoff — SAFE QUEST

_Last updated: 2026-10-07_

The local project notes file has the project overview, the storyboard, the architecture and the rules for Thai text. Read it first. This file covers what is done, what is left, and how to pick up the work.

## Direction change (2026-10-07)

The user wants a **3D cartoon simulation game**, not flat 2D screens. They chose:
- **World:** a 3D real-life bedroom (later school and home) plus a 3D Nova World where the player is an avatar.
- **Camera:** third-person.
- **Art:** free CC0 Kenney packs.
- **Platform:** both PC (keyboard and mouse) and mobile (touch).

The 2D Chapter 1–2 screens are kept and now open *inside* the 3D world, on the bedroom computer and in the Nova World message pop-up.

## Done (playable start to finish)

MainMenu → **Bedroom** → (ProfileSetup on the computer) → **NovaWorld** → (Phishing over the game) → friends react → choose "keep walking" or "main menu".

| Part | What it does |
|---|---|
| Bedroom (3D) | Pick 1 of 5 characters → the phone buzzes → Mint's invite in a phone chat → walk to the desk → the character sits, the camera moves to the monitor → Chapter 1 profile screen → fade to Nova World |
| Nova World (3D) | Town plaza with a fountain, stalls, houses, trees, the "NOVA WORLD" gate, and 4 other players walking around. ZeroX is idle by a stall. Talk to Mint and ภูมิ → the "new message from NovaW0rld_Event" pop-up → Chapter 2 phishing screen → reaction lines that depend on the outcome (stolen / reported / escaped) |
| Consequence from Ch.1 in 3D | The name tag above the player's avatar shows their **real name** if they made it public, and ภูมิ comments on it |
| Shared 3D systems | Third-person movement and camera, dollhouse cutaway walls, interactables with markers, HUD (goal, use prompt, dialogue and choices, phone, notices, fades, character picker), touch joystick, `AppScreen` overlay |

Tested by stepping Play mode from code, with screenshots at each step. No exceptions in the console.

## Not done yet / known gaps

### Should be checked by hand (couldn't be simulated)
- **Real keyboard and touch input.** Background playtests can't send keys or touches to the game. The joystick drives the virtual gamepad correctly (checked), but walking with WASD or the joystick, dragging to turn the camera, and scroll-zoom need a quick manual test in the Game view. Also try `GameInput.ForceTouchControls = true` or a phone build.
- **Walk speed vs. animation.** Feet may slide; tune `walkSpeed` / `runSpeed` in `PlayerMotor` or the blend thresholds.
- **Mobile performance** of the Nova World scene (many mesh colliders and props).

### Polish ideas
- During conversations, the camera could frame the speakers (it currently stays behind the player).
- Wanderers walk in straight lines and can pass through the fountain or props; better waypoints or a NavMesh would fix this.
- Kenney URP materials are slightly glossy; a flatter "toon" material would suit the style better.
- The main menu still uses the old 2D style. It could become a 3D title scene, such as a Nova World flyover.
- The sitting pose is good enough but not exact. The `Seat` y position is in `BedroomSceneBuilder`.
- The Thai wording hasn't been reviewed by a native speaker or teacher yet. There is no audio.

### Story scenes still to build (3–14), now in 3D
Each needs its 3D scene (or a part of one) with a director, plus any 2D screens (DMs, Discord).

| # | Scene | Where it happens | Feeds or reads |
|---|---|---|---|
| 3 | **Meet ZeroX**: helps in-game, friendly | Nova World (ZeroX is already placed) | starts the trust arc |
| 4 | **Channel move:** game chat → Discord DM → server. ZeroX asks for name, age, school, province, socials | phone/PC Discord screen (new 2D UI) | records DM disclosures for 6 and 9 |
| 5 | **"Send me a photo"** (send / uniform photo / refuse / ask why / block) | bedroom, phone camera | a uniform or logo silently leaks the school |
| 6 | **"Wait… how do you know?"**, a mini-game to trace the leak | phone/PC | reads Ch.1 profile and the 4–5 disclosures |
| 7 | **Nova Squad server**, everything looks normal | Discord screen + Nova World team match | sets up 8 |
| 8 | **Team loses and blames the player** (insult back / mute / leave / report / screenshot) | Nova World arena + voice chat | the reply sets how harsh 9–10 are |
| 9 | **Photo or clip leaked** in #general | Discord screen | uses what was sent in 5 |
| 10 | **Harassment after leaving** (new accounts, "Running away?") | phone notifications at home / school | intensity from 8 |
| 11 | **Loot box:** free, then ฿29; Legendary 1% | Nova World shop | spending total |
| 12 | **Final offer:** ฿299 with "4:59 left" | Nova World shop | spending total |
| 13 | **TAKE BACK CONTROL:** fix settings. Not a quiz | bedroom PC / phone settings | raises the axes |
| 14 | **Ending:** Digital Profile on 4 axes, with "why" lines | 3D summary scene | reads `GameSession.Decisions` |

Data `GameSession` still needs: DM disclosures (4), the photo and whether it showed the school (5), the reply style in 8, and a spending total (11–12).

### Git
**Version control:** the work is committed to `main` and pushed to the private GitHub repo `origin`. The local project notes file is deliberately kept out of git.

## Next step (recommended)

**Scene 3: meet ZeroX in Nova World.** He's already standing in the plaza. After the phishing chapter, ZeroX helps the player in a simple in-game task (for example, finding something in the plaza or winning a mini-match), chats in a friendly, normal way over a couple of in-game "days", and stays clearly non-villainous. This leads straight into Scene 4 (moving to Discord), which needs a new 2D Discord-style screen. Check the plan with the user first (see "Working with the user" in the local project notes).

## How to resume

1. Open the project in Unity 6000.6.4f1, open `Assets/Scenes/MainMenu.unity`, press Play, then press เริ่มเกม. Or open `Bedroom` / `NovaWorld` directly.
2. Controls:
   - **PC:** WASD to walk, Shift to run, drag the mouse to turn the camera, scroll to zoom, E to use or advance.
   - **Touch:** joystick bottom-left, drag the screen to turn, tap the purple prompt or the dialogue box.
3. After editing a builder, regenerate its scene with **Tools → Cyberbullying Game → Build …**. Never hand-edit generated scenes.
4. For playtesting through Unity MCP, see "Unity MCP gotchas" in the local project notes, especially stepping Play mode with `EditorApplication.Step()`.
