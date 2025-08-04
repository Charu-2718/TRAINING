interface Item {
  id: number;
  name: string;
  category: string;
  description: string;
  price: number;
}

class ItemManager {
  private items: Item[] = [];
  private currentId: number = 1;
  private editingId: number | null = null;

  constructor(
    private form: HTMLFormElement,
    private tableBody: HTMLTableSectionElement,
    private nameInput: HTMLInputElement,
    private categoryInput: HTMLSelectElement,
    private descriptionInput: HTMLInputElement,
    private priceInput: HTMLInputElement,
    private cancelBtn: HTMLButtonElement
  ) {
    this.init();
  }

  private init() {
    this.form.addEventListener('submit', this.handleFormSubmit.bind(this));
    this.cancelBtn.addEventListener('click', this.cancelEdit.bind(this));
    this.renderTable();
  }

  private handleFormSubmit(event: Event): void {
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
    } else {
      // Add new item
      const newItem: Item = {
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

  private resetForm(): void {
    this.form.reset();
    this.nameInput.focus();
  }

  private cancelEdit(): void {
    this.editingId = null;
    this.resetForm();
    this.cancelBtn.style.display = 'none';
  }

  private renderTable(): void {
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

  private attachButtonHandlers(): void {
    this.tableBody.querySelectorAll('.edit-btn').forEach(btn => {
      const id = Number((btn as HTMLElement).dataset.id);
      btn.addEventListener('click', () => this.editItem(id));
    });

    this.tableBody.querySelectorAll('.delete-btn').forEach(btn => {
      const id = Number((btn as HTMLElement).dataset.id);
      btn.addEventListener('click', () => this.deleteItem(id));
    });
  }

  private editItem(id: number): void {
    const item = this.items.find(i => i.id === id);
    if (!item) return;

    this.nameInput.value = item.name;
    this.categoryInput.value = item.category;
    this.descriptionInput.value = item.description;
    this.priceInput.value = item.price.toString();

    this.editingId = id;
    this.cancelBtn.style.display = 'inline';
  }

  private deleteItem(id: number): void {
    if (confirm("Are you sure you want to delete this item?")) {
      this.items = this.items.filter(i => i.id !== id);
      this.renderTable();
    }
  }
}

// Initialize app
document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById('itemForm') as HTMLFormElement;
  const nameInput = document.getElementById('itemName') as HTMLInputElement;
  const categoryInput = document.getElementById('itemCategory') as HTMLSelectElement;
  const descInput = document.getElementById('itemDescription') as HTMLInputElement;
  const priceInput = document.getElementById('itemPrice') as HTMLInputElement;
  const tableBody = document.querySelector('#itemTable tbody') as HTMLTableSectionElement;
  const cancelBtn = document.getElementById('cancelEdit') as HTMLButtonElement;

  new ItemManager(form, tableBody, nameInput, categoryInput, descInput, priceInput, cancelBtn);
});
