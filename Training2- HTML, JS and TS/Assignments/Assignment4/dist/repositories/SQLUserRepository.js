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
exports.SQLUserRepository = void 0;
class SQLUserRepository {
    create(input) {
        return __awaiter(this, void 0, void 0, function* () {
            if (Array.isArray(input)) {
                console.log("SQL BULK INSERT", input);
                return input;
            }
            else {
                console.log("SQL INSERT", input);
                return input;
            }
        });
    }
    // Overridden dummy read
    read(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return {
                id,
                name: "SQL Dummy",
                email: "sql.dummy@example.com"
            };
        });
    }
    update(id, user) {
        return __awaiter(this, void 0, void 0, function* () {
            console.log(`SQL UPDATE id=${id}`, user);
            return user;
        });
    }
    delete(id) {
        return __awaiter(this, void 0, void 0, function* () {
            console.log(`SQL DELETE WHERE id = ${id}`);
            return true;
        });
    }
}
exports.SQLUserRepository = SQLUserRepository;
