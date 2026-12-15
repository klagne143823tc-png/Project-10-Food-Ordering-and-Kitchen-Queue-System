# Food Ordering UI — Visual Studio 2022

## What is included

- `Food Ordering and Kitchen Queue System/DesignProgressControl.cs` — reusable WinForms control showing the project at **70%**.
- `Food Ordering and Kitchen Queue System/FoodMenuItem.cs` — class that holds a menu item's name, category, price, availability, and photo file.
- `Food Ordering and Kitchen Queue System/FoodMenuCatalog.cs` — one shared sample menu for ordering, kitchen, and menu management screens.
- `Food Ordering and Kitchen Queue System/MenuItemCard.cs` — reusable user control that displays one menu item on a warm paper card with layered edges and raises a selection event.
- `Food Ordering and Kitchen Queue System/Images/` — menu-photo thumbnails cropped from the supplied reference and copied beside the app when it builds.
- `Food Ordering and Kitchen Queue System/DemoPaymentQrControl.cs` — scannable demonstration QR control for order 1053 and ₱635.04; it does not process a payment.
- `Food Ordering and Kitchen Queue System/Dashboard.cs` — adds the progress control and menu item cards to the existing dashboard and New Order form.
- `Food Ordering and Kitchen Queue System/AppScreenBuilder.cs` — supplies matching layouts for the stand-alone New Order, Kitchen queue, Ready orders, Menu availability, Payment and receipt, and Reports forms. These screens are created in each form constructor so they also appear when the forms open in Visual Studio's designer.
- `Design Preview.svg` — picture preview of the dashboard style.
- `Menu Preview.svg` and `Receipt Preview.svg` — menu and receipt picture previews.
- `New Order 3D Preview.svg` — menu-card preview with the warm paper stack style and the same food photos used by the form.
- Reviewed UI layout and box alignment
## Open and run it

1. Open `Food Ordering and Kitchen Queue System.sln` in Visual Studio 2022.
2. In Solution Explorer, expand the project and locate `Dashboard.cs`.
3. Open `Dashboard.Designer.cs` to see the form's existing WinForms layout and its controls.
4. Open `FoodMenuItem.cs` to see the menu data class. Each item is created with a name, category, price, and optional availability.
5. Open `MenuItemCard.cs` to see the reusable `UserControl`. It displays the model's values, paints a warm paper face and stacked edges, loads the matching menu photo, and signals selection through `ItemSelected`.
6. Open `DesignProgressControl.cs` to see the reusable progress control. Its value is set to 70 in `Dashboard.cs`.
7. Open `DemoPaymentQrControl.cs` to see the sample QR drawing control. Its text identifies a demo order and amount and is not connected to a payment provider.
8. Open `Dashboard.cs` to see how the form creates the controls, positions menu cards, displays the QR, and handles menu-item selection.
9. Open `AppScreenBuilder.cs` to see the page layouts used by the stand-alone forms. Open `Kitchen queue.cs`, `New Order.cs`, `Ready orders.cs`, `Menu availabilty.cs`, `Payment Receipt.cs`, or `Reports.cs` in Design view to see the corresponding page.
10. Press **F5** to run the project. Sign in, then use the dashboard sidebar to navigate. Select an available menu card to update the sample-order message. The progress bar is visible in the dashboard header.

## Change the progress value

In `Dashboard.cs`, change `new DesignProgressControl(70)` to another number from 0 to 100. The progress bar and percentage label update together.

## Add another menu item

Add a `new FoodMenuItem("Item name", "Category", price)` entry in the `items` array in `Dashboard.cs`, then add a matching point to the `positions` array so the new card has a place on the form.

This milestone is a visual and interaction preview with sample menu data. The payment QR is a scannable demo payload only; it does not transfer money. Connect a payment-provider-issued QR before accepting live payments. The preview does not yet save real orders or connect to a database.
