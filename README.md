# Analog-Style Flappy Bird Game, Made with `vbPixelGameEngine`

![](screenshot.png)

## Description
This is an analog-style Flappy Bird game implementation without using sprites. The player controls a bird (represented as a red circle) by pressing the Space key, to navigate through green pipe obstacles that moves from right to left in a constant speed. The game is built with `vbPixelGameEngine`, a simple 2D game engine for desktop platforms in VB.NET.

## Requirements
- [.NET 10.0 Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- IDE: Visual Studio 2026, or Visual Studio Code
- Windows OS (the game targets Windows desktop)

## Features
- **Simple Graphics**: Uses basic geometric shapes (circles and rectangles) instead of sprite images
- **Smooth Physics**: Realistic gravity and jump mechanics for fluid gameplay
- **Sound System**: Complete audio experience with background music and sound effects
- **Score Tracking**: Points awarded for successfully passing through pipes
- **Game States**: Title screen, gameplay, pause, and game over states
- **Responsive Controls**: Immediate feedback to player input

## Installation and Running
1. Clone this repository to your local machine:
```bash
git clone https://github.com/Pac-Dessert1436/VBPGE-Flappy-Bird.git
```
2. Open the project in Visual Studio 2026 or Visual Studio Code (VS Code).
3. Restore dependencies using **NuGet package manager** in Visual Studio 2026, or via the `dotnet restore` command in VS Code.
4. Build and run the project:
   - In Visual Studio 2026, click **Start** or press **F5** to run the game.
   - In VS Code, use the `dotnet run` command in the terminal.

## Gameplay
- Press **SPACE** to make the bird jump/flap
- Press **P** to pause/resume the game
- Press **R** to restart after game over
- Press **ESC** to exit the game
- Navigate through the gaps between pipes to score points
- Avoid hitting the pipes or the screen boundaries

## Technical Details
- **Framework**: [.NET 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- **Language**: VB.NET
- **Game Engine**: vbPixelGameEngine
- **Audio Library**: NAudio (v2.2.1)
- **Viewport**: 800x600 pixels
- **Physics**: Gravity simulation with jump force mechanics
- **Collision Detection**: Circle-rectangle collision algorithm

## Project Structure
```
├── FlappyBird.vb         # Main game logic and implementation
├── SoundPlayer.vb        # Audio handling wrapper for NAudio
├── README.md             # This file
├── LICENSE               # BSD 3-Clause License
├── main_theme.mp3        # Background music
├── jumping.wav           # Jump sound effect
├── scoring.wav           # Score sound effect
└── game_over.wav         # Game over sound effect
```

## Audio Credits
The background music and sound effects used in this game are sourced from diverse fan-made games/mods related to Sonic the Hedgehog.

## License
This project is licensed under the BSD 3-Clause License. See the [LICENSE](LICENSE) file for details.