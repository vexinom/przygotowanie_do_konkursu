import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { UserService } from "../services/UserService";

export const USERS_KEY = ["users"] as const;

export function useUsers() {
    const query = useQuery({
        queryKey: ["users"],
        queryFn: () => UserService.getUsers({}),
        retry: 5
    })

    return {
        ...query
    }
}

export function useDeleteUser() {
    const queryClient = useQueryClient();

    return useMutation<void, Error, string>({
        mutationFn: (id: string) => UserService.deleteUser(id),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: USERS_KEY }),
    });
}