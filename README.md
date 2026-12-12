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

## Unity scripts

| Script | Role |
| --- | --- |
| [PlayerMovement.cs](Assets/Scripts/PlayerMovement.cs) | Moves the player horizontally and pauses movement during interactions. |
| [CameraFollow2D.cs](Assets/Scripts/CameraFollow2D.cs) | Smooths horizontal camera movement and keeps it inside the carriage bounds. |
| [CoffeeInteraction.cs](Assets/Scripts/CoffeeInteraction.cs) | Opens the coffee panel with **E** near the machine and closes it with **Escape**. |
| [CoffeeMaker.cs](Assets/Scripts/CoffeeMaker.cs) | Checks the ingredients and signals when a latte is ready. |
| [CustomerOrder.cs](Assets/Scripts/CustomerOrder.cs) | Tracks the order, displays a 60-second countdown and awards 10 coins for delivery. |

### How an order works

Press **E** near the customer to take a latte order. At the machine, add coffee and milk, then serve the drink. The coffee maker calls `CustomerOrder.LattePrepared()`. Return to the customer and press **E** to collect payment.

The countdown currently stops at zero without cancelling the order.

These scripts use Unity 2D physics, the legacy Input Manager and TextMesh Pro. The Unity scene, Inspector assignments and playable build are not included.
