:::writing{variant="document" id="63821"}
# Requirement Traceability Matrix (RTM)
## AdventureGame – Find the Treasure

**Project:** AdventureGame  
**Programming Language:** C#  
**Framework:** .NET 10  
**Testing Framework:** xUnit  
**Requirements Reference:** Adventure Game Capstone Instructions and implemented game features.

---

## 1. Functional Requirements

| ID | Requirement | Implementation / Source | Related Test Files | Status |
|---|---|---|---|---|
| FR-01 | The player can move between connected rooms. | Player.cs, Room.cs | RoomConnectionTests.cs, PlayerTests.cs | Implemented |
| FR-02 | The player can examine the current room. | Program.cs, Room.cs | RoomTests.cs, CommandDispatchTests.cs | Implemented |
| FR-03 | The player can take items and add them to the inventory. | Player.cs, Item.cs | TakeTests.cs, PlayerTests.cs | Implemented |
| FR-04 | The player can drop items from the inventory. | Player.cs, Item.cs | PlayerTests.cs | Implemented |
| FR-05 | The player can view the inventory. | Program.cs, Player.cs | PlayerTests.cs, CommandDispatchTests.cs | Implemented |
| FR-06 | The player can use items. | Item.cs, Lamp.cs, Potion.cs, Weapon.cs | ItemTests.cs, ItemUseTests.cs | Implemented |
| FR-07 | The lamp provides light in dark rooms. | Lamp.cs, Room.cs | LampTests.cs, DarknessStateTests.cs | Implemented |
| FR-08 | Darkness creates a danger involving the Grue. | Program.cs, Player.cs | DarknessStateTests.cs, GrueCommandTests.cs | Implemented |
| FR-09 | The player can encounter the Goblin. | Goblin.cs, Player.cs | GoblinTests.cs | Implemented |
| FR-10 | The player can interact with objects in the environment. | IInteractable.cs, Program.cs | InteractableTests.cs, LeverTests.cs | Implemented |
| FR-11 | The player can open doors with the appropriate key. | Door.cs, Player.cs | DoorTests.cs | Implemented |
| FR-12 | The player can unlock and open the treasure chest. | TreasureChest.cs | TreasureChestTests.cs | Implemented |
| FR-13 | The player can obtain the treasure. | TreasureChest.cs, Player.cs | TreasureChestTests.cs, TakeTests.cs | Implemented |
| FR-14 | The game handles invalid commands and input. | Program.cs | InputTests.cs, CommandDispatchTests.cs | Implemented |

The related test files identify potential verification sources. Individual test methods and exact requirement coverage must be confirmed during final verification.

---

## 2. Object-Oriented Programming Requirements

| ID | Requirement | Implementation | Status |
|---|---|---|---|
| OOP-01 | Encapsulation | Classes use controlled access to protect object data and state. | Implemented |
| OOP-02 | Inheritance | Lamp, Potion, and Weapon inherit from Item. | Implemented |
| OOP-03 | Abstract Classes | Old Coin, Iron Key, Brass Token, Copper Ring, all found as well in Item. | Pending |
| OOP-04 | Interfaces | The project includes ICommand, IOpenable, and IInteractable. | Implemented |
| OOP-05 | Polymorphism | Derived item classes override item-use behavior. | Implemented |

---

## 3. Testing and Verification

The project includes a separate xUnit test project located at:

`tests/AdventureGame.Tests`

The test project includes files related to player movement, rooms, commands, items, darkness, the Grue, the Goblin, interactions, doors, levers, and the treasure chest.

### Previous Test Execution Results

| Result | Number |
|---|---:|
| Total Tests | 100 |
| Passed | 100 |
| Failed | 0 |
| Skipped | 0 |
| Success Rate | 100% |

Command used to execute the tests:

`dotnet test`

The tests must be executed again after any final source code changes.

---

## 4. Repository and Documentation Requirements

| ID | Requirement | Evidence | Status |
|---|---|---|---|
| REPO-01 | The repository contains the game solution and source code. | AdventureGame.slnx, src/AdventureGame | Present |
| REPO-02 | The repository contains a test project. | tests/AdventureGame.Tests | Present |
| REPO-03 | The repository includes a .gitignore file. | .gitignore | Present |
| REPO-04 | The repository includes a README with clone, restore, build, test, and run instructions. | README.md | Needs completion |
| REPO-05 | The repository includes a Requirement Traceability Matrix. | RTM.MD | Present locally; final verification pending |
| REPO-06 | The repository demonstrates incremental development through Git commits. | Git commit history | Needs final verification |

---

## 5. Additional Feature

| ID | Feature | Implementation | Status |
|---|---|---|---|
| BONUS-01 | MAP command to display the game map. | Not found in the previously reviewed project. | Not implemented |

The MAP command is an optional bonus feature.

---

## 6. Final Verification Notes

The AdventureGame project includes its game source code, a separate xUnit test project, and supporting documentation.

The previous test execution reported 100 successful tests with no failures or skipped tests.

The following items require final verification before submission:

1. Confirm the implementation of all five object-oriented programming concepts.
2. Complete the README.md documentation.
3. Confirm individual test coverage and source code references.
4. Execute the complete test suite after final changes.
5. Verify the GitHub commit history and repository contents.
6. Ensure that the final documentation is available in the main branch.
:::