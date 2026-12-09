import { useState } from "react";
import GroupForm from "../components/GroupForm"; // adjust paths to your project
import GroupMembers from "../components/GroupMembers";
import { useAuth } from "../hooks/useAuth";
import { useCreateGroup, useDeleteGroup, useGroups } from "../hooks/useGroups";
import { getErrorMessage } from "../services/api";
import type { GroupDto } from "../types/Group";

export default function GroupsPage() {
    const { user } = useAuth();
    const { data: groups, isPending, isError, error } = useGroups();
    const createGroup = useCreateGroup();
    const deleteGroup = useDeleteGroup();
    const [showForm, setShowForm] = useState<boolean>(false);
    const [selectedId, setSelectedId] = useState<string | undefined>(undefined);

    const canCreate: boolean =
        (user?.roles.includes("Teacher") ?? false) ||
        (user?.roles.includes("Admin") ?? false);

    function handleCreate(name: string): void {
        createGroup.mutate(
            { name },
            {
                onSuccess: (group: GroupDto) => {
                    setShowForm(false);
                    setSelectedId(group.id); // open it so the owner can add members
                },
            }
        );
    }

    function handleCancelForm(): void {
        setShowForm(false);
        createGroup.reset();
    }

    function handleDelete(group: GroupDto): void {
        if (!window.confirm(`Usunąć grupę ${group.name}?`)) return;

        deleteGroup.mutate(group.id, {
            onSuccess: () => setSelectedId(undefined),
        });
    }

    if (isPending) {
        return <p className="text-white/70">Ładowanie…</p>;
    }
    if (isError) {
        return <p className="text-rose-300">{getErrorMessage(error)}</p>;
    }

    const selectedGroup: GroupDto | undefined = groups.find(
        (g: GroupDto) => g.id === selectedId
    );
    const isOwnerOfSelected: boolean =
        selectedGroup !== undefined && selectedGroup.ownerId === user?.id;

    return (
        <main className="grid h-full min-h-0 grid-cols-1 grid-rows-[minmax(0,1fr)_minmax(0,1fr)] gap-4 text-white lg:grid-cols-[minmax(0,1fr)_minmax(0,1.5fr)] lg:grid-rows-[minmax(0,1fr)]">
            {/* Groups list */}
            <section className="flex min-h-0 flex-col overflow-hidden rounded-2xl bg-nav">
                <header className="flex shrink-0 items-center justify-between gap-4 px-6 py-4">
                    <h1 className="text-2xl font-semibold">Grupy ({groups.length})</h1>
                    {canCreate && !showForm && (
                        <button
                            type="button"
                            onClick={() => setShowForm(true)}
                            className="rounded-xl border border-white/20 bg-button px-4 py-2 text-base font-bold hover:bg-button-hover"
                        >
                            Utwórz grupę
                        </button>
                    )}
                </header>

                {showForm && (
                    <div className="shrink-0 px-6 pb-4">
                        <GroupForm
                            onSubmit={handleCreate}
                            onCancel={handleCancelForm}
                            isPending={createGroup.isPending}
                            errorMessage={
                                createGroup.isError
                                    ? getErrorMessage(createGroup.error)
                                    : undefined
                            }
                        />
                    </div>
                )}

                <ul className="min-h-0 flex-1 overflow-y-auto px-4 pb-4">
                    {groups.map((group: GroupDto) => {
                        const isSelected: boolean = group.id === selectedId;

                        return (
                            <li key={group.id}>
                                <button
                                    type="button"
                                    aria-pressed={isSelected}
                                    onClick={() => setSelectedId(group.id)}
                                    className={`flex w-full items-center justify-between gap-3 rounded-xl border px-4 py-3 text-left transition-colors hover:bg-nav-button-hover ${
                                        isSelected ? "border-white/80" : "border-transparent"
                                    }`}
                                >
                                    <span className="min-w-0">
                                        <span className="block truncate text-base font-semibold">
                                            {group.name}
                                        </span>
                                        <span className="block text-sm font-normal text-white/60">
                                            Członkowie: {group.memberCount}
                                        </span>
                                    </span>
                                    {group.ownerId === user?.id && (
                                        <span className="shrink-0 rounded-full bg-white/10 px-3 py-0.5 text-sm font-normal">
                                            Właściciel
                                        </span>
                                    )}
                                </button>
                            </li>
                        );
                    })}
                </ul>

                {groups.length === 0 && (
                    <p className="px-6 pb-8 text-white/60">Brak grup.</p>
                )}
            </section>

            {/* Selected group */}
            <section className="flex min-h-0 flex-col overflow-hidden rounded-2xl bg-nav">
                {selectedGroup === undefined ? (
                    <p className="px-6 py-8 text-white/60">
                        Wybierz grupę, aby zobaczyć jej członków.
                    </p>
                ) : (
                    <>
                        <header className="flex shrink-0 items-center justify-between gap-4 px-6 py-4">
                            <h2 className="truncate text-2xl font-semibold">
                                {selectedGroup.name}
                            </h2>
                            {isOwnerOfSelected && (
                                <button
                                    type="button"
                                    onClick={() => handleDelete(selectedGroup)}
                                    disabled={deleteGroup.isPending}
                                    className="shrink-0 rounded-xl border border-white/20 bg-[#7a1a3a] px-4 py-2 text-base font-bold enabled:hover:bg-[#8c2046] disabled:opacity-50"
                                >
                                    Usuń grupę
                                </button>
                            )}
                        </header>

                        {deleteGroup.isError && (
                            <p role="alert" className="shrink-0 px-6 pb-2 text-sm text-rose-300">
                                {getErrorMessage(deleteGroup.error)}
                            </p>
                        )}

                        <GroupMembers
                            key={selectedGroup.id}
                            groupId={selectedGroup.id}
                            isOwner={isOwnerOfSelected}
                        />
                    </>
                )}
            </section>
        </main>
    );
}
