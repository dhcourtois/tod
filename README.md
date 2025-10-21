# TOD: Text-Only Driver

A retro ASCII racing game with procedural track generation, multiple difficulty levels, and persistent scoring.

## Features

- **4 Difficulty Levels**: Fácil (130ms), Medio (95ms), Difícil (70ms), Pesadilla (45ms)
- **4 Track Levels**: Increasing curvature complexity from L1 to L4
- **Car Selection**: Choose from multiple ASCII car designs in `/cars`
- **Persistent Scoring**: Dual persistence to `scores.json` and `scores.txt`
- **Top 10 Scoreboard**: View the best scores with automatic ranking

## Building & Running

```powershell
cd src
dotnet build
dotnet run
```

## Command Line Options

```
--seed <int>       Seed for procedural generation (default: random)
--cars <path>      Path to car files directory (default: ./cars)
--width <int>      Console width (default: 80)
--height <int>     Console height (default: 30)
--scores <path>    Path to scores directory (default: %APPDATA%/TOD)
```

## Environment Variables

- `TOD_SCORES_PATH`: Override default scores directory
- `TOD_ASCII_SAFE=1`: Use `#` instead of `█` for walls (better terminal compatibility)

## Scores Files

Scores are saved in two formats:

1. **scores.json**: Structured JSON with full metadata
   - Automatic rotation to `.bak` on corruption
   - Used for scoreboard display

2. **scores.txt**: Human-readable log format
   - Format: `YYYY-MM-DDTHH:MM:SSZ | AAA | score | difficulty | L<level> | car`
   - Graceful fallback if file is locked

## Car Files

Place `.car` files in the `/cars` directory:

```
# name: My Car
# author: Your Name

000
```

- First line(s): Optional headers starting with `#`
- Blank line: Separator
- Sprite: ASCII art using `█`, `0`, and spaces only

## Controls

- **Arrow Keys**: Steer left/right
- **ESC**: Exit to menu

## Requirements

- .NET 9.0 or later
- Terminal: Minimum 40x20, recommended 80x30
