# IA Behaviors

<p align="center">
  <a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-ff4f9a?style=for-the-badge" alt="Español" /></a>
  <a href="README.en.md"><img src="https://img.shields.io/badge/English-252d3f?style=for-the-badge" alt="English" /></a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6.0-8a66e0?style=flat-square&labelColor=141925&logo=unity&logoColor=white" alt="Unity 6.0" />
  <img src="https://img.shields.io/badge/C%23-.NET-1eb07a?style=flat-square&labelColor=141925&logo=dotnet&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/IA-FSM%20%2B%20Behavior%20Tree-1fa8a2?style=flat-square&labelColor=141925" alt="FSM + Behavior Tree" />
</p>

<p align="center">
  <a href="https://lauraenjuto.github.io/IA-Behaviors/"><img src="https://img.shields.io/badge/Ver%20en%20directo-%E2%86%92-1fa8a2?style=for-the-badge&labelColor=ff4f9a" alt="Ver la demo en directo" height="36" /></a>
</p>

<p align="center">
  <a href="https://lauraenjuto.github.io/IA-Behaviors/"><img src="three-brains.gif" alt="Los tres pájaros patrullan y miran a la chica mientras sus cerebros se iluminan" width="100%" /></a>
</p>

Tres pájaros que hacen **exactamente lo mismo**: patrullan, esperan en cada punto y se quedan mirándote si te acercas. Lo que cambia es **cómo lo deciden**. Detrás de cada uno, una pizarra muestra su cerebro y qué parte está usando en cada momento.

## 🧠 Tres formas de pensar

| | Cómo decide | Va bien para | A cambio |
|---|---|---|---|
| 🦜 **TSM** | Un `switch` con los estados y un temporizador, todo en un script | Comportamientos pequeños | Se complica al añadir muchos estados |
| 🐥 **State Driven** | Cada estado es una clase que sabe cuál viene después | Bastantes estados | Más archivos, y cada estado conoce a los demás |
| 🦆 **Behavior Tree** | Un árbol que se recorre en cada fotograma, por orden de importancia | Combinar y reordenar acciones | Hay que montar antes las piezas del árbol |

## 🎮 Controles

- **Flechas** o **WASD**: arriba y abajo para andar, izquierda y derecha para girar.
- **E** cerca de un letrero, o **clic** en él: explica la técnica de ese pájaro.

## 🧩 Cómo está hecho

- **[BirdBody](Assets/Scripts/Shared/BirdBody.cs)**: lo que un pájaro sabe hacer (andar, esperar, mirar). No decide nada.
- **[BirdSettings](Assets/Scripts/Shared/BirdSettings.cs)**: velocidad, distancias y espera, iguales para los tres.
- **[PatrolTSM](Assets/Scripts/TSM/PatrolTSM.cs)**, **[PatrolStateDriven](Assets/Scripts/StateDriven/PatrolStateDriven.cs)** y **[BirdBT](Assets/Scripts/BehaviorTree/BirdBT.cs)**: los tres cerebros.
- **[Diagrams](Assets/Scripts/Diagrams)**: las pizarras. Solo leen el cerebro, así que se pueden quitar sin tocar nada más.

## 🚀 Cómo probarlo

1. Clona el repositorio:
   ```bash
   git clone https://github.com/LauraEnjuto/IA-Behaviors.git
   ```
2. Abre el proyecto con **Unity 6** (6000.0.53f1).
3. Abre `Assets/Scenes/Three Brains.unity` y dale a **Play**.

En `TSM Basic`, `StateDriven` y `BehaviorTree` está cada pájaro por separado. Los valores se cambian en `Assets/Settings/BirdSettings.asset`.

## 🌱 De dónde viene

Empezó con un pájaro hecho de cubos y una cápsula roja. Esta versión pone las tres técnicas juntas y enseña lo que antes solo estaba en el código.

## 🙌 Créditos

- Modelos y sonidos de [Kenney](https://kenney.nl) (CC0): Cube Pets, Mini Characters, Nature Kit e Interface Sounds.
- Tipografía [Outfit](https://github.com/Outfitio/Outfit-Fonts) (SIL Open Font License).
