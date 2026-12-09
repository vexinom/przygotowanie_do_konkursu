interface CreateGroupDto {
    name: string
}

interface GroupDto {
    id: string,
    name: string,
    ownerId: string,
    memberCount: number
}

interface GroupMemberDto {
    id: string,
    userName: string
}

interface GroupDetailsDto extends GroupDto {
    members: GroupMemberDto[]
}

export type { CreateGroupDto, GroupDto, GroupMemberDto, GroupDetailsDto }
