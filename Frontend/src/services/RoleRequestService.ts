import { apiGet, apiPost, apiPut } from "./api.ts";
import type { RequestRole, ReviewRequest, RoleRequest } from "../types/RoleRequest.ts";

export const RoleRequestService = {
    getRoleRequests: () => apiGet<RoleRequest[]>("/Admin/role-requests"),

    requestRole: async (body: RequestRole): Promise<void> => {
        await apiPost<RequestRole>("/User/request-role", body);
    },

    review: async (id: string, body: ReviewRequest): Promise<void> => {
        await apiPut<ReviewRequest>(`/Admin/role-requests/${id}`, body);
    },
};