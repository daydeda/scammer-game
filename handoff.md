# Handoff — SAFE QUEST

_Last updated: 2026-10-23_

The project notes file `CLAUDE.md` has the project overview, the storyboard, the architecture and the rules for Thai text. It is tracked in git and on `origin`, so a fresh clone has it. This file covers what is done, what is left, and how to pick up the work.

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

MainMenu → **Bedroom** → (ProfileSetup on the computer) → **NovaWorld** → (Phishing inbox over the game; if the account is stolen, the live aftermath) → friends react → choose **"ไปบทที่ 3"**, "keep walking" or "main menu" (in free roam, Mint offers replay / Chapter 3 / menu) → **Bedroom, same evening** → the phone buzzes → (Chapter 3 Parcel screen on the phone; if paid, the live drain) → Mom reacts by phone → replay / walk around / main menu.

| Part | What it does |
|---|---|
| Bedroom (3D) | Pick 1 of 5 characters → the phone buzzes → Mint's invite in a phone chat → walk to the desk → the character sits, the camera moves to the monitor → Chapter 1 profile screen → fade to Nova World |
| Nova World (3D) | Town plaza with a fountain, stalls, houses, trees, the "NOVA WORLD" gate, and 4 other players walking around. ZeroX is idle by a stall. Talk to Mint and ภูมิ → the "new message from NovaW0rld_Event" pop-up → Chapter 2 → reaction lines that depend on the outcome (stolen: did the link spread, did you warn friends / reported / escaped / ignored) |
| Free roam after Chapter 2 (new) | "เดินเล่นต่อ" no longer dead-ends. The objective says to walk around or talk to Mint; Mint gets her marker back and offers: replay the inbox / main menu / not now. Her line hints that some classmates got their accounts stolen and had to recover them, which points players at the Stage 2 path without announcing it. The "จบบทที่ 2" prompt is shown only once; replays go straight back to free roam. `NovaWorldDirector.PlayInbox` holds the open-inbox + reactions part |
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

### Chapter 2, stage 2: live aftermath (done 2026-10-23)

Only happens when the account is stolen (typing the password on the fake login page, or sending it to fake "Support"). **Testers: Stage 2 is invisible on the safe path**; play the Phishing scene alone and fall for a scam, or replay via Mint.

- `ShowOutcome(Outcome.Stolen)` records −3 and starts `Aftermath()` instead of a text card. Panels: `BreachPanel` (skins left, friends-hit counter, live feed, trap card, 4 actions) and `RecoverPanel` (the official `novaworld.com/recover` page), both built by `PhishingSceneBuilder.BuildBreach` / `BuildRecovery`.
- Real time: a skin is taken every `TheftInterval` (5 s) until the password changes; the scam goes to the next friend in `Friends` (8 names) every `SpreadInterval` (3.2 s) until the password changes or friends are warned. The ฿100 trap appears after `TrapDelay` (13 s) unless the password was already changed.
- Actions (one colour): change password (opens the recovery page) · 2FA (locked until the password is changed, also guarded in code) · warn friends (stops the spread) · report (returns **all** lost skins if the password was already changed, otherwise only 1, and later thefts continue). Paying the trap loses another skin and spreads to one more friend.
- "ดูผลลัพธ์" appears once the password is changed (no dead end; the recovery page always works). The outcome card lists friends reached, skins left, whether friends know, and 2FA, plus the trap line if paid. No pass/fail.
- Scoring: password +1, 2FA +1, warn +1, report +1, trap −1 (recorded at "ดูผลลัพธ์", after the −3). `GameSession.ScamSpreadTo` and `GameSession.WarnedFriends` feed the Nova World reactions.
- The feed box has a `RectMask2D` and keeps the last 6 entries, so old lines scroll off the top.

**Verified in Play mode (2026-10-23, driven from code, Unity unfocused):**
- Safe path in Nova World: report both scams, decline ภูมิ, handle the real ones → no aftermath, "reported" card, +3, `AccountStolen` false, Mint's "ดีที่รีพอร์ต" reaction.
- Free roam: "เดินเล่นต่อ" → objective + Mint usable → "ไว้ก่อน" returns to roaming → Mint again → replay reopens the inbox over the world.
- Fake login link → fake site (login disabled until the password box is tapped) → aftermath. Warn friends stopped the spread at 2; paying the trap cost a skin; password change stopped thefts (skins stayed put for 14 s afterwards); outcome card and decisions correct (−3 +1 −1 +1); reactions: ภูมิ got the link, Mint thanks you for warning.
- Fake Support password → aftermath. 2FA button disabled before the password change (and the code guard now rejects it); early report returned only 1 of 3 skins; ignoring the trap closes it; outcome card correct; reaction "ฉันเกือบกดแล้ว" (spread 5, no warning).
- Screenshots of the aftermath (with the trap), the recovery page and the outcome card: no overlaps after the feed fix. The lobby picture now renders (the earlier "white square" note seems resolved).

**Not verified:** real mouse/keyboard/touch on the new buttons; how the timings feel to a real player (5 s / 3.2 s / 13 s are guesses); small Thai marks in screenshots (since fixed: see "Thai text rendering fix"); the Thai copy with a native speaker; the sound levels of the new pings.

## Chapter 3: "พัสดุของใคร?" fake delivery-fee SMS (done 2026-10-23)

Added on top of the storyboard (it's real life, at home the same evening), so the storyboard's ZeroX scenes now start at Chapter 4. Files: `Assets/Scripts/UI/ParcelController.cs`, `Assets/Editor/ParcelSceneBuilder.cs` (Tools → Cyberbullying Game → Build Parcel Scene), the generated `Assets/Scenes/Parcel.unity`, plus the progression in `BedroomDirector` (evening branch) and `NovaWorldDirector` (end choice), and `GameSession.ScamMoneyLost` / `ToldParent` / `ResumeChapter`.

- **Defaults chosen (change freely):** title "บทที่ 3 · พัสดุของใคร?"; 2 stages like Chapter 2 + reflection with a 4-line lesson; the courier is the made-up **SongWai (ส่งไว Express)** rather than Kerry or Thai Post, so the game doesn't imitate a real company (the fake uses `songwai-th.delivery-fee.com` and "S0NGWAI"); 4 messages instead of 6.
- **Stage 1 (inbox):** fake "pay 15 baht" SMS from a mobile number (greets the player by real name if Chapter 1 made it public, and the sender tool says how it knew) · fake "customs tax, add our LINE" SMS · the real SONGWAI SMS · Mom's LINE ("I ordered shoes, shipping is paid"). Tools: sender / link destination / the courier's own app (2 uses each). Acts reuse Chapter 2's kinds; "ask Mom" is the one new kind (+1 Spending Control, her answer appears in the clue box).
- **Fake page:** confirm name/address/phone (−1 Privacy, consequence: later calls know your name and address) → card + OTP for "15 baht"; the OTP SMS banner says **1,990 baht** (the key red flag). Closing the tab at any point escapes (−1 Account Security for opening the link).
- **Stage 2 (only if paid):** savings 3,250 → charges every 4.5 s until the card is frozen. "Call the bank" asks *which number*: the one on the fake page (scammers, another charge, −1) or the one on the card / in the bank app (freezes the card, +1, unlocks "ดูผลลัพธ์"). Also: tell a parent, keep evidence (screenshots), call 1441 (+1 each); a fake "bank" call asks for the OTP (−1, another charge). Outcome lists money lost, whether Mom knows, evidence/1441 status, and that lost money may not come back right away. No pass/fail.
- **Verified in Play mode (driven from code):** standalone drained path end to end (screens: inbox, address step, pay step with OTP banner, drain with trap, call panel, frozen state, outcome, reflection); safe path (reported, +2 Account Security, +1 Spending); leaked path with a false report of the real courier; and the full progression NovaWorld → "ไปบทที่ 3" → Bedroom evening (no character picker) → phone → Parcel → Mom's reaction → end choice → MainMenu. Compiles with no errors or warnings.
- **Not verified:** real mouse/touch; timing feel (4.5 s per charge drains the savings in about 15 s); the hotline numbers (1441; the in-game bank numbers are made up) should be confirmed by a teacher; Thai copy review by a native speaker.
- The Thai word list gained the chapter's vocabulary, and `Thai.FindLineBreaks` no longer splits an unknown word off a short known one (it had been splitting รองเท้า as รอ|งเท้า). All game strings: 0 mid-word cuts.

## Next step: Chapter 2, stage 3 (approved design)

### Stage 3: case review and tuning
- Replace `ShowReflection` (currently a placeholder: per message, the verdict and which tools were used) with a **timeline of what the player did**, plus each message's real answer, the clues found and the clues **missed** (missed clues can pulse in turn).
- Animate the Digital Profile axis change (old value → new value, with the decision note beside it). A reusable `AxisBar` would also serve Chapter 1 and the ending.
- Tune timing, the clue wording and the budget of tool uses after playtesting.
- Include the Stage 2 actions in the timeline (when the password was changed, when friends were warned, the trap).
- Optional: the 3D world reacts longer-term to a stolen account (friends keep their distance, a warning on the name tag).

## Thai text rendering fix (2026-10-23)

Two separate bugs, both fixed centrally in `Thai.cs` / `ThaiText.cs` (no label was patched by hand):
1. **Bad line breaks.** `ThaiText` only knew the word breaks written as `|`; unmarked copy (mail data, decision notes, labels, runtime strings, player input) fell back to cutting near the line end, e.g. `สกิ ⏎ นปลอม`. Also, `Wrap` measured glyphs at the nominal size while Unity lays out at size × canvas scale, so on small scales (phones) Unity wrapped again on its own. Fix: dictionary word segmentation (`ThaiWords.cs`, ~620 words incl. everything harvested from the existing `|` copy), measuring at render size, and a check against Unity's layout. Stress test (172 game strings × 3 font sizes × 4 box widths × 6 canvas scales = 12,384 layouts): Thai mid-word cuts 76 → **0**, Unity re-wraps 30 → **0**. Only URLs wider than a 300-unit box still get cut.
2. **Missing tone marks / vowels** (ที่ showed as ที, เปิด as เปด) everywhere, including the main menu. Kanit's PUA code points map to empty glyphs, so the old shaping erased marks. Fix: standard Unicode + mark offsets on the mesh (see `CLAUDE.md` → Thai text). Generated scenes were rebuilt; MainMenu's 7 `Text` labels were switched to `ThaiText` (script GUID swap, all references kept) and their baked PUA characters restored.

Checked in Play mode with screenshots: Nova World dialogue (long unmarked line), the Stage 2 feed + trap, the recovery page, the outcome card, the main menu, and a 110 px mark test (ที่ นี้ เพื่อน น้ำ ทั้ง ป่า ปิ่น ฟ้า ฝั่ง ปี่ ฟื้น สิทธิ์ ปั๊ม). Input fields keep typed text unchanged (caret unaffected).
Not checked: on a real phone, Bedroom/ProfileSetup screens visually (covered only by the stress test), and the Thai copy itself with a native speaker. The tall-consonant shift (`ThaiText.TallShift`) and stack gap (`StackGap`) are tuned by eye on Kanit.

## Known gaps and things to check by hand

- **Real keyboard, mouse and touch input.** Background playtests can't send keys or touches. Check walking (WASD / joystick), camera drag and zoom, and tapping the inbox rows, tools and action buttons. Also try `GameInput.ForceTouchControls = true` or a phone build.
- **The Chapter 2 inbox layout on a real device** (button text wrapping, e.g. "ไม่ให้ แต่ชวนเล่นด้วยกัน").
- **Player picture in the Chapter 2 lobby panel** once showed as a plain white square in the standalone Phishing scene; on 2026-10-23 it rendered correctly (a smiley avatar). Keep an eye on it.
- **Background playtesting caveat:** in one run, Play mode state didn't match what the previous `execute_code` call reported (looked like the session restarted under the call). Entering Play mode in one call and driving it in later, shorter calls (under ~1500 steps each, to stay inside the MCP timeout) worked reliably.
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

## Story scenes still to build (storyboard 3–14, now Chapters 4+), in 3D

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

After Chapter 2 is finished, the plan from before this session still stands: **Scene 3, meet ZeroX in Nova World.** He's already standing in the plaza; after the phishing chapter he helps the player with a simple in-game task and chats in a friendly, normal way, clearly non-villainous. It leads into Scene 4 (moving to Discord), which needs a new 2D Discord-style screen. Check the plan with the user first (see "Working with the user" in `CLAUDE.md`).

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
3. In the inbox: click a message in the list, use up to two tools, pick an action; when all six are handled, "ดูผลลัพธ์" appears. To see Stage 2, fall for a scam (open the free-skin link and log in, or reply to "Support" with the password). Back in Nova World, talk to Mint to replay.
4. For playtesting through Unity MCP, see "Unity MCP gotchas" in `CLAUDE.md`, especially stepping Play mode with `EditorApplication.Step()`.

## Git

Earlier work is committed to `main` and pushed to the private GitHub repo `origin`, including `CLAUDE.md`. Local branches, not pushed or merged, each on top of the previous: `chapter2-stage2` (Chapter 2 stage 2 + free roam) → `thai-text-fix` (Thai wrapping and tone marks) → `chapter3-parcel` (Chapter 3). Unity-touched settings files (`ProjectSettings/*`, `Packages/*`, URP global settings) and `.vscode/` were left uncommitted on purpose.
