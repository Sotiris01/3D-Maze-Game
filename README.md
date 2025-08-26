# 3D Maze Game 🎮

A 3D maze puzzle game built with Unity where players navigate through multiple levels while breaking blocks with hammers to find their path to victory.

## 🎯 Game Overview

**Objective**: Navigate through a 4-level 3D maze and reach the top level to win!

**Core Gameplay**: 
- Break blocks using hammers to create paths
- Collect small hammers to replenish your tools
- Race against time as your score decreases every second
- Reach the final level (Level 4) and press 'E' to win

## 🕹️ Controls

| Key | Action |
|-----|--------|
| **Left Mouse Button** | Collect small hammers |
| **H** | Strike blocks with hammer |
| **E** | End game (Win if at top level) |
| **X** | Surrender (Quit game) |

## 🧱 Block Types

The maze consists of different colored blocks:
- **R** - Red blocks
- **B** - Blue blocks  
- **G** - Green blocks
- **T1, T2, T3** - Special blocks with different properties
- **E** - Empty spaces (walkable paths)

## 🔨 Hammer System

- **Main Hammer**: Starts with 100 HP, loses 10 HP per strike
- **Small Hammers**: Randomly spawn when blocks are destroyed (66% chance)
- **Visual Feedback**: Hammer appearance changes based on remaining HP
- **Resource Management**: When hammer breaks, you lose 50 points and use next hammer

## 📊 Scoring System

- **Starting Score**: N×N (256 points for 16×16 maze)
- **Time Penalty**: -1 point every second
- **Hammer Penalty**: -50 points when a hammer breaks
- **Goal**: Reach the top with the highest score possible

## 🎪 Special Effects

- **Block Fragments**: Destroyed blocks create 4-8 physics-based fragments
- **Raycast Precision**: Accurate block targeting using Unity's raycast system  
- **Hammer Animation**: Animated striking effects
- **UI Feedback**: Real-time score and hammer count display

## 🏗️ Technical Features

- **Multi-Level Design**: 4 vertical levels (16×16 grid each)
- **Random Spawn**: Player spawns at random valid position on first level
- **Invisible Boundaries**: Automatic maze wall generation
- **File-Based Levels**: Maze layout loaded from `.maz` files
- **Modular Architecture**: Clean separation of game systems

## 🚀 Getting Started

### Prerequisites
- Unity 2019.4 or later
- Basic understanding of Unity navigation

### Installation
1. Clone this repository
2. Open the project in Unity
3. Load the main scene from `Assets/Scenes/`
4. Press Play to start the game

### Custom Maze Files
The game loads maze layouts from `.maz` files with the following format:
```
L=4          // Number of levels
N=16         // Grid size (NxN)
K=5          // Starting hammers
LEVEL 1
R R E G B... // Grid layout using block codes
...
```

## 🎮 Gameplay Tips

1. **Plan Your Route**: Study the maze layout before breaking blocks
2. **Conserve Hammers**: Each hammer is precious - use them wisely
3. **Collect Power-ups**: Always grab small hammers when they appear
4. **Time Management**: Balance speed with strategic block breaking
5. **Vertical Navigation**: Remember you need to reach higher levels

## 🛠️ Development

### Project Structure
```
Assets/
├── Scripts/           # C# game logic
├── Materials/         # Block and hammer materials  
├── Prefabs/          # Game objects (cubes, hammers, UI)
├── Scenes/           # Game scenes
└── Boot_Files/       # Maze definition files
```

### Key Scripts
- `boot_maze.cs` - Main game manager and maze loader
- `hammer.cs` - Hammer mechanics and durability system
- `cube_s.cs` - Block behavior and destruction
- `fragments_s.cs` - Physics fragments system
- `little_hammer.cs` - Collectible hammer items

## 🎨 Assets

The game uses various Unity materials and prefabs:
- Colored cube prefabs (Red, Blue, Green)
- Hammer models with durability indicators
- Fragment particle effects
- UI canvas for score display

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

## 🎯 Future Enhancements

- [ ] Multiple maze files support
- [ ] Difficulty levels
- [ ] Sound effects and music
- [ ] Enhanced visual effects
- [ ] Multiplayer support
- [ ] Level editor
- [ ] Achievement system

## 📞 Contact

Feel free to reach out if you have questions or suggestions!

---

**Enjoy breaking blocks and conquering the maze! 🏆**
