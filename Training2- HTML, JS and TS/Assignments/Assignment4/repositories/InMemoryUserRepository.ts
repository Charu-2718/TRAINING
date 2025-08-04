import { IDataService } from "../interfaces/IDataService";
import { User } from "../models/User";

export class InMemoryUserRepository implements IDataService<User> {
  private users: User[] = [];

  // Method overloading
  async create(item: User): Promise<User>;
  async create(items: User[]): Promise<User[]>;
  async create(itemOrItems: User | User[]): Promise<User | User[]> {
    if (Array.isArray(itemOrItems)) {
      this.users.push(...itemOrItems);
      return itemOrItems;
    } else {
      this.users.push(itemOrItems);
      return itemOrItems;
    }
  }

  // Temporarily overridden read() method to return dummy data
  async read(id: number): Promise<User | null> {
    return {
      id,
      name: "Dummy User",
      email: "dummy@example.com"
    };
  }

  async update(id: number, updatedUser: User): Promise<User | null> {
    const index = this.users.findIndex(user => user.id === id);
    if (index === -1) return null;
    this.users[index] = updatedUser;
    return updatedUser;
  }

  async delete(id: number): Promise<boolean> {
    const index = this.users.findIndex(user => user.id === id);
    if (index === -1) return false;
    this.users.splice(index, 1);
    return true;
  }
}
