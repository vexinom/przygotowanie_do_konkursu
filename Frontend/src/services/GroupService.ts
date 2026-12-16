import type { ProblemSetDto } from "../types/ProblemSet.ts";
import { apiDelete, apiGet, apiPost } from "./api.ts";
import type { CreateGroupDto, GroupDetailsDto, GroupDto } from "../types/Group.ts";

export const GroupService = {
    // GET /api/groups
    getGroups: () => apiGet<GroupDto[]>("/groups"),

    // GET /api/groups/{groupId}
    getGroup: (groupId: string) => apiGet<GroupDetailsDto>(`/groups/${groupId}`),

    getProblemSets: (groupId: string) => apiGet<ProblemSetDto[]>(`/groups/${groupId}/problem-sets`),

    // POST /api/groups
    createGroup: async (body: CreateGroupDto): Promise<GroupDto> => {
        const response = await apiPost<CreateGroupDto>("/groups", body);
        return (await response.json()) as GroupDto;
    },

    // DELETE /api/groups/{groupId}
    deleteGroup: async (groupId: string): Promise<void> => {
        await apiDelete(`/groups/${groupId}`);
    },

    // POST /api/groups/{groupId}/users/{userId}
    addMember: async (groupId: string, userId: string): Promise<void> => {
        await apiPost<Record<string, never>>(`/groups/${groupId}/users/${userId}`, {});
    },

    // DELETE /api/groups/{groupId}/users/{userId}
    removeMember: async (groupId: string, userId: string): Promise<void> => {
        await apiDelete(`/groups/${groupId}/users/${userId}`);
    },
};
