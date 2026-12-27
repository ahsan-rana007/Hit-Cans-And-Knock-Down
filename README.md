# Hit Cans And Knock Down

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Hit-Cans-And-Knock-Down/)**

A physics-based knock-down game built in Unity. Aim the cannon, fire a limited number of balls, and knock down all the cans and obstacles in each level before you run out.

## Gameplay / Features

- Cannon aiming and shooting with a limited ball count, plus extra balls (`CannonController`, `NoOfBalls`)
- Physics knock-down scoring: track total vs. knocked obstacles per level (`ButtonCanvas`)
- Levels with sub-levels, next-level flow and a lose panel with timer
- Ball hit effects, glass-breaking pieces and shrink/destroy effects
- Background music, toast messages and camera-shake effects
- Banner, interstitial and rewarded ads (rewarded video for extra chances)

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, uGUI, Post Processing
- Google Mobile Ads (AdMob)

## Project Structure

- `Assets/Scripts — CannonController, ButtonCanvas, ball/obstacle logic and ads`
- `Assets/Scenes — MainScene (the single build scene)`
- `Assets/Prefabs, Assets/NewAssets, Assets/UI — cans, obstacles and interface`
- `Assets/Sounds, Assets/Sprites, Assets/Materials — audio and artwork`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/Hit-Cans-And-Knock-Down.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/MainScene.unity` and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- AdMob IDs are replaced with placeholders — add your own before publishing.
- No signing keystore is included.
