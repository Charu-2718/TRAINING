export interface IDataService<T> {
  create(item: T): Promise<T>;
  create(items: T[]): Promise<T[]>; // overload for array

  read(id: number): Promise<T | null>;
  update(id: number, item: T): Promise<T | null>;
  delete(id: number): Promise<boolean>;
}
