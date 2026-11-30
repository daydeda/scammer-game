# SAFE QUEST — ภารกิจเอาตัวรอดในโลกเกมออนไลน์

A Unity game that teaches Thai lower-secondary students (มัธยมต้น) to stay safe online. Over one week (Mon–Sun) the player meets phishing, oversharing, grooming, cyberbullying and loot-box spending. Choices come back later, and the game ends with a four-axis Digital Profile instead of a pass or fail.

## Play

| | |
|---|---|
| **Play in your browser** | https://daydeda.github.io/scammer-game/ |
| **Download for Windows** | https://github.com/daydeda/scammer-game/releases/latest |

### Windows
1. Download `SafeQuest-Windows.zip` from the link above.
2. Right-click the zip, choose **Extract All**, then open the extracted folder.
3. Double-click **SafeQuest.exe**.
4. If Windows shows "Windows protected your PC", click **More info**, then **Run anyway**. The build is not code-signed.

Needs Windows 10/11 (64-bit) and a GPU with DirectX 11. Play with keyboard and mouse, or a gamepad.

### Browser
Works in current Chrome, Edge, Firefox and Safari on a computer. The first load downloads about 46 MB.

## Controls
- **Move:** WASD or arrow keys, Shift to run
- **Look:** drag with the mouse
- **Interact:** E
- **Continue dialogue:** it advances by itself; click, E or Space skips ahead

## For developers
- Unity **6000.6.4f1**, URP.
- Build from the command line:
  `Unity -batchmode -nographics -quit -projectPath . -executeMethod BuildScript.Windows` (or `BuildScript.WebGL`).
- Game design: see [`GAME_DESIGN.md`](GAME_DESIGN.md). Research material is in `Bullying-Game-docs/`.

## Credits
3D models by [Kenney](https://kenney.nl) (CC0). Fonts: Kanit, IBM Plex Sans Thai and Itim (SIL OFL).
