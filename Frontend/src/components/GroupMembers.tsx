import { useState, type ChangeEvent } from "react";
import {
    useAddGroupMember,
    useGroup,
    useRemoveGroupMember,
} from "../hooks/useGroups"; // adjust paths to your project
import { useUsers } from "../hooks/useUsers";
import { getErrorMessage } from "../services/api";
import type { GroupMemberDto } from "../types/Group";
import type { User } from "../types/User";

interface AddMemberFormProps {
    groupId: string;
    excludedIds: string[]; // users that are already in the group
}

// Rendered only for the owner, so non-owners never request the users list
function AddMemberForm({ groupId, excludedIds }: AddMemberFormProps) {
    const { data: users, isPending: usersLoading, isError: usersError } = useUsers();
    const addMember = useAddGroupMember(groupId);
    const [selectedUserId, setSelectedUserId] = useState<string>("");

    const candidates: User[] = (users ?? []).filter(
        (u: User) => !excludedIds.includes(u.id)
    );

    function handleChange(e: ChangeEvent<HTMLSelectElement>): void {
        setSelectedUserId(e.target.value);
        addMember.reset();
    }

    function handleAdd(): void {
        if (selectedUserId === "") return;

        addMember.mutate(selectedUserId, {
            onSuccess: () => setSelectedUserId(""),
        });
    }

    return (
        <div className="flex shrink-0 flex-wrap items-center gap-4 px-6 pb-4">
            <div className="relative">
                <select
                    value={selectedUserId}
                    onChange={handleChange}
                    disabled={usersLoading || usersError}
                    aria-label="Użytkownik do dodania"
                    className="h-11 cursor-pointer appearance-none rounded-xl border border-white/30 bg-transparent py-0 pl-3.5 pr-11 text-base font-bold text-white outline-none transition-colors hover:border-white/50 focus-visible:border-white/70 focus-visible:ring-2 focus-visible:ring-white/20 disabled:opacity-50"
                >
                    <option value="" disabled hidden>
                        {usersLoading ? "Ładowanie…" : "Wybierz użytkownika"}
                    </option>
                    {candidates.map((u: User) => (
                        <option key={u.id} value={u.id} className="bg-[#1a1213] text-white">
                            {u.userName} ({u.email})
                        </option>
                    ))}
                </select>
                <svg
                    aria-hidden="true"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="1.5"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className="pointer-events-none absolute right-3 top-1/2 h-6 w-6 -translate-y-1/2 text-white"
                >
                    <path d="M3 8l9 9 9-9" />
                </svg>
            </div>

            <button
                type="button"
                onClick={handleAdd}
                disabled={selectedUserId === "" || addMember.isPending}
                className="h-11 rounded-xl border border-white/20 bg-button px-5 text-base font-bold enabled:hover:bg-button-hover disabled:opacity-50"
            >
                {addMember.isPending ? "Dodawanie…" : "Dodaj"}
            </button>

            {usersError && (
                <p role="alert" className="text-base text-rose-300">
                    Nie udało się wczytać użytkowników.
                </p>
            )}
            {addMember.isError && (
                <p role="alert" className="text-base text-rose-300">
                    {getErrorMessage(addMember.error)}
                </p>
            )}
        </div>
    );
}

interface GroupMembersProps {
    groupId: string;
    isOwner: boolean;
}

export default function GroupMembers({ groupId, isOwner }: GroupMembersProps) {
    const { data: group, isPending, isError, error } = useGroup(groupId);
    const removeMember = useRemoveGroupMember(groupId);

    if (isPending) {
        return <p className="px-6 py-8 text-white/70">Ładowanie…</p>;
    }
    if (isError) {
        return <p className="px-6 py-8 text-rose-300">{getErrorMessage(error)}</p>;
    }

    return (
        <div className="flex min-h-0 flex-1 flex-col">
            {isOwner && (
                <AddMemberForm
                    groupId={groupId}
                    excludedIds={group.members.map((m: GroupMemberDto) => m.id)}
                />
            )}

            {removeMember.isError && (
                <p role="alert" className="shrink-0 px-6 pb-2 text-sm text-rose-300">
                    {getErrorMessage(removeMember.error)}
                </p>
            )}

            <h3 className="shrink-0 px-6 pb-2 text-sm text-white/60">
                Członkowie ({group.members.length})
            </h3>

            <ul className="min-h-0 flex-1 divide-y divide-white/10 overflow-y-auto px-6 pb-4">
                {group.members.map((member: GroupMemberDto) => (
                    <li key={member.id} className="flex items-center justify-between gap-4 py-3">
                        <span className="flex min-w-0 items-center gap-3">
                            <span className="truncate text-base font-semibold">
                                {member.userName}
                            </span>
                            {member.id === group.ownerId && (
                                <span className="shrink-0 rounded-full bg-white/10 px-3 py-0.5 text-sm font-normal">
                                    Właściciel
                                </span>
                            )}
                        </span>

                        {isOwner && member.id !== group.ownerId && (
                            <button
                                type="button"
                                onClick={() => removeMember.mutate(member.id)}
                                disabled={
                                    removeMember.isPending &&
                                    removeMember.variables === member.id
                                }
                                className="shrink-0 rounded-xl border border-white/20 bg-[#7a1a3a] px-4 py-2 text-base font-bold enabled:hover:bg-[#8c2046] disabled:opacity-50"
                            >
                                Usuń
                            </button>
                        )}
                    </li>
                ))}
            </ul>

            {group.members.length === 0 && (
                <p className="px-6 pb-8 text-white/60">Brak członków.</p>
            )}
        </div>
    );
}
