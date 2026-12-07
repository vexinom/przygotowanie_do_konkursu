import { apiDelete, apiGet, apiPost, apiPut } from "./api.ts"
import type { User } from "../types/User.ts";

export const UserService = {
    getUsers: ({/* possible pagination information */}) => apiGet<[User]>(`/Admin/users`),
    getUserById: (id: string) => apiGet<User>(`/Admin/users/${id}`),
    deleteUser: (id: string) => apiDelete(`/Admin/users/${id}`),
    editUser: (id: string, body: User | {}) => apiPut<User>(`/Admin/users/${id}`, body),
    postUser: (body: User | {}) => apiPost<User>(`/Admin/users`, body)
};