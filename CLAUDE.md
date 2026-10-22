# SAFE QUEST — ภารกิจเอาตัวรอดในโลกเกมออนไลน์

Unity game teaching online safety to Thai lower-secondary students (มัธยมต้น).
The full design is in `SAFE QUEST Game Design _ Storyboard Summary.pdf` (Thai) at the repo root. This file is a working summary of it.

## Concept

The player is a student whose friend invites them to the virtual online game **Nova World**. One kid's online life unfolds as a chain of events, and the player meets risks that connect to each other:
phishing and account theft → oversharing / digital footprint → a stranger who slowly builds trust (grooming) → cyberbullying and harassment → loot boxes and money.

**Design rules (must hold for every chapter):**
- **Interaction Friction Game: Cause → Choice → Consequence → Reflection.** Never lecture ("this is what cyberbullying is"). The player acts, then sees what follows.
- **Choices are stored and come back later, often without an immediate warning.** Small disclosures add up to a digital footprint. Fighting back makes later scenes harsher. Small purchases add up to a large total.
- **No plain Good/Bad ending.** The player should not feel judged. The game ends with a **Digital Profile** scored on 4 axes.
- **Show red flags rather than announcing the answer:** wrong URL, misspelled names, password requests, countdowns, offers that are too good to be true.
- ZeroX must **not** look like a villain at first. Trust is built through normal conversation.

## Storyboard (14 scenes)

1. **Register for Nova World.** Create a profile and decide whether to share real name, age, school and profile photo. Nothing is judged now; it is stored for later.
2. **Phishing: "Free Legendary Skin" message with a countdown.** Choices: click the link, check first, ask a friend, or go to the official site yourself. Clicking leads to a fake Nova World login asking for username and password. The player should spot the red flags.
3. **Meet ZeroX.** They help the player in-game and slowly become close. They seem friendly at first.
4. **The channel moves: in-game chat → Discord DM → Discord Server.** ZeroX asks to move to Discord ("easier to chat"). Then they slowly ask for name, age, school, province and social media.
5. **"Send me a photo" (Discord DM).** This happens only after many days of chatting. Choices: send a photo, send one in school uniform, refuse, ask why, or block. A uniform, logo or recognisable background silently marks school info as leaked.
6. **"Wait… how do you know?" (DM).** ZeroX says "School let out early today?" A **mini-game** has the player trace where the info leaked: uniform photo, school logo, social-media location, real name on Discord, or linked accounts.
7. **ZeroX invites the player to the Discord server "Nova Squad".** It has #general, #memes, #team-chat, #clips and a Gaming Room. Everything is normal at first, so the later conflict hits harder.
8. **The team loses and members blame the player.** Choices: insult back, mute, leave voice, report, or screenshot evidence. Insulting back escalates later scenes, and the other side can screenshot the reply.
9. **Photo/clip leak, in the Server, not the DM.** Something the player sent privately is posted in #general and people mock them ("private doesn't stay private"). Choices: ask for deletion, keep evidence, report, contact a moderator, or tell a trusted adult.
10. **It continues after leaving the server.** New accounts DM or follow the player ("Running away?"). This covers harassment and stalking. Responses: block, report, privacy settings, evidence, ask for help.
11. **Loot Box event in Nova World.** First box is free, then ฿29 each. Shown drop rate: Legendary 1%. Question: "Failed 5 times, is the 6th more likely?" This teaches probability and the gambler's fallacy.
12. **Final Offer: ฿299 pack, "4:59 left".** The player can buy or review their spending, e.g. 29+29+59+59+99 = ฿275.
13. **TAKE BACK CONTROL.** Not a quiz. The player fixes things: change password, stop reusing passwords, enable 2FA, review profile, turn off location, limit DMs, keep evidence, block, report, contact a moderator, ask for help, check purchase history, set a budget, check drop rates.
14. **Ending: Digital Profile on 4 axes.** Account Security, Privacy, Online Interaction, Spending Control. The player can look back at which decisions moved each axis, e.g. "Privacy is low because you sent a photo showing your school to someone you only knew online."

**Key cross-scene links:** profile disclosure (1) and DM disclosures (4–5) feed 6 and 9. The reply in 8 sets how intense 9–10 are. Spending in 11–12 is totalled at the end.

## Current state

**The game is a 3D cartoon simulation** (the user's explicit direction): third-person, Kenney CC0 low-poly art, playable with keyboard + mouse **and** touch.
Real life happens in 3D places (the bedroom; later school and home). Online life happens in the 3D game world **Nova World**, where the player is an avatar.
Chats, DMs, Discord and websites are 2D screens: either HUD panels (phone, dialogue) or a 2D chapter scene opened on top of the 3D world with `AppScreen`.

| Scene file | Status |
|---|---|
| `Assets/Scenes/MainMenu.unity` | Thai menu; Start → Bedroom (hand-made, not generated) |
| `Assets/Scenes/Bedroom.unity` | **3D, generated.** Character picker → Mint's invite on the phone → sit at the computer → ProfileSetup opens on the monitor → "entering Nova World". **Evening of Chapter 3** (when `GameSession.ResumeChapter == 3`): the phone buzzes → Parcel opens on it → Mom reacts by phone → end-of-content choice (replay / walk around / menu) |
| `Assets/Scenes/NovaWorld.unity` | **3D, generated.** Plaza: talk to Mint and ภูมิ at the fountain → "new message" → Phishing opens over the game → friends react to the outcome → choice: go to Chapter 3 (home, same evening) / keep walking / menu. In free roam Mint offers replay, Chapter 3 or menu. ZeroX stands by a stall (not interactive yet) |
| `Assets/Scenes/ProfileSetup.unity` | **Scene 1** 2D screen: friend's invite → profile form → "what goes public" confirm. Opened from the bedroom computer; also playable alone |
| `Assets/Scenes/Phishing.unity` | **Scene 2** 2D screen: "Free Legendary Skin" message → outcome → reflection. Opened from Nova World; alone, Continue → MainMenu |
| `Assets/Scenes/Parcel.unity` | **Chapter 3** 2D phone screen "พัสดุของใคร?": 4 SMS/LINE messages about a parcel (2 fake, 2 real) → fake delivery-fee page → if paid, the savings drain live until the card is frozen → outcome → reflection with a short what-to-do lesson. Opened from the bedroom phone; alone, Continue → MainMenu |
| `Assets/Scenes/SampleScene.unity` | Unused template scene |

Build order: MainMenu, Bedroom, NovaWorld, ProfileSetup, Phishing, Parcel, SampleScene.

**Chapter numbers vs the storyboard:** Chapters 1–2 are storyboard scenes 1–2. Chapter 3 (the fake parcel SMS, real life) was added on top of the storyboard, so the storyboard's ZeroX scenes start at Chapter 4. `GameSession.Record` uses these chapter numbers.

**Names are flexible.** The storyboard names (Nova World, ZeroX, Nova Squad) are used, but they're placeholders the user doesn't mind changing. Keep them consistent across scenes. The friend who invites the player is **มิ้นท์** (Mint); another classmate is **ภูมิ**.

## Working with the user

Use your own recommendations for design and naming. Ask the user's opinion before significant decisions such as the next scene, a change to the story or a new mechanic. Give a recommended option when you ask.

## Architecture

- `Assets/Scripts/Core/GameSession.cs`: a static store that carries choices between scenes. It holds `Profile`, `AccountStolen` (+ `ScamSpreadTo`, `WarnedFriends`), Chapter 3's `ScamMoneyLost` and `ToldParent`, `ResumeChapter` (which part of a multi-chapter 3D scene to start at; the director clears it), and a `Decisions` log of `Record(chapter, ProfileAxis, change, note)` entries. These feed the ending's 4-axis Digital Profile (`Score(axis)`, `AxisName(axis)`). Each chapter calls `ForgetChapter(n)` before recording, so a replay doesn't count twice.
- `Assets/Scripts/Core/PlayerProfile.cs`: holds Scene 1's choices. `ExposureScore` counts how many of name, age, school and real photo are public (0–4). `SharedDetails()` returns Thai lines.
- `Assets/Scripts/UI/ProfileSetupController.cs`: Scene 1. Records −1 Privacy for each public detail, or +1 if none are public.
- `Assets/Scripts/UI/PhishingController.cs`: Scene 2.
  - **Choices:** click link / inspect message / ask Mint / open the official site. "Report" appears after any check.
  - **Inspect mode:** the player taps hotspots. The `Spots` table holds 5 red flags and 3 decoys, in the same order as the builder's hotspots.
  - **Outcomes:**
    - Stolen (the player typed a password on the fake page): −3 Account Security.
    - Escaped (opened the link, then closed the tab): −1.
    - Reported: +2.
  - Then a reflection screen.
  - The countdown loops back to the start on purpose; this is one of the red flags.
  - The password box is tapped, never typed into, so players never enter a real password.
- `Assets/Scripts/UI/ParcelController.cs`: Chapter 3, built like `PhishingController` (data table `Mails`, 2 tool uses per message, `Act`s, outcome, reflection). Tools: sender / where the link goes / the courier's own app (SongWai, a made-up courier). The fake page has two steps: confirm name, address and phone (−1 Privacy), then a 15-baht fee by card + OTP, where the OTP SMS names the real amount (฿1,990). Paying (−3 Account Security) starts the drain: charges every 4.5 s until "call the bank" with the number on the card (the number on the fake page costs another charge, −1); also tell a parent, keep evidence, call 1441 (+1 each); a fake "bank" call asks for the OTP (−1). Asking Mom first is +1 Spending Control.
- `Assets/Scripts/UI/ProfilePictureArt.cs`: draws the profile pictures in code at runtime.
- `Assets/Scripts/World/` (3D runtime):
  - `GameInput`: input actions created in code. WASD/arrows, the gamepad and the touch joystick (an `OnScreenStick` on `<Gamepad>/leftStick`) all feed Move. Shift sprints (on touch, pushing the stick fully runs). E / gamepad A interacts. E, Space or Enter advances dialogue. `Locked` blocks movement while a dialogue or screen is open. `ForceTouchControls` shows the joystick in the editor.
  - `PlayerMotor`: walks relative to the camera with a CharacterController, and drives the animator (`Speed` 0/1/2, `Sit`). The selectable models are children of the player, picked with `ShowModel(GameSession.Character)`. `SitAt(seat)` / `StandAt(spot)`.
  - `OrbitCamera`: third-person orbit. Drag the screen (`LookArea`) or use the right stick to turn it; scroll to zoom. It sphere-casts to avoid obstacles, ignoring layer 2 and `CutawayWall`s. `Focus(view)` / `Release()` hand the camera to a director.
  - `CutawayWall`: a room wall turns shadow-only when the camera is outside it (dollhouse view). The wall's forward points into the room.
  - `Interactable`: an enabled thing in range shows a HUD prompt and a bobbing gold diamond marker. Directors use `yield return x.WaitForUse()`.
  - `PlayerInteractor`: finds the nearest Interactable, shows its prompt, and uses it on E or a tap.
  - `Hud`: a coroutine API for directors: `Say(speaker, line)`, `Choose(speaker, line, options…)` (result in `LastChoice`), `Phone(contact, messages, reply)`, `Notice(title, body, button)`, `PickCharacter(player)`, `FadeTo(alpha, seconds, caption)`, `SetObjective(text)`. It hides itself while an AppScreen is open.
  - `AppScreen`: `Open(sceneName, onClosed)` loads a 2D chapter scene additively over the world. That scene's camera only paints its backdrop (cullingMask 0), and its EventSystem and AudioListener are disabled. Chapter controllers end with `if (!AppScreen.Close()) SceneManager.LoadScene(next)`, so each one still runs on its own.
  - `BedroomDirector` / `NovaWorldDirector`: the story flow of each 3D scene, as a single `IEnumerator Start()`.
  - `Billboard` (name tags face the camera) and `Wanderer` (other players stroll between waypoints).
- `Assets/Editor/WorldKit.cs`: 3D builder helpers.
  - `NewWorldScene` sets up the sun, sky and ambient light.
  - `Prop` places a Kenney model with its footprint centred and its bottom on the ground, whatever the pivot. `Piece` places by the model's own pivot, for grid-snapping kits.
  - Also: `Block`, `Barrier` (invisible wall on layer 2), `MakeInteractable`, `Character`, `Npc` (with a name tag), `Player` (the rig plus the orbit camera), `Spot`, `ColorMaterial`.
  - `CharacterAnimator()` creates `Assets/Art/Characters/KenneyCharacter.controller`: a Move blend tree (idle/walk/sprint) plus Sit and Wave.
  - `BuildHud()` creates the whole HUD and wires it to `Hud`.
- `Assets/Editor/KenneyImportSettings.cs`: import rules for `Assets/ThirdParty/Kenney/`.
  - Character FBXs import as Generic with looping idle, walk, sprint and sit.
  - Everything else imports as static with mesh colliders.
- `Assets/ThirdParty/Kenney/`: CC0 packs (Mini Characters, Furniture Kit, Fantasy Town Kit, a subset of Nature Kit), each with its License.txt.
  - Scales: characters ×2 (about 1.56 m tall), furniture ×0.2 (one wall or floor piece = 2 m), Fantasy Town ×2 (one tile = 2 m), trees ×4.5.
  - Character choices for the player: female-f, male-a, female-a, male-e, female-c. Mint = female-b, ภูมิ = male-f, ZeroX = male-d (a friendly-looking guy in a suit).
  - Other players: female-d, male-c, female-e, male-b.
- `Assets/Scripts/UI/Thai.cs` + `ThaiText.cs`: Thai rendering support. See below.
- `Assets/Editor/UiKit.cs`: shared builder helpers, including colours (Nova World violet theme), canvas setup, `Label`/`MakeButton`/`MakeInput`/`MakeToggle`/`Box`/`Circle`, and `SaveScene(scene, path, afterPath)`, which also inserts the scene into Build Settings.
- `Assets/Editor/*SceneBuilder.cs`: **generate** the scenes (Bedroom, NovaWorld, ProfileSetup, Phishing, Parcel). `UiKit.BindArray` binds button arrays. Use **Tools → Cyberbullying Game → Build …** after changing them. Never hand-edit generated scenes.

## Thai text (important)

Legacy uGUI has no Thai shaping or word breaking, so `ThaiText` (a `Text` subclass) does both:
- **Every label must be a `ThaiText`**, including hand-made scenes (MainMenu's labels were switched to it). `UiKit` creates these automatically, and it also converts the Text components inside DefaultControls buttons, inputs and toggles. A plain `Text` gets no mark placement and no Thai wrapping.
- **Mark placement happens on the mesh, not in the string.** Text stays standard Unicode. `ThaiText.PlaceMarks` raises a tone mark that sits on an upper vowel or on ำ (ที่, น้ำ) and moves marks over ป ฝ ฟ ฬ left of the stem, measured from the font at a 100 px reference size. **Never use the PUA "pre-positioned" glyphs (U+F700–F71A):** Kanit's cmap lists them but their glyphs are empty, so marks vanish. `Thai.Shape()` (run by `ThaiText.text`) converts any such glyphs back, and `ThaiText.Awake` cleans old saved text.
- **Line breaks are automatic.** `Thai.FindLineBreaks` splits Thai runs into words from the list in `Assets/Scripts/UI/ThaiWords.cs` (fewest unknown letters, then fewest pieces); unknown words stay whole. `ThaiText.Wrap` breaks there, at spaces and at `|`, measures at the real render size (font size × canvas scale), and re-wraps narrower if Unity's own layout would still add a line. **If a word splits badly, add it to `ThaiWords`.** `|` still forces a break point (e.g. for names or slang not in the list); it renders as a zero-width space, so don't put it next to a space.
- Font is **Kanit** (OFL), at `Assets/Fonts/Kanit-Regular.ttf` and `Kanit-Bold.ttf`. `FontStyle.Bold` in `UiKit` switches to the Bold face. Kanit's line height is about 1.5× its size, so `UiKit` sets `verticalOverflow = Overflow`. Otherwise lines taller than their box disappear.
- Kanit has no emoji, ✓ or ✕ glyphs. Use shapes or words instead.
- InputField text uses `ThaiText` with `WrapThai = false`, so inserted line breaks can't move the caret.

## Conventions

- Unity **6000.6.4f1**, URP, Linear colour space, Input System (`InputSystemUIInputModule`), so the old Input Manager is not used.
- Every interaction must work with **both touch and keyboard/mouse**. Use on-screen buttons that E/Space also trigger; never rely on a key alone.
- The player is on layer 2 (Ignore Raycast) so the camera's obstacle check skips it. Invisible barriers use layer 2 too.
- UI is **uGUI with legacy Text (`ThaiText`)**, not TextMeshPro. Canvas: Screen Space Overlay, scaler 1920×1080, match 0.5.
- Controllers use `[SerializeField]` references, toggle panels with `SetActive`, change scenes with `SceneManager.LoadScene`, and expose `public void` methods that buttons call. Timed reveals use coroutines with `WaitForSecondsRealtime`.
- Each chapter follows Cause → Choice → Consequence → Reflection. Choice buttons share one colour, so none looks like "the right answer".
- Rounded boxes use `Assets/Art/UI/RoundedRect.png`: Sprite, **Single** mode, border 24, Sliced, ×1.4. Circles use `Assets/Art/UI/Circle.png`.
- All player-facing text is **Thai**.

## Unity MCP gotchas

- In `execute_code`, write `UnityEngine.Object.FindAnyObjectByType<T>()`; plain `Object` is ambiguous.
- Screenshots must be saved inside the project (use `Temp/Captures`). Delete them afterwards.
- Inline screenshot previews look washed out because of gamma. To check colours, open the saved PNG.
- Generated PNG sprites can import in Multiple mode, which ignores 9-slicing and renders boxes as ellipses. Force `SpriteImportMode.Single`.
- When the Unity window isn't focused, Play mode stops ticking and screenshots come out stale or blank. After entering Play mode, run `Application.runInBackground = true;` with `execute_code`.
- Editing any script during Play mode triggers a recompile and domain reload, which wipes runtime state. Stop Play mode before editing.
- **Playtesting in the background:** Play mode barely ticks while Unity is unfocused, even with `runInBackground`. In `execute_code`, set `EditorApplication.isPaused = true` and call `EditorApplication.Step()` in a loop, sleeping about 8 ms per step so `WaitForSecondsRealtime` advances. Drive the game by calling `Hud.Instance.Advance()`, `PickerConfirm()`, `PlayerInteractor.Instance.UseCurrent()` or the chapter controllers' public methods, and teleport the player (disable the CharacterController first). Keyboard and joystick input can't be simulated this way, because events go to the editor while the Game view is unfocused. Ignore the "JobTempAlloc" warnings this stepping causes.
- Positioned screenshots (`view_position` / `view_target`) render without the HUD; plain screenshots include it.
- Builder menu items can time out while Unity is compiling. Wait with `refresh_unity(wait_for_ready=true)`, then run them again and look for the `Built …` log.
