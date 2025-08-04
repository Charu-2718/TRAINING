import { IDataService } from "../interfaces/IDataService";
import { User } from "../models/User";

export class SQLUserRepository implements IDataService<User> {
  // Method overloading
  async create(user: User): Promise<User>;
  async create(users: User[]): Promise<User[]>;
  async create(input: User | User[]): Promise<User | User[]> {
    if (Array.isArray(input)) {
      console.log("SQL BULK INSERT", input);
      return input;
    } else {
      console.log("SQL INSERT", input);
      return input;
    }
  }

  // Overridden dummy read
  async read(id: number): Promise<User | null> {
    return {
      id,
      name: "SQL Dummy",
      email: "sql.dummy@example.com"
    };
  }

  async update(id: number, user: User): Promise<User | null> {
    console.log(`SQL UPDATE id=${id}`, user);
    return user;
  }

  async delete(id: number): Promise<boolean> {
    console.log(`SQL DELETE WHERE id = ${id}`);
    return true;
  }
}
