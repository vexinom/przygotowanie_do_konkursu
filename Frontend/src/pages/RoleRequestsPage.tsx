import { useMemo } from "react";
import { useReviewRoleRequest, useRoleRequests } from "../hooks/useRoleRequests"; // adjust paths
import { useUsers } from "../hooks/useUsers";
import { getErrorMessage } from "../services/api";
import type { RoleRequest } from "../types/RoleRequest";
import type { User } from "../types/User";

export default function RoleRequestPage() {
    const { data: requests, isPending, isError, error } = useRoleRequests();
    const { data: users } = useUsers(); // only used to show names instead of ids
    const review = useReviewRoleRequest();

    const usersById: Map<string, User> = useMemo(
        () => new Map((users ?? []).map((u: User): [string, User] => [u.id, u])),
        [users]
    );

    if (isPending) {
        return <p className="text-white/70">Ładowanie…</p>;
    }
    if (isError) {
        return <p className="text-rose-300">{getErrorMessage(error)}</p>;
    }

    return (
        <main className="flex h-full min-h-0 flex-col gap-4 text-white">
            {review.isError && (
                <p role="alert" className="shrink-0 text-sm text-rose-300">
                    {getErrorMessage(review.error)}
                </p>
            )}

            <section className="min-h-0 flex-1 overflow-y-auto rounded-2xl bg-nav">
                <table className="w-full border-collapse text-left">
                    <caption className="px-6 py-4 text-left text-2xl font-semibold">
                        Prośby o role ({requests.length})
                    </caption>
                    <thead className="sticky top-0 bg-nav text-sm text-white/60">
                        <tr className="border-b border-white/15">
                            <th scope="col" className="px-6 py-3 font-normal">Użytkownik</th>
                            <th scope="col" className="px-6 py-3 font-normal">Żądana rola</th>
                            <th scope="col" className="px-6 py-3 font-normal">
                                <span className="sr-only">Akcje</span>
                            </th>
                        </tr>
                    </thead>
                    <tbody className="text-base font-normal">
                        {requests.map((request: RoleRequest) => {
                            const requester: User | undefined = usersById.get(request.requesterId);
                            const isBusy: boolean =
                                review.isPending && review.variables?.id === request.id;

                            return (
                                <tr
                                    key={request.id}
                                    className="border-b border-white/10 hover:bg-nav-button-hover"
                                >
                                    <td className="px-6 py-3">
                                        {requester !== undefined ? (
                                            <>
                                                <p className="font-semibold">{requester.userName}</p>
                                                <p className="text-sm text-white/60">{requester.email}</p>
                                            </>
                                        ) : (
                                            <p className="text-sm text-white/60">{request.requesterId}</p>
                                        )}
                                    </td>
                                    <td className="px-6 py-3">
                                        <span className="rounded-full bg-white/10 px-3 py-0.5 text-sm">
                                            {request.requestedRole}
                                        </span>
                                    </td>
                                    <td className="px-6 py-3">
                                        <div className="flex justify-end gap-2">
                                            <button
                                                type="button"
                                                disabled={isBusy}
                                                onClick={() =>
                                                    review.mutate({ id: request.id, accept: true })
                                                }
                                                className="rounded-xl border border-white/20 bg-emerald-700 px-4 py-2 text-base font-bold enabled:hover:bg-emerald-600 disabled:opacity-50"
                                            >
                                                Zatwierdź
                                            </button>
                                            <button
                                                type="button"
                                                disabled={isBusy}
                                                onClick={() =>
                                                    review.mutate({ id: request.id, accept: false })
                                                }
                                                className="rounded-xl border border-white/20 bg-[#7a1a3a] px-4 py-2 text-base font-bold enabled:hover:bg-[#8c2046] disabled:opacity-50"
                                            >
                                                Odrzuć
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            );
                        })}
                    </tbody>
                </table>

                {requests.length === 0 && (
                    <p className="px-6 py-8 text-white/60">Brak oczekujących próśb.</p>
                )}
            </section>
        </main>
    );
}