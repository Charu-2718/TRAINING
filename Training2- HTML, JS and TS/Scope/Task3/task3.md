
#  Features Implemented (TypeScript Version – Deliverable 3)

This document outlines the features implemented in the TypeScript-based Item Manager application, with a strong emphasis on TypeScript principles like interfaces, object-oriented design, type annotations, and DOM safety.

---

##  TypeScript Principles Used

- **Interface**: Defines structure of the `Item` object.
- **Class-based structure**: Encapsulates logic in an `ItemManager` class.
- **Type Annotations**: Used extensively for variables, parameters, and return types.
- **DOM Safety**: All DOM elements accessed with correct types (e.g., `HTMLFormElement`, `HTMLInputElement`).
- **Encapsulation**: Internal logic is private where appropriate using `private` keyword.
- **Strict Typing**: Enforced with a configured `tsconfig.json`.

---

##  Add Items

- Form contains fields: `Name`, `Category`, `Description`, and `Price`.
- Category input is a dropdown with predefined options: `Books`, `Contacts`, `Electronics`, `Clothing`, `Other`.
- Validation ensures all fields are filled with valid data.
- Form input values are strictly typed.
- User feedback shown using alerts or in-page messages.
- Items are added to a typed array of `Item` objects.

```ts
interface Item {
  id: number;
  name: string;
  category: string;
  description: string;
  price: number;
}
```

---

##  Display Items in Table

- Dynamically renders a table showing:
  - Name
  - Category
  - Description
  - Price
  - Actions (Edit / Delete)
- Responsive and styled using modern CSS.
- Displays a "No items available" message if the table is empty.
- Smooth UI experience with hover effects and row updates.

---

##  Edit Items

- Clicking "Edit" populates the form with the selected item’s data.
- Updates form mode from "Add Item" ➝ "Update Item".
- Maintains `editingItemId: number | null` to track update state.
- Updates the existing item in the array while preserving its `id`.
- Scrolls smoothly to the form for quick editing using:
  ```ts
  form.scrollIntoView({ behavior: "smooth" });
  ```

---

##  Delete Items

- Clicking "Delete" triggers a confirmation prompt via `confirm()`.
- Upon confirmation, the item is removed from the `items` array.
- Type-safe filtering is done using:
  ```ts
  this.items = this.items.filter(item => item.id !== id);
  ```
- Shows a success message after deletion.

---

##  Additional Notes

- Uses `tsconfig.json` with recommended compiler options:
  ```json
  {
    "compilerOptions": {
      "target": "es6",
      "module": "es6",
      "strict": true,
      "outDir": "dist"
    },
    "include": ["script.ts"]
  }
  ```

- Exposes edit/delete functions globally using:
  ```ts
  (window as any).editItem = (id: number) => itemManager.editItem(id);
  ```

- The code is modular, readable, and adheres to modern TypeScript standards.

---

##  Summary

This implementation not only covers the core functionality of item management but also serves as a practical demonstration of:
- Clean code organization using classes
- Strict type enforcement for safer code
- DOM interactions in a type-safe manner
- Real-world usage of interfaces and encapsulation

This makes the project a great template for beginners looking to apply TypeScript in interactive web applications.
