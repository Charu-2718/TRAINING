// Item Manager Application
class ItemManager {
    constructor() {
        this.items = this.loadItemsFromStorage();
        this.currentEditId = null;
        this.itemIdCounter = this.getNextId();
        this.init();
    }

    // Initialize the application
    init() {
        this.bindEvents();
        this.renderItems();
        this.updateItemsVisibility();
    }

    // Bind event listeners
    bindEvents() {
        // Form submission
        document.getElementById('itemForm').addEventListener('submit', (e) => {
            e.preventDefault();
            this.handleFormSubmit();
        });

        // Cancel edit button
        document.getElementById('cancelBtn').addEventListener('click', () => {
            this.cancelEdit();
        });

        // Delete modal events
        document.getElementById('confirmDelete').addEventListener('click', () => {
            this.confirmDelete();
        });

        document.getElementById('cancelDelete').addEventListener('click', () => {
            this.hideDeleteModal();
        });

        // Close modal when clicking outside
        document.getElementById('deleteModal').addEventListener('click', (e) => {
            if (e.target.id === 'deleteModal') {
                this.hideDeleteModal();
            }
        });

        // Keyboard shortcuts
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                this.hideDeleteModal();
                this.cancelEdit();
            }
        });
    }

    // Handle form submission (add or edit)
    handleFormSubmit() {
        const formData = this.getFormData();
        
        if (!this.validateForm(formData)) {
            return;
        }

        if (this.currentEditId !== null) {
            this.updateItem(this.currentEditId, formData);
            this.showMessage('Item updated successfully!', 'success');
        } else {
            this.addItem(formData);
            this.showMessage('Item added successfully!', 'success');
        }

        this.resetForm();
        this.renderItems();
        this.updateItemsVisibility();
        this.saveItemsToStorage();
    }

    // Get form data
    getFormData() {
        return {
            name: document.getElementById('itemName').value.trim(),
            category: document.getElementById('itemCategory').value,
            description: document.getElementById('itemDescription').value.trim(),
            price: parseFloat(document.getElementById('itemPrice').value) || 0
        };
    }

    // Validate form data
    validateForm(data) {
        if (!data.name) {
            this.showMessage('Please enter an item name.', 'error');
            document.getElementById('itemName').focus();
            return false;
        }

        if (!data.category) {
            this.showMessage('Please select a category.', 'error');
            document.getElementById('itemCategory').focus();
            return false;
        }

        return true;
    }

    // Add new item
    addItem(data) {
        const newItem = {
            id: this.itemIdCounter++,
            ...data,
            dateAdded: new Date().toISOString()
        };
        this.items.push(newItem);
    }

    // Update existing item
    updateItem(id, data) {
        const index = this.items.findIndex(item => item.id === id);
        if (index !== -1) {
            this.items[index] = {
                ...this.items[index],
                ...data,
                dateModified: new Date().toISOString()
            };
        }
    }

    // Delete item
    deleteItem(id) {
        this.items = this.items.filter(item => item.id !== id);
        this.renderItems();
        this.updateItemsVisibility();
        this.saveItemsToStorage();
        this.showMessage('Item deleted successfully!', 'success');
    }

    // Edit item
    editItem(id) {
        const item = this.items.find(item => item.id === id);
        if (!item) return;

        // Populate form with item data
        document.getElementById('itemName').value = item.name;
        document.getElementById('itemCategory').value = item.category;
        document.getElementById('itemDescription').value = item.description || '';
        document.getElementById('itemPrice').value = item.price || '';

        // Update form UI for editing
        this.currentEditId = id;
        document.getElementById('submitBtn').textContent = 'Update Item';
        document.getElementById('cancelBtn').style.display = 'inline-block';
        
        // Scroll to form
        document.querySelector('.form-section').scrollIntoView({ behavior: 'smooth' });
        document.getElementById('itemName').focus();
    }

    // Cancel edit mode
    cancelEdit() {
        this.currentEditId = null;
        this.resetForm();
        document.getElementById('submitBtn').textContent = 'Add Item';
        document.getElementById('cancelBtn').style.display = 'none';
    }

    // Reset form
    resetForm() {
        document.getElementById('itemForm').reset();
        this.removeMessage();
    }

    // Show delete confirmation modal
    showDeleteModal(id) {
        this.itemToDelete = id;
        document.getElementById('deleteModal').style.display = 'block';
    }

    // Hide delete confirmation modal
    hideDeleteModal() {
        document.getElementById('deleteModal').style.display = 'none';
        this.itemToDelete = null;
    }

    // Confirm delete action
    confirmDelete() {
        if (this.itemToDelete !== null) {
            this.deleteItem(this.itemToDelete);
            this.hideDeleteModal();
        }
    }

    // Render items in table
    renderItems() {
        const tbody = document.getElementById('itemsTableBody');
        tbody.innerHTML = '';

        this.items.forEach(item => {
            const row = this.createItemRow(item);
            tbody.appendChild(row);
        });
    }

    // Create table row for item
    createItemRow(item) {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${this.escapeHtml(item.name)}</td>
            <td>${this.escapeHtml(item.category)}</td>
            <td>${this.escapeHtml(item.description || 'N/A')}</td>
            <td>$${item.price ? item.price.toFixed(2) : '0.00'}</td>
            <td>
                <button class="btn-edit" onclick="itemManager.editItem(${item.id})">
                    Edit
                </button>
                <button class="btn-delete" onclick="itemManager.showDeleteModal(${item.id})">
                    Delete
                </button>
            </td>
        `;
        return row;
    }

    // Update visibility of table and no-items message
    updateItemsVisibility() {
        const table = document.getElementById('itemsTable');
        const noItemsMessage = document.getElementById('noItemsMessage');
        
        if (this.items.length === 0) {
            table.style.display = 'none';
            noItemsMessage.style.display = 'block';
        } else {
            table.style.display = 'table';
            noItemsMessage.style.display = 'none';
        }
    }

    // Show message to user
    showMessage(text, type) {
        this.removeMessage();
        
        const message = document.createElement('div');
        message.className = `message ${type}`;
        message.textContent = text;
        
        const form = document.getElementById('itemForm');
        form.parentNode.insertBefore(message, form);
        
        // Auto-remove success messages after 3 seconds
        if (type === 'success') {
            setTimeout(() => this.removeMessage(), 3000);
        }
    }

    // Remove message
    removeMessage() {
        const existingMessage = document.querySelector('.message');
        if (existingMessage) {
            existingMessage.remove();
        }
    }

    // Escape HTML to prevent XSS
    escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    // Save items to localStorage
    saveItemsToStorage() {
        try {
            localStorage.setItem('itemManagerItems', JSON.stringify(this.items));
            localStorage.setItem('itemManagerCounter', this.itemIdCounter.toString());
        } catch (error) {
            console.error('Failed to save items to storage:', error);
        }
    }

    // Load items from localStorage
    loadItemsFromStorage() {
        try {
            const savedItems = localStorage.getItem('itemManagerItems');
            return savedItems ? JSON.parse(savedItems) : [];
        } catch (error) {
            console.error('Failed to load items from storage:', error);
            return [];
        }
    }

    // Get next available ID
    getNextId() {
        try {
            const savedCounter = localStorage.getItem('itemManagerCounter');
            return savedCounter ? parseInt(savedCounter) : 1;
        } catch (error) {
            console.error('Failed to load counter from storage:', error);
            return 1;
        }
    }

    // Export items to JSON
    exportItems() {
        const dataStr = JSON.stringify(this.items, null, 2);
        const dataBlob = new Blob([dataStr], { type: 'application/json' });
        
        const link = document.createElement('a');
        link.href = URL.createObjectURL(dataBlob);
        link.download = 'items-export.json';
        link.click();
        
        this.showMessage('Items exported successfully!', 'success');
    }

    // Import items from JSON file
    importItems(file) {
        const reader = new FileReader();
        reader.onload = (e) => {
            try {
                const importedItems = JSON.parse(e.target.result);
                if (Array.isArray(importedItems)) {
                    // Add imported items with new IDs
                    importedItems.forEach(item => {
                        const newItem = {
                            ...item,
                            id: this.itemIdCounter++,
                            dateAdded: new Date().toISOString()
                        };
                        this.items.push(newItem);
                    });
                    
                    this.renderItems();
                    this.updateItemsVisibility();
                    this.saveItemsToStorage();
                    this.showMessage(`Successfully imported ${importedItems.length} items!`, 'success');
                } else {
                    throw new Error('Invalid file format');
                }
            } catch (error) {
                this.showMessage('Failed to import items. Please check the file format.', 'error');
                console.error('Import error:', error);
            }
        };
        reader.readAsText(file);
    }

    // Clear all items
    clearAllItems() {
        if (this.items.length === 0) {
            this.showMessage('No items to clear.', 'error');
            return;
        }

        if (confirm('Are you sure you want to delete all items? This action cannot be undone.')) {
            this.items = [];
            this.renderItems();
            this.updateItemsVisibility();
            this.saveItemsToStorage();
            this.showMessage('All items cleared successfully!', 'success');
        }
    }
}

// Initialize the application when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    window.itemManager = new ItemManager();
});

