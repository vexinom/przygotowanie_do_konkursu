import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { GroupService } from "../services/GroupService";
import type { CreateGroupDto, GroupDetailsDto, GroupDto } from "../types/Group";

// ["groups"] is the list, ["groups", id] is one group's details.
// Invalidating without `exact` refreshes both, with `exact: true` only the list.
export const GROUPS_KEY = ["groups"] as const;

// GET /api/groups
export function useGroups() {
    return useQuery<GroupDto[], Error>({
        queryKey: GROUPS_KEY,
        queryFn: () => GroupService.getGroups(),
        retry: 1,
    });
}

// GET /api/groups/{groupId}
export function useGroup(groupId: string | undefined) {
    return useQuery<GroupDetailsDto, Error>({
        queryKey: [...GROUPS_KEY, groupId],
        queryFn: () => GroupService.getGroup(groupId as string), // guarded by `enabled`
        enabled: groupId !== undefined,
        retry: 1,
    });
}

// POST /api/groups
export function useCreateGroup() {
    const queryClient = useQueryClient();

    return useMutation<GroupDto, Error, CreateGroupDto>({
        mutationFn: (body: CreateGroupDto) => GroupService.createGroup(body),
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: GROUPS_KEY, exact: true }),
    });
}

// DELETE /api/groups/{groupId}
export function useDeleteGroup() {
    const queryClient = useQueryClient();

    return useMutation<void, Error, string>({
        mutationFn: (groupId: string) => GroupService.deleteGroup(groupId),
        // list only: refetching the deleted group's details would return 404
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: GROUPS_KEY, exact: true }),
    });
}

// POST /api/groups/{groupId}/users/{userId}   (variable: userId)
export function useAddGroupMember(groupId: string) {
    const queryClient = useQueryClient();

    return useMutation<void, Error, string>({
        mutationFn: (userId: string) => GroupService.addMember(groupId, userId),
        // refreshes the details (members) and the list (memberCount)
        onSuccess: () => queryClient.invalidateQueries({ queryKey: GROUPS_KEY }),
    });
}

// DELETE /api/groups/{groupId}/users/{userId}   (variable: userId)
export function useRemoveGroupMember(groupId: string) {
    const queryClient = useQueryClient();

    return useMutation<void, Error, string>({
        mutationFn: (userId: string) => GroupService.removeMember(groupId, userId),
        onSuccess: () => queryClient.invalidateQueries({ queryKey: GROUPS_KEY }),
    });
}
