interface RoleRequest {
    id: string,
    requesterId: string,
    requestedRole: string
}

interface ReviewRequest {
    accept: boolean
}

interface RequestRole {
    requestedRole: string
}

export type { RoleRequest, ReviewRequest, RequestRole }