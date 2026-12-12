# Train Café
**2D Unity prototype · C# · In development**

A coffee shop inside a train carriage. The player moves between the counter and the passengers to make and serve coffee.

![Carriage interior study](./carriage.jpg)

<img src="./walk.gif" width="95" alt="Barista walk cycle">

*Carriage concept and character motion study from the project assets.*

## Designing for a narrow space

The carriage has a fixed end, but the player can keep walking towards it. The camera needs to stop first. I’m testing how much of the room should stay visible so the player can still see where to go next.

## Prototype notes

- **Movement** — character controls and a side-view walk cycle
- **Camera** — a follow camera with limits at the edges of the carriage
- **Coffee service** — customer orders and coffee machine interactions

## Code sample

[CoffeeMaker.cs](Assets/Scripts/CoffeeMaker.cs) tracks coffee and milk, checks the drink when the player serves it, and resets the ingredients after a successful pour. A latte also triggers `LattePrepared()` when a customer order is assigned.

This Unity component depends on the project's `CustomerOrder` class. The rest of the Unity project and the playable build are not included here.
