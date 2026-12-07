interface RoleRequest {
    id: string,
    requesterId: string,
    requestedRole: string
}

interface ReviewRequest {
    accept: boolean
}

interface RequestRole {
    requestedRole: ""
}

export type { RoleRequest, ReviewRequest, RequestRole }