import { useMemo, useState } from "react";
import SearchBar from "../components/SearchBar"; // adjust paths to your project
import { useDeleteUser, useUsers } from "../hooks/useUsers";
import { getErrorMessage } from "../services/api";
import type { User } from "../types/User";

type SortKey = "userName" | "email";

const SORT_OPTIONS: { value: SortKey; label: string }[] = [
    { value: "userName", label: "Nazwa użytkownika" },
    { value: "email", label: "E-mail" },
];

export default function UsersPage() {
    const { data: users, isPending, isError, error } = useUsers();
    const deleteUser = useDeleteUser();
    const [query, setQuery] = useState<string>("");
    const [deleted, setDeleted] = useState<boolean>(false);
    const [sortKey, setSortKey] = useState<SortKey>("userName");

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
                            <th scope="col" className="px-6 py-3 font-normal">
                                <span className="sr-only">Akcje</span>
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
                                <td className="px-6 py-3">
                                    {/* {!user.roles.includes("Admin") &&  */}
                                    <div className="flex justify-end">
                                        <button
                                            type="button"
                                            onClick={() => {
                                                deleteUser.mutate(user.id);
                                                setDeleted((prev: boolean) => !prev);
                                            }}
                                            className="rounded-xl border border-white/20 bg-[#7a1a3a] px-4 py-2 text-base font-bold hover:bg-[#8c2046]"
                                        >
                                            Usuń
                                        </button>
                                    </div>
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