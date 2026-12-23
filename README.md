# Task & Project Tracker

A C# console application for managing tasks (CET2007 assignment, Scenario 3).

## Features
- Add, view, search and sort tasks
- Update task status (ToDo, InProgress, Done)
- Bug tasks (inherits from TaskItem)
- JSON save/load (tasks.json)
- TXT logging (log.txt)
- Overdue/upcoming report export (report.txt)

## How to run
1. Open `TaskTracker-.slnx` in Visual Studio.
2. Press Ctrl+F5.
3. Choose options from the menu by typing a number.

## Design choices
- **Repository pattern:** `ITaskRepository` with `StorageService` (JSON), so storage can be swapped.
- **Inheritance and polymorphism:** `BugTask` extends `TaskItem` and overrides `GetSummary()`.
- **Encapsulation:** private task list in `TaskManager`; `Title` validation in `TaskItem`.
- **Algorithms:** linear search by ID, built-in sort by due date, manual bubble sort by priority.
- **Error handling:** try/catch around input and file I/O.

## Tests
Unit tests are in the `TaskTracker.Tests` project (xUnit, 8 tests).
