import { useMemo, useState, type ChangeEvent } from "react";
import SearchBar from "../components/SearchBar"; // adjust paths to your project
import { useAuth } from "../hooks/useAuth";
import { useRequestRole } from "../hooks/useRoleRequests";
import { useUsers } from "../hooks/useUsers";
import { getErrorMessage } from "../services/api";
import type { Role } from "../types/Role";
import type { User } from "../types/User";

type SortKey = "userName" | "email";

const SORT_OPTIONS: { value: SortKey; label: string }[] = [
    { value: "userName", label: "Nazwa użytkownika" },
    { value: "email", label: "E-mail" },
];

// Roles a user may ask for (Admin is deliberately not requestable)
const REQUESTABLE_ROLES: Role[] = ["Student", "Teacher", "Moderator"];

export default function UsersPage() {
    const { data: users, isPending, isError, error } = useUsers();
    const { user: currentUser } = useAuth();
    const requestRole = useRequestRole();
    const [query, setQuery] = useState<string>("");
    const [sortKey, setSortKey] = useState<SortKey>("userName");
    const [selectedRole, setSelectedRole] = useState<string>("");

    const visibleUsers: User[] = useMemo(() => {
        if (users === undefined) return [];

        const q: string = query.trim().toLowerCase();

        return users
            .filter(
                (u: User) =>
                    q === "" ||
                    u.userName.toLowerCase().includes(q) ||
                    u.email.toLowerCase().includes(q) ||
                    u.roles.some((r: string) => r.toLowerCase().includes(q))
            )
            .sort((a: User, b: User) => a[sortKey].localeCompare(b[sortKey], "pl"));
    }, [users, query, sortKey]);

    // Only roles the current user doesn't have yet
    const availableRoles: Role[] = useMemo(
        () =>
            currentUser === null
                ? []
                : REQUESTABLE_ROLES.filter(
                        (r: Role) => !currentUser.roles.includes(r)
                    ),
        [currentUser]
    );

    function handleRoleChange(e: ChangeEvent<HTMLSelectElement>): void {
        setSelectedRole(e.target.value);
        requestRole.reset(); // hide the previous success / error message
    }

    function handleRequest(): void {
        if (selectedRole === "") return;

        requestRole.mutate(
            { requestedRole: selectedRole },
            { onSuccess: () => setSelectedRole("") }
        );
    }

    if (isPending) {
        return <p className="text-white/70">Ładowanie…</p>;
    }
    if (isError) {
        return <p className="text-rose-300">{getErrorMessage(error)}</p>;
    }

    return (
        <main className="flex h-full min-h-0 flex-col gap-4 text-white">
            <SearchBar
                className="shrink-0 rounded-2xl"
                options={SORT_OPTIONS}
                searchPlaceholder="Wyszukaj użytkownika"
                onSortChange={(value: string) => setSortKey(value as SortKey)}
                onSearch={setQuery}
            />

            {/* Request a role */}
            {availableRoles.length > 0 && (
                <div className="flex shrink-0 flex-wrap items-center gap-4 rounded-2xl bg-nav px-6 py-4">
                    <div className="relative">
                        <select
                            value={selectedRole}
                            onChange={handleRoleChange}
                            aria-label="Rola"
                            className="h-11 cursor-pointer appearance-none rounded-xl border border-white/30 bg-transparent py-0 pl-3.5 pr-11 text-base font-bold text-white outline-none transition-colors hover:border-white/50 focus-visible:border-white/70 focus-visible:ring-2 focus-visible:ring-white/20"
                        >
                            <option value="" disabled hidden>
                                Wybierz rolę
                            </option>
                            {availableRoles.map((role: Role) => (
                                <option
                                    key={role}
                                    value={role}
                                    className="bg-[#1a1213] text-white"
                                >
                                    {role}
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
                        onClick={handleRequest}
                        disabled={selectedRole === "" || requestRole.isPending}
                        className="h-11 rounded-xl border border-white/20 bg-button px-5 text-base font-bold enabled:hover:bg-button-hover disabled:opacity-50"
                    >
                        {requestRole.isPending ? "Wysyłanie…" : "Poproś o rolę"}
                    </button>

                    {requestRole.isSuccess && (
                        <p role="status" className="text-base text-emerald-300">
                            Prośba wysłana.
                        </p>
                    )}
                    {requestRole.isError && (
                        <p role="alert" className="text-base text-rose-300">
                            {getErrorMessage(requestRole.error)}
                        </p>
                    )}
                </div>
            )}

            <section className="min-h-0 flex-1 overflow-y-auto rounded-2xl bg-nav">
                <table className="w-full border-collapse text-left">
                    <caption className="px-6 py-4 text-left text-2xl font-semibold">
                        Użytkownicy ({visibleUsers.length})
                    </caption>
                    <thead className="sticky top-0 bg-nav text-sm text-white/60">
                        <tr className="border-b border-white/15">
                            <th scope="col" className="px-6 py-3 font-normal">
                                Nazwa użytkownika
                            </th>
                            <th scope="col" className="px-6 py-3 font-normal">
                                E-mail
                            </th>
                            <th scope="col" className="px-6 py-3 font-normal">
                                Role
                            </th>
                            <th scope="col" className="px-6 py-3 font-normal">
                                E-mail potwierdzony
                            </th>
                        </tr>
                    </thead>
                    <tbody className="text-base font-normal">
                        {visibleUsers.map((user: User) => (
                            <tr
                                key={user.id}
                                className="border-b border-white/10 hover:bg-nav-button-hover"
                            >
                                <td className="px-6 py-3 font-semibold">{user.userName}</td>
                                <td className="px-6 py-3 text-white/80">{user.email}</td>
                                <td className="px-6 py-3">
                                    <div className="flex flex-wrap gap-2">
                                        {user.roles.map((role: string) => (
                                            <span
                                                key={role}
                                                className="rounded-full bg-white/10 px-3 py-0.5 text-sm"
                                            >
                                                {role}
                                            </span>
                                        ))}
                                    </div>
                                </td>
                                <td className="px-6 py-3">
                                    {user.emalConfirmed ? "Tak" : "Nie"}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>

                {visibleUsers.length === 0 && (
                    <p className="px-6 py-8 text-white/60">Brak użytkowników.</p>
                )}
            </section>
        </main>
    );
}