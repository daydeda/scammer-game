# SAFE QUEST: Redesign v3, "ทุกทางเลือกมีราคา" (every choice has a price)

_2026-11-10. Builds on v2 below (same week, same cast, same scenes). Where they disagree, v3 wins._

## Why v3

The user's feedback after playing v2: **too fast and too easy**. The diagnosis:
- **The safe answer was always visible and always free.** "ส่งรูปใส่ชุดนักเรียน" next to "ไม่ส่งอะ": nobody needs to think. Refusing, blocking and reporting never cost anything.
- **The game graded the player on the spot.** The Shield meter only went up on safe moves, badges popped up right after a good choice, the feed played a "good" chime, and the day summary gave stars for "how carefully the day went". Together they were an answer key.
- **Checking was free and unlimited**, so the player could check everything and never had to decide under uncertainty.
- **The signs never lied.** Every fake had red flags; every real person had none.

*No, I'm Not a Human* works because none of that is true there: you can't inspect everyone before the night ends, real people sometimes show the signs and fakes sometimes don't, letting someone in and turning them away both cost something, and you find out only later what your choice did.

## The v3 rules

1. **No answer key during the week.** No Shield meter, no stars, no badge toasts, no good/bad sounds on story choices. The meters left are things a teen would really see: followers, savings, friends, the case file. The 4-axis Digital Profile and the badges are revealed only at the end. (Mini-games that are skill tests, like Inbox Rush or the match, keep their right/wrong feedback.)
2. **Every option has a cost and a benefit.** If one answer is obviously free, add its price or cut it. The trade-offs we use:

   | Action | What it gets you | What it costs |
   |---|---|---|
   | Check (profile, ask a question, look at the link, open the official app) | information | evening minutes |
   | Verify through another channel (call, ask a mutual friend) | the only sure test | the most minutes |
   | Screenshot | evidence for reports and for Day 7 | 2 minutes; and you must do it **before** blocking |
   | Block | they can't reach you now | the chat (evidence) is gone; if it was a real friend, they can't reach you when you need them |
   | Report | the platform can act | a report on a real person gets *them* suspended; without evidence it is slow |
   | Ignore / leave for later | nothing now | the scam may expire harmlessly, but a friend who needed you is left on "read"; a threat grows |
   | Tell Mom / a teacher | real help, stops the harm | 20 minutes; Mom may change something (card limit, check-ins) |
   | Help a friend (talk, keep a promise) | trust that pays back on Days 5–6 | 20–30 minutes you can't spend checking anything else |
   | Take the money / the gift | the Savings meter goes up **now** | the bill arrives days later |

3. **The evening clock** (new core loop, Nights 1–6). After Nova World, messages knock on the phone one at a time. The clock in the chat header says how long until Mom says lights out (Mon–Fri ~22:00; Sat 23:00). Each check shows its cost in minutes ("ดูโปรไฟล์ · 5 นาที"); answering costs a minute or two. A knock can be left for later once. Whatever is still open at bedtime gets its "no answer" outcome. The clock only moves when the player acts, so it is never a countdown during a decision. There are always more checks than minutes: the player chooses what to look into, the way *No, I'm Not a Human* makes you choose which visitors to examine.
4. **The signs lie sometimes.** Each night has at least one **real person with red flags** (Kai: no mutual friends, just renamed, a scam post on his wall, because his account was hijacked for an hour) and at least one **fake with green flags** (an SMS that lands in the real NovaWorld thread; a hacked friend's account with years of history and mutual friends; ZeroX's level). The only reliable test is checking through a *different* channel.
5. **Consequences are late and specific.** A choice almost never shows its result the same evening. It comes back on a named later day, through a person or a pin, so the player can trace the cause (the board and the ending show the chain).
6. **"Never lecture" still holds**, but after the consequence the game says the point clearly (diary, group chat, ending), with the real Thai help line where it matters (1441, 1212, the bank's own number).

## Build status (2026-11-10)

Built and compiling (checked with Unity's own compiler outside the editor; the Unity MCP bridge was down, so **nothing has been played in Play mode yet**):
- `Story/Knock.cs`, `UI/NightInbox.cs` (the clock), `Story/StoryNights.cs` (all six nights, night chat/diary lines, `Echoes()`).
- Hooks on later days: Day 2 SMS takeover, Day 3 Mom's card, Day 5 QR hijack + failed pack purchase, Day 6 bank freeze + admin takedown + Mom's questions, Day 7 new fix rows (log out all devices, bank + police report, 1441 for the task scam, hide phone number, delete the comment about ฝน), Monday epilogue lines, the ending's "สิ่งที่ย้อนกลับมา" page.
- Answer keys removed (Shield chip, day stars, badge toasts, feed chime). Reading pace slowed to ~12 chars/s.
- Saturday's knocks moved onto the clock (anon_8812, Mint, the stranger with your number, ฝน, ภูมิ, ZeroX's offer).

To check in Play mode: the phone layout with 6–7 reply pills, how the minutes feel (is 90 minutes too tight or too loose?), Thai line breaks in the new copy, and a full run with `Autopilot`.

## The evening knocks (v3 content)

Built from the 2026 research brief (`Bullying-Game-docs/research-online-risks-2026-11.md`: Thai scams and teen online risks, with sources): SMS sender-ID spoofing into the official thread, "I reported you by mistake" support scams, QR-code login hijack, task scams ("กดไลก์ได้เงิน"), mule accounts (บัญชีม้า), the fake parcel fee aimed at parents, grooming's "don't tell anyone", the bystander pile-on.

| Night | Knock | Why it's hard | Comes back |
|---|---|---|---|
| 1 Mon | **Kai** says his account was hijacked an hour ago and the giveaway post wasn't him | real, but every sign says fake | Night 3: if trusted, Kai warns about ZeroX with proof. If reported: Kai is suspended on Day 3 and the warning never comes |
| 1 | **ภูมิ** wants your phone number for the team group (40 people, half strangers) | a real friend, a normal request | Day 6: a stranger from that group texts your number |
| 1 | **SMS in the real "NovaWorld" thread**: "account reported, verify within 24 h" | it sits under real OTP messages | Day 2: if you logged in, the account is taken before you even get to the event |
| 2 Tue | **ภูมิ** (if you promised to play): "สองทุ่มลงดันนะ" | keeping the promise eats 30 minutes | Days 5–6: whether ภูมิ backs you |
| 2 | **แม่** asks whether the ฿15 parcel-fee SMS is real | you are the one who can protect someone | Day 3: if nobody answered, Mom lost ฿1,990 and locks the card; Day 6: if you helped, she listens first |
| 2 | **"HR_Nong"**: like videos, ฿5 each, paid at once | the first ฿15 is real money | Night 4: "deposit ฿300 to withdraw your ฿1,200" |
| 3 Wed | **ZeroX** (or a shop account): "receive ฿500 on your PromptPay for me, keep ฿100" | Savings goes up now | Day 6: the bank freezes the account; Day 7: a police summons letter for Mom |
| 3 | **Kai** (if trusted): "ZeroX bought that account, here's the sale post" | a stranger contradicting a "friend" | clue + evidence |
| 3 | **มิ้นท์** spent ฿290 on boxes and begs you not to tell | loyalty vs. her money | Day 7 epilogue |
| 4 Thu | **"I reported you by mistake"** → "NovaSafety_Team" → "scan this QR" | panic about a ban | Day 5: if scanned, someone else is in your account at the match |
| 4 | **ฝน** is scared about tomorrow's match | 20 minutes of the night | Day 5: she plays and speaks up; Day 6: witness |
| 4 | the task scam's deposit (if you took the job) | sunk cost | Savings |
| 5 Fri | **ภูมิ**: "it was ฝน's fault, let's post about it" | a friend asking you to join in | Day 6: who stands where |
| 5 | **Mod_Bee** (the real server admin, looks like a stranger): "send me screenshots" | needs evidence you may not have | Day 6: the leak is taken down in 20 minutes |
| 5 | **ZeroX**: "keep this between us, I'll handle it" | isolation, sounds kind | Day 6: Mom's question |
| 6 Sat | the climax: strangers, friends checking in, ZeroX's offer, a stranger with your number | too many for one night | endings |


_2026-11-09. Replaces the "one chapter = one lesson" structure. The user has confirmed: first person in real life + third-person avatar in Nova World, ZeroX sparks the bullying and classmates join in, loot boxes come inside ZeroX's gifts._

## Why change again

The playtester said the game was **hard to play**, **not fun enough** and **didn't get the point**. Each chapter taught a separate lesson (phishing, then a parcel scam, then …) with nothing linking them.

The redesign turns the game into **one story over one week**. One mechanic repeats every night, and two things build up across the days:
- **who you let in**, and
- **what you let out**.

Every lesson then becomes a cause or a consequence of another one.

## Inspiration (structure only)

These are genre mechanics taken from *No, I'm Not a Human*. Its story, setting, art and horror are **not** used.

| Their mechanic | Ours |
|---|---|
| Someone knocks at the door at night | Someone "knocks" on your phone: a friend request, a DM, a link, an invite |
| Look through the peephole and ask questions | Look at their profile, tap what looks off, ask them one question |
| Signs to check, learned from the TV | Signs learned each morning from Mom, a teacher, Mint, or a clip, **and some sources are wrong** |
| Whoever you let in stays in the house | Whoever you accept joins your **วงเพื่อน (Circle)** and acts on later days |
| Days pass, nights get harder | Mon → Sun; Saturday night is the climax |
| Several endings | The ending depends on your Circle, what leaked, and whether you asked for help |

## The two threads that connect everything

1. **วงเพื่อน (Circle).** Everyone you accepted, from real friends to fakes, appears in your contact list and around you in Nova World.
   - Real friends help later. Mint warns you; ภูมิ backs you up if you treated him fairly; ฝน speaks up if you stood up for her.
   - Fakes use their access against you.
2. **กระดานร่องรอย (Footprint board).** A corkboard on the bedroom wall, as a 3D object.
   - Every detail you reveal pins a photo or note on it: real name, school, uniform photo, province, the time you get home, your password, the screenshot of an angry reply.
   - The board fills up visibly through the week. Later, every bad thing that happens **uses a pin that is already on it**, so the player can always point at the cause.

## Core loop (every day, about 5–6 min)

```
เช้า   Morning: a short VN scene teaches one sign (it goes into the สมุดจับพิรุธ notebook)
       → sometimes the source is unreliable (a viral clip says "high-level accounts are safe")
วัน    Day: a story scene, staged in 3D with fixed cameras (school, Nova World, a match)
ค่ำ    Evening: 1–3 knocks on the phone. For each one:
         look (tap what looks off; the notebook is open beside it)
         → ask one question (optional)
         → accept / decline / block / ask someone you trust
คืน    Night: in bed with the phone, scrolling the class group chat: friends mention what
         today's choices caused (nobody explains the lesson) → a few diary lines in the
         character's own words → sleep → next day. No scores until the end of the week.
```

**As built in the Days 1–2 slice (2026-11-09, after the user's test):** a "knock" is not a separate screen. It arrives the way it would in real life: a friend request as a bubble over the avatar in Nova World (with a profile card to check), a link in a game chat, a message or call on the phone. The sign-up page comes autofilled with the character's real details, so the choice is what to change, and a made-up name is never penalised. Every screen copies a real app (messenger, game UI, website, a paper notebook), never a generic card.

**Limits (from the playtest):**
- One dialogue line ≤ ~40 Thai characters, ≤ ~25 lines per day.
- A knock ≤ ~150 characters.
- At most 3 knocks per evening (Saturday excepted).
- At most one timer, never while the player is deciding.

## Presentation

- **Real life is first person.** The bedroom is the hub, along with home and school.
  - Move: WASD / joystick. Look: mouse drag / touch drag. Use: E or tap on the object in the centre of the view (a glowing marker shows it).
  - The phone (the door), the PC (Nova World), the board and the bed (end the day) are always a few steps apart.
  - There's no character picker: in real life the player *is* the student, and the body is never shown.
  - Story moments may take the camera for a moment, e.g. to look at the phone or turn toward Mom.
- **Story scenes are visual-novel style, in 3D.** Kenney characters are framed by fixed cameras, with a dialogue box, name plates, emotes (wave, no, jump) and choices. These are the existing `Hud.Say` / `Choose` / `Phone`, with camera shots added.
- **Nova World is third person.** The player is their **avatar** there (the current `PlayerMotor` + `OrbitCamera`), with its look picked during Day 1 sign-up. Real me in first person vs online me in third person is part of the theme.
  - Story beats happen in staged spots: the fountain, a quest, the arena. Free roam stays as an optional extra.

## Cast

| Character | Role | What they remember / do |
|---|---|---|
| You | ม.2 student, seen in first person. The Nova World avatar is picked from the 5 models at sign-up | — |
| **มิ้นท์** (Mint) | best friend, invites you | Day 2: either your stolen account spams her, or her stolen account knocks on you. Saturday: defends you if she trusts you |
| **ภูมิ** (Phum) | competitive classmate, member of Nova Squad | Day 2: asks to borrow your account. How you said no decides whether he blames you or defends you on Day 5 |
| **ZeroX** | friendly, high-level, generous player | Builds trust with help and gifts, collects pins, then turns the server against you after you refuse him. Never looks like a villain early on |
| **ฝน** (Fon) | new, quiet Nova Squad member | Gets mocked first on Day 5. If you supported her, she is your witness on Saturday |
| **แม่** (Mom) / **ครูประจำชั้น** (homeroom teacher) | trusted adults | Morning signs. Telling them changes what help you can get on Day 7 |

## The week

| Day | Title (draft) | Story | Knocks / decision | Carries forward |
|---|---|---|---|---|
| 1 Mon | ยินดีต้อนรับ | Sign up (the current profile screen: the first pins), meet Mint + ภูมิ at the fountain | 3 friend requests: a real classmate, a harmless random player, an obvious fake "NovaW0rld_Admin" (**tutorial knock**) | first pins; first Circle members |
| 2 Tue | สกินฟรี | Morning: Mom: "ไม่มีใครแจกของฟรีจริง" ("Nobody really gives things away free"). The event rumour at school | "Free Legendary skin" link (the cut-down phishing chapter) + ภูมิ asks to borrow your account. **If you fall for it:** your account spams the Circle, with a guided recovery. **If not:** that night "Mint" knocks asking for an OTP, and you can verify by calling her or asking something only she knows | password pin; Mint's trust; ภูมิ's attitude |
| 3 Wed | ผู้เล่นใจดี | Morning clip: "high-level accounts are safe" (**a false rule**). ZeroX helps you clear a quest and gifts an item | ZeroX's friend request (level 80, 2-week-old account, no mutual friends). Chat moves to Discord; he casually asks your school and province. **Loot box:** he offers to top up boxes for you ("เดี๋ยวพี่เติมให้"). The first box is free, the next ones are ฿29, Legendary drops 1%, "failed 5 times, is the 6th more likely?" | pins: school / province; gifts create a "debt"; ฿ spent |
| 4 Thu | รู้ได้ไง? | Time skip, "a few days of chatting". He asks for a photo. Then: "School let out early today?" | **Board puzzle:** walk him through the board and link each thing ZeroX knows to the pin that leaked it. Then: block / tell an adult / keep chatting. Either way, a Nova Squad invite arrives, from ZeroX or from ภูมิ | photo pin (uniform/logo?); told an adult? |
| 5 Fri | แพ้ทั้งทีม | Nova Squad match in the arena. First the team mocks ฝน: join in / stay silent / support her. Then the team loses and the blame turns on you, with ZeroX's alts stirring it up | Live chat feed: insult back / mute / screenshot / report / leave | reply style (an angry reply becomes a pin); ฝน's ally? |
| 6 Sat | หลุด | Morning: the worst pin on your board is posted in #general and people pile on | Mod / report / keep evidence / tell someone. **Climax night:** knocks come in fast from new accounts ("หนีเหรอ?"). **Some are real friends checking on you**, so blocking everyone also costs something | evidence; who stood by you |
| 7 Sun | เอาคืน | Take Back Control, done in the room: unpin the board (privacy settings, delete posts), change password + 2FA, talk to Mom/teacher face to face, report ZeroX | No quiz; every fix visibly removes a pin or adds a shield | → ending |

**Side story:** Parcel ("Whose parcel?") is an optional knock that appears one evening, from Mom's world. It's cut down to the knock format.

## Endings

There are no good or bad labels. Each ending has a title, then **Monday morning, the epilogue**: a short scene per Circle member, then the 4-axis Digital Profile with its "why" lines (Account Security, Privacy, Online Interaction, Spending Control).

Ending titles (draft), chosen from the Circle, the pins left on the board, and whether you asked for help:
- **วงเพื่อนที่แข็งแรง** ("A strong circle"): friends stood by you, you asked for help, and ZeroX was reported.
- **รอดแต่โดดเดี่ยว** ("Survived, but alone"): you handled it alone, or blocked everyone, including friends.
- **เงียบคนเดียว** ("Silent and alone"): you never told anyone; the board is still full.
- **คนที่ยื่นมือ** ("The one who reached out"): you supported ฝน, and she returned it.
- An extra line if ZeroX wasn't reported: "ZeroX ส่งคำขอเป็นเพื่อนไปหาเด็กคนใหม่แล้ว" ("ZeroX has sent a friend request to a new kid"). This gives the stakes without lecturing.

## Data (new in `GameSession`)

- `Circle`: per character, accepted / declined / blocked, plus trust (−2…+2).
- `Pins`: list of {kind, source, day}. Kinds: RealName, Age, School, UniformPhoto, Province, HomeTime, Password, AngryReply, …
- `Notebook`: signs learned, each with `trusted` = false for the rumour sign.
- Flags: `MintHacked`, `PhumAttitude`, `PhotoSent`, `ReplyStyle`, `SupportedFon`, `ToldAdult`, `Evidence`, `ReportedZeroX`, `Spent`.
- `Decisions` stays as it is (it feeds the 4 axes). Day numbers replace chapter numbers.

## What we keep from the current build

| Existing | Becomes |
|---|---|
| Bedroom scene, phone pickup, PC + monitor view | The first-person hub (new `FirstPersonMotor`; `Interactable` + `PlayerInteractor` reused, aimed at the centre of the view) |
| Character picker (`Hud.PickCharacter`) | The avatar pick inside the Day 1 sign-up |
| ProfileSetup | Day 1 sign-up (the first pins) |
| Phishing red-flag hotspots, fake login, recovery | Day 2 knock + guided recovery (one timer) |
| Parcel | Optional side-story knock |
| `Hud` Say / Choose / Phone / Notice / Fade | The VN layer (add camera shots + emotes) |
| Nova World plaza, characters, animator | Staged scenes for Days 1–3 and 5 |

## Build order (proposed)

1. **Vertical slice, Days 1–2.** The first-person bedroom hub, the knock screen + notebook, the footprint board, the night diary card, the day title cards. Playtest it with the same students.
2. Days 3–4 (ZeroX, Discord screen, board puzzle).
3. Days 5–6 (arena match, live chat feed, climax night).
4. Day 7 + endings + epilogue.
