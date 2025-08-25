// feature/users/user.model.ts
export interface User {
  id?: number;          // optional for create
  email: string;
  Name: string;
  password?: string;    // optional when editing (can be left empty)
  role: number;         // 1 = Admin, 2 = User, etc.
}
