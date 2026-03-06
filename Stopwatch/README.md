# Stopwatch Application - Group Project

This is a WPF (Windows Presentation Foundation) desktop application that implements a functional stopwatch using C# and Test-Driven Development (TDD). 

## Group Collaboration Breakdown

This project was built collaboratively using three separate Git branches:
1. `feature/core-logic` (Part 1 - Group Member 1): Defines the Stopwatch math, tick logic, and comprehensive unit tests using xUnit.
2. `feature/ui-design` (Part 2 - Group Member 2): Creates the `MainWindow.xaml` UI and integrates the buttons with the core logic.
3. `feature/documentation-and-polish` (Part 3 - Group Member 3): Implements the rigorous formatting requirements `00:00:00 (hh:mm:ss)`, handles XML Documentation on methods, and finishes this README.

## Features Included

- **Start**: Begins the timer from 00:00:00 (hh:mm:ss). Continues incrementing seconds up to minutes and hours.
- **Pause**: Halts the stopwatch temporarily while preserving the current elapsed time.
- **Resume**: Continues the stopwatch from the exact moment it was paused.
- **Reset**: Instantly resets the elapsed time to 00:00:00 without starting.
- **Stop**: Permanently stops the stopwatch cycle (cannot resume), leaving the final time displayed on the screen.

## How to Run the App
1. Open up a terminal/command prompt.
2. Navigate to the `StopwatchApp` folder within this repository.
3. Run `dotnet run` or open the `StopwatchApp.sln` solution using Visual Studio 2022 and click **Start (F5)**.

## How to Run Tests
1. Navigate to the `StopwatchApp.Tests` folder.
2. Run `dotnet test`.

## Technical Requirements
- Loops and conditionals handle timer tick updates inside `StopwatchModel.cs`.
- The `MainWindow.xaml.cs` contains Button event `if/else` logic.
- Time format defaults to exactly `00:00:00 (hh:mm:ss)` and stays formatted regardless.
- XML comments describe classes and methods throughout `StopwatchModel.cs` and `MainWindow.xaml.cs`.
