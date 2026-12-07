# AdventureGame – Find the Treasure

## Project Description

AdventureGame is a text-based adventure game developed in C# using object-oriented programming. The player explores different rooms, collects items, interacts with objects, encounters enemies, and solves obstacles to find the hidden treasure.

The main objective is to obtain the treasure while surviving the dangers inside the game.

## Technologies Used

- C#
- .NET 10
- xUnit
- Visual Studio Code
- Git
- GitHub

## Game Features

- Movement between connected rooms.
- Inventory management.
- Item collection and usage.
- Doors and keys.
- Dark rooms and lamps.
- Goblin encounters.
- Grue hazards.
- Interactive objects and levers.
- Treasure chest and treasure.
- Command validation.

## System Requirements

- .NET 10 SDK
- Git
- Terminal or Command Prompt

## Installation and Execution

### 1. Clone the repository

```bash
git clone https://github.com/aehs0813-sudo/AdventureGame.git
```

### 2. Enter the project directory

```bash
cd AdventureGame
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Build the project

```bash
dotnet build
```

### 5. Run the automated tests

```bash
dotnet test
```

### 6. Run the game

```bash
dotnet run --project src/AdventureGame
```

## Game Commands

| Command | Description |
|---|---|
| GO | Move in a specified direction. |
| LOOK | Examine the current room. |
| TAKE | Collect an item. |
| DROP | Remove an item from the inventory. |
| INVENTORY | Display the player's inventory. |
| USE | Use an item. |
| OPEN | Open an object. |
| INTERACT | Interact with an object. |
| QUIT | Exit the game. |

## Project Structure

- `src/AdventureGame` – Main game source code.
- `tests/AdventureGame.Tests` – Automated unit tests.
- `AdventureGame.slnx` – Project solution.
- `RTM.MD` – Requirement Traceability Matrix.
- `README.md` – Project documentation.
- `.gitignore` – Git exclusion rules.

## Testing

The project uses xUnit to verify different game mechanics and behaviors.

Previous test execution results:

- Total tests: 100
- Passed: 100
- Failed: 0
- Skipped: 0

## Requirement Traceability Matrix

The `RTM.MD` document contains the relationship between project requirements, source code, and related automated tests.

## Academic Purpose

This project was developed as part of the COMP2400 Object-Oriented Programming course to demonstrate programming concepts, software development, automated testing, and version control.