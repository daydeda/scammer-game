# Handoff — SAFE QUEST

_Last updated: 2026-10-23_

The local project notes file has the project overview, the storyboard, the architecture and the rules for Thai text. It is deliberately **not in git**, so it will not be on a fresh clone; copy it across by hand if you need it. This file covers what is done, what is left, and how to pick up the work.

## Direction

The game is a **3D cartoon simulation**: third-person, free CC0 Kenney art, playable on PC (keyboard and mouse) and mobile (touch). Real life happens in 3D places (the bedroom; later school and home). Online life happens in the 3D world **Nova World**. Chats, DMs, Discord and websites are 2D screens, either HUD panels or a 2D chapter scene opened over the world with `AppScreen`.

### New design direction (2026-10-23): "more puzzle, more lively, more realistic"

The user does not want chapters that are "read, press a button, press next". Every chapter should make the player **do things and watch the results happen**:
- investigate with limited tools instead of picking from labelled buttons;
- mix real and fake things, so distrusting everything also costs something;
- show consequences as live events in the world, not only as text;
- wrong choices lead to a recovery puzzle, never a "you failed" screen;
- choice buttons stay one colour, so no choice looks like the right answer.

**Chapter 2 is the pilot** for this style. The same approach should then be applied to the later chapters (see "Ideas for later chapters").

## Done (playable start to finish)

MainMenu → **Bedroom** → (ProfileSetup on the computer) → **NovaWorld** → (Phishing inbox over the game) → friends react → choose "keep walking" or "main menu".

| Part | What it does |
|---|---|
| Bedroom (3D) | Pick 1 of 5 characters → the phone buzzes → Mint's invite in a phone chat → walk to the desk → the character sits, the camera moves to the monitor → Chapter 1 profile screen → fade to Nova World |
| Nova World (3D) | Town plaza with a fountain, stalls, houses, trees, the "NOVA WORLD" gate, and 4 other players walking around. ZeroX is idle by a stall. Talk to Mint and ภูมิ → the "new message from NovaW0rld_Event" pop-up → Chapter 2 → reaction lines that depend on the outcome (stolen / reported / escaped / ignored) |
| Consequence from Ch.1 in 3D | The name tag above the player's avatar shows their **real name** if they made it public, and ภูมิ comments on it |
| Shared 3D systems | Third-person movement and camera, dollhouse cutaway walls, interactables with markers, HUD (goal, use prompt, dialogue and choices, phone, notices, fades, character picker), touch joystick, `AppScreen` overlay |
| **Chapter 2: Nova World Inbox, stage 1 (new)** | See below |
| **Feedback helpers (new)** | `UiFx` (punch and ring animations) and `Sfx` (a soft chime made in code, no audio files) |

### Chapter 2, stage 1: the inbox (done this session)

Files: `Assets/Scripts/UI/PhishingController.cs`, `Assets/Editor/PhishingSceneBuilder.cs`, the generated `Assets/Scenes/Phishing.unity`.

- Six messages in a list on the left, each with a status dot; the header counts handled messages.
- All message data is in the static `Mails` table at the top of `PhishingController` (sender, body, optional link text, three clues, the official-site search line, and the actions). **To change a message, edit that table.** The scene has exactly 6 rows (`MailCount` in the builder), so a different count also needs the builder changed and the scene rebuilt.
- Messages: scam skin giveaway (`NovaW0rld_Event`), fake "Support" asking for the password, ภูมิ asking to borrow the account (real friend, risky request), the official maintenance notice (safe), a purchase receipt with a real https link (safe), and a real message from Mint about patch 2.3 (safe).
- **Three investigation tools per message, only 2 uses** (`ToolBudget`): sender profile, where the link really goes, compare with the official site. The official-site tool opens the in-game browser panel with a per-message search line (`Mail.query`).
- Finding a scam clue (red) plays the ring + chime from `UiFx` / `Sfx`; reassuring clues stay quiet.
- Actions are data too (`Act` / `ActKind`). Choices are recorded as `GameSession` decisions when the outcome is shown (`pending` list, with `ForgetChapter(2)` first so a replay doesn't count twice).
- Scoring (Account Security): report a scam +1 each, decline ภูมิ +1, lend the account −2, close the fake page −1, account stolen −3.
- Outcomes: `Stolen` (typed the password on the fake page, or sent it to "Support"), `Escaped`, `Reported`, `Ignored`. Extra consequence lines are added when the player lent the account, skipped the maintenance notice, or reported a real message (max 6 lines on the card).
- The fake login page still works as before: the password box is tapped, never typed into.
- `NovaWorldDirector` still reads `GameSession.AccountStolen` and the sum of chapter-2 decisions, so its friend reactions are unchanged.

Tested by driving the screens from code in Play mode (tool limits, clues, scoring, the finish button) and by looking at a screenshot of the inbox. **Not tested with a real mouse or touch.**

## Next step: Chapter 2, stages 2 and 3 (approved design)

### Stage 2: live aftermath (only if the account is stolen)
Replace the current text-only "Stolen" outcome with a short real-time scene (about 2 minutes):
- **Chat feed:** messages "sent by you" reach Mint and ภูมิ every few seconds; the number of friends hit climbs until the player acts.
- **Inventory:** the 3 skins disappear one by one (the lobby panel already has `skinIcons` and `skinCount`).
- **Recovery actions:** change the password (via the official site), turn on 2FA (only available after the password change), report, warn friends (stops the spread).
- **A trap:** a "recover your skins for ฿100" message arrives; falling for it makes things worse.
- The order matters. The result shows how many friends were affected and how many skins came back, **never a pass/fail screen**.
- Scoring plan: each recovery step +1, falling for the ฿100 trap −1, on top of the existing −3.
- Hook point: `PhishingController.ShowOutcome(Outcome.Stolen)`. Build the new panels in `PhishingSceneBuilder` and reuse `UiFx` for the animations.
- The 3D world could also react afterwards (friends keep their distance, a warning on the name tag) through `NovaWorldDirector`.

### Stage 3: case review and tuning
- Replace `ShowReflection` (currently a placeholder: per message, the verdict and which tools were used) with a **timeline of what the player did**, plus each message's real answer, the clues found and the clues **missed** (missed clues can pulse in turn).
- Animate the Digital Profile axis change (old value → new value, with the decision note beside it). A reusable `AxisBar` would also serve Chapter 1 and the ending.
- Tune timing, the clue wording and the budget of tool uses after playtesting.

## Known gaps and things to check by hand

- **Real keyboard, mouse and touch input.** Background playtests can't send keys or touches. Check walking (WASD / joystick), camera drag and zoom, and tapping the inbox rows, tools and action buttons. Also try `GameInput.ForceTouchControls = true` or a phone build.
- **The Chapter 2 inbox layout on a real device** (button text wrapping, e.g. "ไม่ให้ แต่ชวนเล่นด้วยกัน").
- **Player picture in the Chapter 2 lobby panel** showed as a plain white square in the standalone Phishing scene; it was not checked whether it did before. Look at `ProfilePictureArt` and `Awake` in `PhishingController`.
- **The ping sound has never been listened to** (only checked that it plays without errors). Tune pitch and volume in `Sfx`.
- **The Thai copy** (all of it, especially the new inbox text) hasn't been reviewed by a native speaker or teacher. There is still no recorded audio.
- **Walk speed vs. animation.** Feet may slide; tune `walkSpeed` / `runSpeed` in `PlayerMotor` or the blend thresholds.
- **Mobile performance** of the Nova World scene (many mesh colliders and props).
- `Assets/_Recovery/` holds old editor-recovery scenes; safe to delete after checking nothing is needed.

### Polish ideas
- During conversations, the camera could frame the speakers.
- Wanderers walk in straight lines and can pass through the fountain; better waypoints or a NavMesh would fix this.
- Kenney URP materials are slightly glossy; a flatter "toon" material would suit the style better.
- The main menu still uses the old 2D style; it could become a 3D title scene.
- The sitting pose is good enough but not exact (`Seat` y position in `BedroomSceneBuilder`).
- Friends in 3D could react with the unused Kenney clips `emote-no`, `jump` and `interact` (add a trigger in `WorldKit.CharacterAnimator()`; it reuses an existing `.controller`, so regenerate it).

## Ideas for later chapters (same "do, don't read" style)

| Scene | Idea |
|---|---|
| 6, "how do you know?" | A detective board: photos, profile and chat logs; the player finds what leaked (uniform, logo, location, linked account) and links each clue to how ZeroX knew |
| 8–10, blame, leak, harassment | A live Discord-style feed that scrolls while the player decides: mute, screenshot evidence, report, reply. Each action visibly changes what happens next |
| 4–5, ZeroX | Normal-feeling chat with typing indicators; red flags appear gradually, not announced |
| General | Ambient realism: the phone buzzes at random moments, time passes in the bedroom, strangers in Nova World act on what the player disclosed earlier |

## Story scenes still to build (3–14), now in 3D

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

After Chapter 2 is finished, the plan from before this session still stands: **Scene 3, meet ZeroX in Nova World.** He's already standing in the plaza; after the phishing chapter he helps the player with a simple in-game task and chats in a friendly, normal way, clearly non-villainous. It leads into Scene 4 (moving to Discord), which needs a new 2D Discord-style screen. Check the plan with the user first (see "Working with the user" in the local project notes).

## Working notes

- **Use the generated-scene workflow.** After editing a `*SceneBuilder.cs`, regenerate with **Tools → Cyberbullying Game → Build …**. Never hand-edit generated scenes. The Phishing scene was rebuilt this session, so its builder and scene are in sync.
- Chapter 2's new pieces are reused from other code on purpose: `UiFx.Ring` / `UiFx.Punch` for animation, `Sfx.Ping` for sound (adds its own audio listener only if the scene has none).
- Unity MCP: if it shows `ECONNREFUSED`, reconnect it from `/mcp`. Compile with `refresh_unity` (compile = request), then check the console before running builder menu items. See the local project notes for the playtesting-by-stepping trick.
- The project folder is **SafeQuest**. An old duplicate folder called "My project" was deleted this session (it was an empty Unity stub).

## How to resume

1. Open the **SafeQuest** folder in Unity 6000.6.4f1. The first open will re-import and rebuild `Library`, which takes a while. Open `Assets/Scenes/MainMenu.unity`, press Play, then press เริ่มเกม. Or open `Bedroom` / `NovaWorld` / `Phishing` directly (`Phishing` alone plays the inbox on its own; Continue goes to MainMenu).
2. Controls:
   - **PC:** WASD to walk, Shift to run, drag the mouse to turn the camera, scroll to zoom, E to use or advance.
   - **Touch:** joystick bottom-left, drag the screen to turn, tap the purple prompt or the dialogue box.
3. In the inbox: click a message in the list, use up to two tools, pick an action; when all six are handled, "ดูผลลัพธ์" appears.
4. For playtesting through Unity MCP, see "Unity MCP gotchas" in the local project notes, especially stepping Play mode with `EditorApplication.Step()`.

## Git

The work is committed to `main` and pushed to the private GitHub repo `origin`. The local project notes file is deliberately kept out of git.
