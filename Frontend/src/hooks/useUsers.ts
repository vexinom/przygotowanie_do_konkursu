import { useQuery } from "@tanstack/react-query";
import { UserService } from "../services/UserService";

export function useUsers() {
    const query = useQuery({
        queryKey: ["Users"],
        queryFn: () => UserService.getUsers({}),
        retry: 5
    })

    return {
        ...query
    }
}