# inventory-manager

A console-based inventory management system written in C# (.NET Framework). Built as a deliberate exercise in object-oriented design, LINQ-based data querying, and file persistence — with an intentional refactoring study included in the source.

---

## Problem

Managing a simple stock inventory by hand — tracking item names, costs, and quantities — is error-prone without structured tooling. This project addresses that by providing a persistent, menu-driven console application that survives between sessions via flat-file storage.

---

## Solution

A three-class architecture separates concerns cleanly:

- **`Item`** — data model holding name, cost, and quantity with a formatted `ToString()` override
- **`Inventory`** — all business logic: add, delete, search, sort, load, and save
- **`Program`** — UI layer, input validation, and the main menu loop

Data is persisted to a local CSV file (`Inventory.txt`) on exit and reloaded on startup, so the inventory state is maintained between runs.

---

## Features

- Add items by name, cost, and quantity (auto-merges duplicates)
- Search by name (case-insensitive)
- Delete by exact quantity or remove all instances
- Sort inventory by name (ascending) or cost (descending)
- Capacity-limited to 100 total units with live tracking
- Persistent CSV storage — loads on startup, saves on exit
- Input validation throughout — no unhandled crashes on bad input

---

## Technical Highlights

| Concept | Where |
|---|---|
| **OOP — encapsulation** | `Inventory` exposes only public methods; `ItemList` is private |
| **Computed property** | `Capacity => ItemList.Sum(i => i.Quantity)` — recalculates live |
| **LINQ queries** | `FirstOrDefault`, `Sum`, `OrderBy`, `OrderByDescending` used throughout |
| **Input validation** | `int.TryParse` / `double.TryParse` pattern used consistently |
| **File I/O** | `StreamReader`/`StreamWriter` with CSV parsing and `try/catch` for missing files |
| **String normalisation** | `TitleCase` applied on item entry; `OrdinalIgnoreCase` for all comparisons |
| **Iterative refactoring** | `DeleteItemOLD` is deliberately preserved alongside `DeleteItem` to document the evolution from an if-heavy approach to early-return + `Math.Min` guard |

---

## Refactoring Study

The `DeleteItem` method exists in two versions inside `Program.cs`. `DeleteItemOLD` is kept intentionally as a before/after comparison — it handles the same logic but with nested conditionals and a missing null-return path. The newer `DeleteItem` uses an early-return pattern and replaces the manual clamp with `Math.Min(result, item.Quantity)`. This was a conscious decision to document the learning process, not an oversight.

---

## How to Run

**Requirements:** Windows, Visual Studio (any recent version), .NET Framework 4.x

```
1. Clone the repository
2. Open iNVENTORY.sln in Visual Studio
3. Build and run (F5)
```

On first run, no `Inventory.txt` file is needed — the app handles a missing file gracefully. On exit, the file is created automatically.

---

## Language & Stack

- **Language:** C# (.NET Framework 4.x)
- **IDE:** Visual Studio
- **Storage:** Plain-text CSV (no database dependency)

---

## Status

Complete and functional. Potential extensions include category tagging, low-stock alerts, and a price-history log.
