# Assignment: Build a Dynamic User Dashboard with DummyJSON API

### Goal

Create a simple but interactive frontend app using **plain HTML, CSS, and JavaScript**.  
You will **consume the public DummyJSON API** to display connected data about users, their posts, todos, carts, and comments.

---

## **Requirements**

### 1. Display Users

- On page load, fetch and display a list of users.
- When clicking on a user, show details about that user.

### 2. Show User Details

- After selecting a user, display key details (name, email, phone, etc).
- Also show their:
  - Posts
  - Todos
  - Carts

### 3. Show Posts and Comments

- When a user’s posts are listed, allow clicking each post.
- When clicked, fetch and show the comments and body for that post.

### 4. Show Todos

- List that user’s todos.
- Indicate if each todo is done or not.

### 5. Show Carts

- Show all carts for the selected user.
- Each cart should show overall totals.
- For each product in the cart, show its details (title, quantity, price, discount, thumbnail, etc).

### 6. Edit functionality

- You can add an edit functionality for either post or any comment for that selected user

---

## **Key Points**

- Use **async/await** to call the API.
- Keep your code modular and clean.
- No Framework
- Use modern HTML and CSS for a decent layout.
- **Do not hardcode IDs** — the user selection must be dynamic.
- Handle missing or empty data gracefully.

---

## **API Endpoint**

Explore all the API endpoints here: [https://dummyjson.com](https://dummyjson.com)

---
