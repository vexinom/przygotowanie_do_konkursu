import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { RoleRequestService } from "../services/RoleRequestService";
import type { RequestRole, RoleRequest } from "../types/RoleRequest";

export const ROLE_REQUESTS_KEY = ["roleRequests"] as const;

export function useRoleRequests() {
    return useQuery<RoleRequest[], Error>({
        queryKey: ROLE_REQUESTS_KEY,
        queryFn: () => RoleRequestService.getRoleRequests(),
        retry: 1,
    });
}

export function useRequestRole() {
    const queryClient = useQueryClient();

    return useMutation<void, Error, RequestRole>({
        mutationFn: (body) => RoleRequestService.requestRole(body),
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: ROLE_REQUESTS_KEY }),
    });
}

export interface ReviewVariables {
    id: string;
    accept: boolean;
}

export function useReviewRoleRequest() {
    const queryClient = useQueryClient();

    return useMutation<void, Error, ReviewVariables>({
        mutationFn: ({ id, accept }: ReviewVariables) =>
            RoleRequestService.review(id, { accept }),
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: ROLE_REQUESTS_KEY }),
    });
}