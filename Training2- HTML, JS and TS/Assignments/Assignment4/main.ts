import { InMemoryUserRepository } from "./repositories/InMemoryUserRepository";
import { SQLUserRepository } from "./repositories/SQLUserRepository";
import { UserService } from "./services/UserService";
import { User } from "./models/User";

const run = async () => {
  const inMemoryRepo = new InMemoryUserRepository();
  const sqlRepo = new SQLUserRepository();

  const inMemoryService = new UserService(inMemoryRepo);
  const sqlService = new UserService(sqlRepo);

  const testUsers: User[] = [
    { id: 1, name: "Alice", email: "alice@example.com" },
    { id: 2, name: "Bob", email: "bob@example.com" },
    { id: 3, name: "", email: "invalid@example.com" },
    { id: 4, name: "Charlie", email: "charlie@example.com" }
  ];

  console.log("\n InMemory: Creating single user");
  await inMemoryService.registerUser(testUsers[0]);

  console.log("\n InMemory: Creating multiple users (with one empty name)");
  await inMemoryService.registerUsers(testUsers.slice(1));

  console.log("\n InMemory: Reading dummy user:");
  console.log(await inMemoryService.getUser(2));

  console.log("\n SQL: Creating single user");
  await sqlService.registerUser(testUsers[0]);

  console.log("\n SQL: Creating multiple users (with one empty name)");
  await sqlService.registerUsers(testUsers.slice(1));

  console.log("\n SQL: Reading dummy user:");
  console.log(await sqlService.getUser(4));
};

run();
