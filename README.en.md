# IA Behaviors

<p align="center">
  <a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-252d3f?style=for-the-badge" alt="Español" /></a>
  <a href="README.en.md"><img src="https://img.shields.io/badge/English-ff4f9a?style=for-the-badge" alt="English" /></a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6.0-8a66e0?style=flat-square&labelColor=141925&logo=unity&logoColor=white" alt="Unity 6.0" />
  <img src="https://img.shields.io/badge/C%23-.NET-1eb07a?style=flat-square&labelColor=141925&logo=dotnet&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/AI-FSM%20%2B%20Behavior%20Tree-1fa8a2?style=flat-square&labelColor=141925" alt="FSM + Behavior Tree" />
</p>

<p align="center">
  <a href="https://lauraenjuto.github.io/IA-Behaviors/"><img src="https://img.shields.io/badge/Live%20demo-%E2%86%92-1fa8a2?style=for-the-badge&labelColor=ff4f9a" alt="Open the live demo" height="36" /></a>
</p>

<p align="center">
  <a href="https://lauraenjuto.github.io/IA-Behaviors/"><img src="three-brains-en.gif" alt="The three birds patrol and watch the girl while their brains light up" width="100%" /></a>
</p>

Three birds that do **exactly the same thing**: they patrol, wait at each point and stare at you if you come close. What changes is **how they decide it**. Behind each one, a board shows its brain and which part it is using at every moment.

## 🧠 Three ways of thinking

| | How it decides | Good for | In return |
|---|---|---|---|
| 🦜 **TSM** | A `switch` with the states and a timer, all in one script | Small behaviors | Gets messy with many states |
| 🐥 **State Driven** | Each state is a class that knows which one comes next | Quite a few states | More files, and each state knows about the others |
| 🦆 **Behavior Tree** | A tree checked every frame, in order of importance | Combining and reordering actions | The pieces of the tree have to be built first |

## 🎮 Controls

- **Arrows** or **WASD**: up and down to walk, left and right to turn.
- **E** next to a sign, or **click** on it: explains the technique of that bird.

## 🧩 How it is made

- **[BirdBody](Assets/Scripts/Shared/BirdBody.cs)**: what a bird can do (walk, wait, look). It decides nothing.
- **[BirdSettings](Assets/Scripts/Shared/BirdSettings.cs)**: speed, distances and waiting time, the same for all three.
- **[PatrolTSM](Assets/Scripts/TSM/PatrolTSM.cs)**, **[PatrolStateDriven](Assets/Scripts/StateDriven/PatrolStateDriven.cs)** and **[BirdBT](Assets/Scripts/BehaviorTree/BirdBT.cs)**: the three brains.
- **[Diagrams](Assets/Scripts/Diagrams)**: the boards. They only read the brain, so they can be removed without touching anything else.

## 🚀 Try it

1. Clone the repository:
   ```bash
   git clone https://github.com/LauraEnjuto/IA-Behaviors.git
   ```
2. Open the project with **Unity 6** (6000.0.53f1).
3. Open `Assets/Scenes/Three Brains.unity` and press **Play**.

`TSM Basic`, `StateDriven` and `BehaviorTree` have each bird on its own. The values can be changed in `Assets/Settings/BirdSettings.asset`.

## 🌱 Where it started

It began with a bird made of cubes and a red capsule. This version puts the three techniques together and shows what used to be only in the code.

## 🙌 Credits

- Models and sounds by [Kenney](https://kenney.nl) (CC0): Cube Pets, Mini Characters, Nature Kit and Interface Sounds.
- [Outfit](https://github.com/Outfitio/Outfit-Fonts) typeface (SIL Open Font License).
