"use strict";
class ItemManager {
    constructor(form, tableBody, nameInput, categoryInput, descriptionInput, priceInput, cancelBtn) {
        this.form = form;
        this.tableBody = tableBody;
        this.nameInput = nameInput;
        this.categoryInput = categoryInput;
        this.descriptionInput = descriptionInput;
        this.priceInput = priceInput;
        this.cancelBtn = cancelBtn;
        this.items = [];
        this.currentId = 1;
        this.editingId = null;
        this.init();
    }
    init() {
        this.form.addEventListener('submit', this.handleFormSubmit.bind(this));
        this.cancelBtn.addEventListener('click', this.cancelEdit.bind(this));
        this.renderTable();
    }
    handleFormSubmit(event) {
        event.preventDefault();
        const name = this.nameInput.value.trim();
        const category = this.categoryInput.value;
        const description = this.descriptionInput.value.trim();
        const price = parseFloat(this.priceInput.value);
        if (!name || !category || !description || isNaN(price)) {
            alert("All fields are required!");
            return;
        }
        if (this.editingId !== null) {
            // Update existing item
            const item = this.items.find(i => i.id === this.editingId);
            if (item) {
                item.name = name;
                item.category = category;
                item.description = description;
                item.price = price;
            }
            this.editingId = null;
            this.cancelBtn.style.display = 'none';
        }
        else {
            // Add new item
            const newItem = {
                id: this.currentId++,
                name,
                category,
                description,
                price
            };
            this.items.push(newItem);
        }
        this.resetForm();
        this.renderTable();
    }
    resetForm() {
        this.form.reset();
        this.nameInput.focus();
    }
    cancelEdit() {
        this.editingId = null;
        this.resetForm();
        this.cancelBtn.style.display = 'none';
    }
    renderTable() {
        this.tableBody.innerHTML = '';
        this.items.forEach(item => {
            const row = document.createElement('tr');
            row.innerHTML = `
        <td>${item.name}</td>
        <td>${item.category}</td>
        <td>${item.description}</td>
        <td>₹${item.price.toFixed(2)}</td>
        <td>
          <button class="edit-btn" data-id="${item.id}">Edit</button>
          <button class="delete-btn" data-id="${item.id}">Delete</button>
        </td>
      `;
            this.tableBody.appendChild(row);
        });
        this.attachButtonHandlers();
    }
    attachButtonHandlers() {
        this.tableBody.querySelectorAll('.edit-btn').forEach(btn => {
            const id = Number(btn.dataset.id);
            btn.addEventListener('click', () => this.editItem(id));
        });
        this.tableBody.querySelectorAll('.delete-btn').forEach(btn => {
            const id = Number(btn.dataset.id);
            btn.addEventListener('click', () => this.deleteItem(id));
        });
    }
    editItem(id) {
        const item = this.items.find(i => i.id === id);
        if (!item)
            return;
        this.nameInput.value = item.name;
        this.categoryInput.value = item.category;
        this.descriptionInput.value = item.description;
        this.priceInput.value = item.price.toString();
        this.editingId = id;
        this.cancelBtn.style.display = 'inline';
    }
    deleteItem(id) {
        if (confirm("Are you sure you want to delete this item?")) {
            this.items = this.items.filter(i => i.id !== id);
            this.renderTable();
        }
    }
}
// Initialize app
document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById('itemForm');
    const nameInput = document.getElementById('itemName');
    const categoryInput = document.getElementById('itemCategory');
    const descInput = document.getElementById('itemDescription');
    const priceInput = document.getElementById('itemPrice');
    const tableBody = document.querySelector('#itemTable tbody');
    const cancelBtn = document.getElementById('cancelEdit');
    new ItemManager(form, tableBody, nameInput, categoryInput, descInput, priceInput, cancelBtn);
});
