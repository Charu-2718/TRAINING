"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
Object.defineProperty(exports, "__esModule", { value: true });
const InMemoryUserRepository_1 = require("./repositories/InMemoryUserRepository");
const SQLUserRepository_1 = require("./repositories/SQLUserRepository");
const UserService_1 = require("./services/UserService");
const run = () => __awaiter(void 0, void 0, void 0, function* () {
    const inMemoryRepo = new InMemoryUserRepository_1.InMemoryUserRepository();
    const sqlRepo = new SQLUserRepository_1.SQLUserRepository();
    const inMemoryService = new UserService_1.UserService(inMemoryRepo);
    const sqlService = new UserService_1.UserService(sqlRepo);
    const testUsers = [
        { id: 1, name: "Alice", email: "alice@example.com" },
        { id: 2, name: "Bob", email: "bob@example.com" },
        { id: 3, name: "", email: "invalid@example.com" },
        { id: 4, name: "Charlie", email: "charlie@example.com" }
    ];
    console.log("\n InMemory: Creating single user");
    yield inMemoryService.registerUser(testUsers[0]);
    console.log("\n InMemory: Creating multiple users (with one empty name)");
    yield inMemoryService.registerUsers(testUsers.slice(1));
    console.log("\n InMemory: Reading dummy user:");
    console.log(yield inMemoryService.getUser(2));
    console.log("\n SQL: Creating single user");
    yield sqlService.registerUser(testUsers[0]);
    console.log("\n SQL: Creating multiple users (with one empty name)");
    yield sqlService.registerUsers(testUsers.slice(1));
    console.log("\n SQL: Reading dummy user:");
    console.log(yield sqlService.getUser(4));
});
run();
