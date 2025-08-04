# 📚 Dynamic User Dashboard using DummyJSON API

This project is a web-based **User Dashboard** that dynamically fetches and displays user data from the [DummyJSON API](https://dummyjson.com). It allows interactive viewing of user profiles, their posts, todos, and carts along with comment loading and post editing functionality.

---

## 🚀 Features Implemented

### 🔹 1. Fetch and Display Users
- Users are fetched from the API endpoint `/users`.
- Displayed in the sidebar using a scrollable list.
- Each user card is clickable to load detailed data.

### 🔹 2. Detailed User View
When a user is clicked, the following data is fetched and displayed using parallel `Promise.all` API calls:
- **User Info**: First name, last name, email, phone.
- **Posts** (from `/posts/user/:id`)
  - Title and body
  - `View Comments` button for each post
  - `Edit Post` button
- **Todos** (from `/todos/user/:id`)
  - Rendered as a checklist
  - Completed items styled with green text and strikethrough
- **Carts** (from `/carts/user/:id`)
  - Shows total price, discounted total
  - Lists all products with title, quantity, price, discount, and thumbnail

### 🔹 3. View Comments
- Clicking `View Comments` fetches from `/comments/post/:id`
- Comments display below the post
- Button gets disabled after first click

### 🔹 4. Edit Post
- Clicking `Edit Post` shows a prompt with the current body prefilled
- Sends a `PUT` request to `/posts/:id` with updated body
- Reloads user detail on success

### 🔹 5. Styling
- Fully styled with custom CSS for a modern look
- Two-column layout: sidebar for users, main content for details
- Custom styles for:
  - `.user` cards (hoverable)
  - `.card` for each data block
  - `.view-comments-btn` for comments button
  - `.todo.done` for completed tasks
- Posts specifically have **yellow background**
- “View Comments” button has **green background** using `.view-comments-btn` class

---


