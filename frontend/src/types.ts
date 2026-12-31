export interface User {
  id: string;
  name: string;
  email: string;
  role: "Member" | "Admin";
}
export interface Session {
  token: string;
  user: User;
}
export interface ProductInput {
  name: string;
  sku: string;
  price: number;
  stock: number;
}
export interface Product extends ProductInput {
  id: string;
  ownerId: string | null;
}
export type Editor<T> = Partial<T> & { remove?: boolean };
