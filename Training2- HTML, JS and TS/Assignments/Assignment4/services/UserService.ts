import { IDataService } from "../interfaces/IDataService";
import { User } from "../models/User";

export class UserService {
  constructor(private repository: IDataService<User>) {}

  async registerUser(user: User): Promise<User | null> {
    if (!user.name.trim()) {
      console.log("Cannot create user with empty name.");
      return null;
    }
    return await this.repository.create(user);
  }

  async registerUsers(users: User[]): Promise<User[]> {
    const validUsers = users.filter(user => user.name.trim());
    if (validUsers.length !== users.length) {
      console.log("Some users had empty names and were skipped.");
    }
    return await this.repository.create(validUsers) as User[];
  }

  async getUser(id: number): Promise<User | null> {
    return await this.repository.read(id);
  }

  async modifyUser(id: number, user: User): Promise<User | null> {
    return await this.repository.update(id, user);
  }

  async removeUser(id: number): Promise<boolean> {
    return await this.repository.delete(id);
  }
}
