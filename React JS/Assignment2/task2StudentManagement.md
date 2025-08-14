# Student & Course Management System (React + ASP.NET Core)

This is a simple CRUD application that allows managing **Students** and **Courses** via a React frontend connected to an ASP.NET Core Web API backend.

---

##  Folder Structure (React Frontend)

```
src/
├── App.jsx
├── index.js
├── api/
│   └── studentApi.js
├── components/
│   ├── Navbar.jsx
│   ├── StudentList.jsx
│   ├── StudentForm.jsx
│   ├── StudentEdit.jsx
└── styles/
    └── styles.css
```

---

---

##  src/components/StudentList.jsx

### Purpose:
Displays all students and allows editing or deleting them.

### Key Parts:

```js
useEffect(() => {
  loadStudents();
}, []);
```
Fetches students on component mount.

```js
const loadStudents = async () => {
  const data = await getStudents();
  setStudents(data);
};
```
Gets student list from backend.

```js
const handleDelete = async (id) => {
  if (window.confirm("Are you sure...?")) {
    const res = await deleteStudent(id);
    if (res.ok) loadStudents();
    else alert("Delete failed");
  }
};
```
Deletes a student and refreshes the list.

```js
<button onClick={() => navigate("/students/edit", { state: student })}>Edit</button>
```
Navigates to student edit page with selected student data.

---

##  src/components/StudentEdit.jsx

### Purpose:
Allows editing a selected student using a form.

### Key Parts:

```js
const student = location.state;
const [form, setForm] = useState({...student});
```
Loads selected student data and initializes form state.

```js
const onChange = (e) => {
  setForm({ ...form, [e.target.name]: e.target.value });
};
```
Updates form state on input changes.

```js
const submit = async (e) => {
  e.preventDefault();
  const res = await updateStudent(form.id, form);
  res.ok ? navigate("/students") : alert("Update failed");
};
```
Submits updated student to backend and redirects on success.

---

##  src/components/StudentForm.jsx

### Purpose:
Form to add a new student.

### Key Parts:

```js
const [form, setForm] = useState({
  firstName: "", lastName: "", email: "", phoneNumber: "",
  department: "", year: 1, gpa: 0, courseName: ""
});
```
Sets up initial form state.

```js
const onChange = (e) => {
  setForm({ ...form, [e.target.name]: e.target.value });
};
```
Updates form fields dynamically.

```js
const submit = async (e) => {
  e.preventDefault();
  const res = await createStudent(form);
  res.ok ? navigate("/students") : alert("Error");
};
```
Creates new student via API and redirects on success.

---

##  src/styles/styles.css

### Purpose:
Handles overall UI styling.

### Common Classes:

```css
.container {
  max-width: 800px;
  margin: 2rem auto;
}
```
Centers and adds spacing to the main container.

```css
.btn, .btn-small {
  padding: 8px 12px;
  border: none;
  cursor: pointer;
}
```
Button styles with consistent padding and behavior.

```css
.danger {
  background-color: #f44336;
}
```
Highlights the delete button in red to indicate danger.

---

##   Concepts

### 1. Form Validation

```jsx
<input
  name="email"
  type="email"
  value={form.email}
  onChange={onChange}
  required
/>
```
- `type="email"` ensures valid format
- `required` blocks empty submissions

---

### 2. Error Handling

```js
try {
  const res = await createStudent(form);
  if (res.ok) navigate("/students");
  else alert("Error saving student");
} catch (err) {
  alert("Server error occurred");
}
```
Gracefully handles API failures using `try-catch`.

---

### 3. Loading State Example

```js
const [loading, setLoading] = useState(false);

const loadStudents = async () => {
  setLoading(true);
  const data = await getStudents();
  setStudents(data);
  setLoading(false);
};
```

```jsx
{loading ? <p>Loading...</p> : <table>...</table>}
```
Shows loading message while data is being fetched.

---

### 4. Delete Confirmation

```js
if (window.confirm("Are you sure you want to delete this?")) {
  await deleteStudent(id);
}
```
Ensures user confirmation before deletion.

---


## Features

- Clean, reusable UI components
- Full CRUD for Students 
- Routing with state transfer (`navigate` with `state`)
- Functional styling
- Form validation, error handling, and loading states

---
