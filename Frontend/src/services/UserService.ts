import { apiDelete, apiGet, apiPost, apiPut } from "./api.ts"
import type { User } from "../types/User.ts";

export const UserService = {
    getUsers: ({/* possible pagination information */}) => apiGet<[User]>(`/User/users`),
    // getUserById: (id: string) => apiGet<User>(`/User/users/${id}`),
    deleteUser: async (id: string): Promise<void> => {
        await apiDelete(`/User/users/${id}`);
    },
    // editUser: (id: string, body: User | {}) => apiPut<User>(`/User/users/${id}`, body),
    // postUser: (body: User | {}) => apiPost<User>(`/User/users`, body)
};