# Angular Control Flow Exercises — Study Notes

Reference notes for the exercises in `Angular - Exercises.pdf`, implemented in [`control-flow-exercises/`](./control-flow-exercises/).

- **Component logic:** `control-flow-exercises/src/app/app.ts`
- **Template:** `control-flow-exercises/src/app/app.html`
- **Styles:** `control-flow-exercises/src/app/app.css`

---

## Quick Cheat Sheet

| Syntax | Purpose | Example |
| --- | --- | --- |
| `{{ expr }}` | **Interpolation** — prints a value in HTML | `{{ student.name }}` |
| `[prop]="expr"` | **Property binding** — data goes *into* HTML | `[disabled]="product.stock === 0"` |
| `(event)="fn()"` | **Event binding** — events come *out of* HTML | `(click)="setDay(num)"` |
| `@for (item of list; track key)` | Loops through an array (`track` is required) | `@for (p of products; track p.id)` |
| `$index` | Current 0-based index inside `@for` | `{{ $index + 1 }}` (for serial numbers) |
| `@empty { ... }` | Shown right after `@for` when the array is empty | `No cities available` |
| `@if / @else if / @else` | Conditional rendering (top to bottom) | Grades, stock status, Show/Hide |
| `@switch / @case / @default` | Compare one value against exact matches (`===`) | Day of the week (1–7) |

---

## Exercise 2: Student Grades

**Goal:** Display a table of students and calculate each grade using `@if` / `@else if` / `@else`.

**Concepts learned:**
- **`@for` with `track`:** Angular requires a `track` expression so it can efficiently update only changed rows instead of re-rendering the whole table.
- **Top-down condition checking:** Checking `>= 90`, then `>= 75`, then `>= 60`, then `>= 35`, and finally `@else` guarantees each student matches exactly one branch.

```html
@for (student of students; track student.name) {
  <tr>
    <td>{{ student.name }}</td>
    <td>{{ student.marks }}</td>
    <td>
      @if (student.marks >= 90) {
        A+
      } @else if (student.marks >= 75) {
        A
      } @else if (student.marks >= 60) {
        B
      } @else if (student.marks >= 35) {
        C
      } @else {
        Fail
      }
    </td>
  </tr>
}
```

---

## Exercise 3: Product Stock Status

**Goal:** Display products with color-coded stock status and disable the **Purchase** button when stock is `0`.

**Concepts learned:**
- **Tracking by unique ID:** `track product.id` is safer than tracking by `name`, since IDs are unique.
- **Property binding `[disabled]`:** When the expression evaluates to `true`, the button is disabled.
- **Strict equality `===`:** Use `===` to compare values (`=` is only for assignment).
- **Range simplification:** After `@if (product.stock > 5)`, anything falling into `@else if (product.stock >= 1)` is automatically between `1` and `5`, and `@else` catches `0`.

```html
@if (product.stock > 5) {
  <span style="color: green">In Stock</span>
} @else if (product.stock >= 1) {
  <span style="color: orange">Low Stock</span>
} @else {
  <span style="color: red">Out of Stock</span>
}

<button [disabled]="product.stock === 0">Purchase</button>
```

---

## Exercise 4: Day of the Week

**Goal:** Create buttons `1` to `7` that update `day`, and display the matching weekday using `@switch` (with `@default` showing `"Invalid Day"`).

**Concepts learned:**
- **Event binding `(click)`:** Runs a component method when the user clicks a button.
- **Avoiding duplicate markup:** `@for (num of [1, 2, 3, 4, 5, 6, 7]; track num)` generates all 7 buttons cleanly.
- **`@switch` / `@case` / `@default`:** Cleaner than long `@if / @else if` chains when matching one variable against exact values. Uses strict equality (`===`), so `1` matches `@case (1)` (number), not `@case ('1')` (string).

```html
@for (num of [1, 2, 3, 4, 5, 6, 7]; track num) {
  <button (click)="setDay(num)">{{ num }}</button>
}

@switch (day) {
  @case (1) { Monday }
  @case (2) { Tuesday }
  ...
  @default { Invalid Day }
}
```

> **Watch out for spacing:** Always put a space between the HTML tag and the binding: `<button (click)="...">`, **not** `<button(click)="...">`.

---

## Exercise 5: City Management

**Goal:** Display cities with serial numbers (`$index`), allow deleting a city or clearing all, show `"No cities available"` via `@empty`, and toggle visibility with `@if`.

**Concepts learned:**
- **`$index`:** Built-in `@for` variable starting at `0`. Use `{{ $index + 1 }}` for 1-based serial numbers.
- **Array updates:**
  - `this.cities.splice(index, 1)` removes 1 item at `index`.
  - `this.cities = []` empties the whole array.
- **`@empty`:** Automatically renders when the `@for` collection has `0` items.
- **Boolean toggle:** `this.showCities = !this.showCities` flips `true` ↔ `false` for the Show/Hide button.

```html
<button (click)="toggleCities()">
  @if (showCities) { Hide Cities } @else { Show Cities }
</button>

<button (click)="clearAll()" [disabled]="cities.length === 0">Clear All</button>

@if (showCities) {
  <table>
    ...
    <tbody>
      @for (city of cities; track city) {
        <tr>
          <td>{{ $index + 1 }}</td>
          <td>{{ city }}</td>
          <td><button (click)="deleteCity($index)">Delete</button></td>
        </tr>
      } @empty {
        <tr>
          <td colspan="3">No cities available</td>
        </tr>
      }
    </tbody>
  </table>
}
```

---

## Running the Project

From the `Day 10` folder in PowerShell:

```powershell
cd control-flow-exercises
npm.cmd start
```

*(Using `npm.cmd` avoids the PowerShell script execution policy error on `npm.ps1`.)*

Then open **http://localhost:4200/** in your browser.
