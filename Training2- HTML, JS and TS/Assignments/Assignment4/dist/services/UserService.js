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
exports.UserService = void 0;
class UserService {
    constructor(repository) {
        this.repository = repository;
    }
    registerUser(user) {
        return __awaiter(this, void 0, void 0, function* () {
            if (!user.name.trim()) {
                console.log("Cannot create user with empty name.");
                return null;
            }
            return yield this.repository.create(user);
        });
    }
    registerUsers(users) {
        return __awaiter(this, void 0, void 0, function* () {
            const validUsers = users.filter(user => user.name.trim());
            if (validUsers.length !== users.length) {
                console.log("Some users had empty names and were skipped.");
            }
            return yield this.repository.create(validUsers);
        });
    }
    getUser(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return yield this.repository.read(id);
        });
    }
    modifyUser(id, user) {
        return __awaiter(this, void 0, void 0, function* () {
            return yield this.repository.update(id, user);
        });
    }
    removeUser(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return yield this.repository.delete(id);
        });
    }
}
exports.UserService = UserService;
