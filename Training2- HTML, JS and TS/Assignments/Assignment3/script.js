const API = 'https://dummyjson.com';

const userList = document.getElementById('user-list');
const userDetails = document.getElementById('user-details');
const localPostData = {}; 
let allUsers = [];

async function fetchData(endpoint) {
  const res = await fetch(`${API}/${endpoint}`);
  const data = await res.json();
  return data;
}

async function loadUsers() {
  const data = await fetchData('users');
  allUsers = data.users;

  userList.innerHTML = `
    <input type="text" id="search" placeholder="Search users..." />
    <div id="user-items"></div>
  `;

  document.getElementById('search').addEventListener('input', function () {
    const searchText = this.value.toLowerCase();
    const filteredUsers = allUsers.filter(user =>
      `${user.firstName} ${user.lastName}`.toLowerCase().includes(searchText)
    );
    displayUsers(filteredUsers);
  });

  displayUsers(allUsers);
}


function displayUsers(users) {
  const listOnly = document.getElementById('user-items');
  listOnly.innerHTML = '';

  users.forEach(user => {
    const div = document.createElement('div');
    div.className = 'user';
    div.textContent = `${user.firstName} ${user.lastName}`;
    div.onclick = () => loadUserDetails(user.id);
    listOnly.appendChild(div);
  });
}


async function loadUserDetails(userId) {
  const [user, postsData, todosData, cartsData] = await Promise.all([
    fetchData(`users/${userId}`),
    fetchData(`posts/user/${userId}`),
    fetchData(`todos/user/${userId}`),
    fetchData(`carts/user/${userId}`)
  ]);

  localPostData[userId] = postsData.posts;

  userDetails.innerHTML = `
    <h2>${user.firstName} ${user.lastName}</h2>
    <p>Email: ${user.email}</p>
    <p>Phone: ${user.phone}</p>
    <h3>Posts</h3>
    <div id="posts">${renderPosts(userId)}</div>
    <h3>Todos</h3>
    ${renderTodos(todosData.todos)}
    <h3>Carts</h3>
    ${renderCarts(cartsData.carts)}
  `;
}

function renderPosts(userId) {
  const posts = localPostData[userId];
  return posts.map(post => `
    <div class="card post-card" id="post-${post.id}">
      <h4>${post.title}</h4>
      <p id="post-body-${post.id}">${post.body}</p>
      <button class="view-comments-btn" onclick="loadComments(${post.id}, this)">View Comments</button>
      <div id="comments-${post.id}"></div>
      <button onclick="showEditBox(${userId}, ${post.id})">Edit Post</button>
      <div id="edit-box-${post.id}" style="display: none;">
        <textarea id="edit-input-${post.id}" rows="4" cols="50">${post.body}</textarea>
        <br/>
        <button onclick="updatePostBody(${userId}, ${post.id})">Save</button> 
        <button onclick="cancelEdit(${post.id})">Cancel</button> 
      </div>
    </div>
  `).join('');
}

async function loadComments(postId, btn) {
  const data = await fetchData(`comments/post/${postId}`);
  const container = document.getElementById(`comments-${postId}`);
  container.innerHTML = data.comments.map(c => `
    <div class="card"><strong>${c.user.username}:</strong> ${c.body}</div>
  `).join('');
  btn.disabled = true;
}

function renderTodos(todos) {
  const completed = todos.filter(todo => todo.completed).length;
  const pending = todos.length - completed;

  const todoList = todos.map(todo => `
    <li class="todo ${todo.completed ? 'done' : ''}">
      ${todo.todo}
    </li>
  `).join('');

  return `
    <p><strong>Completed:</strong> ${completed} | <strong>Pending:</strong> ${pending}</p>
    <ul>${todoList}</ul>
  `;
}

function renderCarts(carts) {
  return carts.map(cart => `
    <div class="card">
      <p><strong>Total:</strong> $${cart.total}</p>
      <p><strong>Discounted:</strong> $${cart.discountedTotal}</p>
      <ul>
        ${cart.products.map(p => `
          <li>
            <img src="${p.thumbnail}" alt="" width="50" />
            ${p.title} - Qty: ${p.quantity} - $${p.price} (−${p.discountPercentage}%)
          </li>
        `).join('')}
      </ul>
    </div>
  `).join('');
}

function showEditBox(userId, postId) {
  document.getElementById(`edit-box-${postId}`).style.display = 'block';
}

function cancelEdit(postId) {
  document.getElementById(`edit-box-${postId}`).style.display = 'none';
}

function updatePostBody(userId, postId) {
  const newBody = document.getElementById(`edit-input-${postId}`).value;
  const post = localPostData[userId].find(p => p.id === postId); 
  if (post) {
    post.body = newBody;
    document.getElementById(`post-body-${postId}`).textContent = newBody; 
    document.getElementById(`edit-box-${postId}`).style.display = 'none'; 
    alert('Post updated locally!');
  }
}

loadUsers();
