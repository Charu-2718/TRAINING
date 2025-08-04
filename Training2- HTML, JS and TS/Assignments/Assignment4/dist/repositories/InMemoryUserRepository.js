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
exports.InMemoryUserRepository = void 0;
class InMemoryUserRepository {
    constructor() {
        this.users = [];
    }
    create(itemOrItems) {
        return __awaiter(this, void 0, void 0, function* () {
            if (Array.isArray(itemOrItems)) {
                this.users.push(...itemOrItems);
                return itemOrItems;
            }
            else {
                this.users.push(itemOrItems);
                return itemOrItems;
            }
        });
    }
    // Temporarily overridden read() method to return dummy data
    read(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return {
                id,
                name: "Dummy User",
                email: "dummy@example.com"
            };
        });
    }
    update(id, updatedUser) {
        return __awaiter(this, void 0, void 0, function* () {
            const index = this.users.findIndex(user => user.id === id);
            if (index === -1)
                return null;
            this.users[index] = updatedUser;
            return updatedUser;
        });
    }
    delete(id) {
        return __awaiter(this, void 0, void 0, function* () {
            const index = this.users.findIndex(user => user.id === id);
            if (index === -1)
                return false;
            this.users.splice(index, 1);
            return true;
        });
    }
}
exports.InMemoryUserRepository = InMemoryUserRepository;
