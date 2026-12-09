
import { useState } from "react";
import { Navigate } from "react-router";
import { useAuth } from "../hooks/useAuth";
import { useRequestRole, useRoleRequests } from "../hooks/useRoleRequests";

// Adjust these values to match the roles supported by your backend.
const AVAILABLE_ROLES = [
    { value: "User", label: "Użytkownik" },
    { value: "Teacher", label: "Nauczyciel" },
    { value: "Admin", label: "Administrator" },
];

const FIELD_LABELS: Record<string, string> = {
    email: "E-mail",
    userName: "Nazwa użytkownika",
    roles: "Role",
};

export default function MePage() {
    const { user, isLoading } = useAuth();

    const [selectedRole, setSelectedRole] = useState("");
    const [successMessage, setSuccessMessage] = useState("");

    const requestRole = useRequestRole();
    const { data: roleRequests = [] } = useRoleRequests();

    if (isLoading) return null;
    if (user === null) return <Navigate to="/login" replace />;

    const initial = user.email.charAt(0).toUpperCase();
    const fields = Object.entries(user);

    const handleRequest = async () => {
    if (!selectedRole) return;

    try {
        await requestRole.mutateAsync({
            requestedRole: selectedRole,
        });

        setSuccessMessage("Wniosek o nadanie roli został wysłany.");
        setSelectedRole("");
    } catch {
        setSuccessMessage("");
    }
};
    // Prevent requesting roles the user already has.
    const userRoles: string[] = Array.isArray(user.roles)
        ? user.roles
        : [];

    const requestedRoles = roleRequests.map((request) => request.requestedRole);

    const availableRoles = AVAILABLE_ROLES.filter(
        (role) =>
            !userRoles.includes(role.value) &&
            !requestedRoles.includes(role.value)
    );

    return (
        <main className="mr-4 mb-4 flex flex-col gap-4 text-white">

            {/* Profile header */}
            <section className="flex items-center gap-6 rounded-2xl bg-nav px-8 py-10">
                <span
                    aria-hidden="true"
                    className="flex h-20 w-20 shrink-0 items-center justify-center rounded-full bg-button text-4xl font-bold"
                >
                    {initial}
                </span>

                <div className="min-w-0">
                    <h1 className="truncate text-3xl font-semibold">
                        Mój profil
                    </h1>
                    <p className="mt-1 truncate text-lg text-white/70">
                        {user.email}
                    </p>
                </div>
            </section>

            {/* Account information */}
            <section className="rounded-2xl bg-nav px-8 py-10">
                <h2 className="text-2xl font-semibold">Dane konta</h2>

                <dl className="mt-6 grid gap-x-8 gap-y-4 sm:grid-cols-[auto_1fr]">
                    {fields.map(([key, value]) => (
                        <div key={key} className="contents">
                            <dt className="text-base text-white/60">
                                {FIELD_LABELS[key] ?? key}
                            </dt>
                            <dd className="text-base font-semibold">
                                {Array.isArray(value)
                                    ? value.join(", ")
                                    : String(value)}
                            </dd>
                        </div>
                    ))}
                </dl>
            </section>

            {/* Role request */}
            <section className="rounded-2xl bg-nav px-8 py-10">
                <h2 className="text-2xl font-semibold">
                    Wniosek o nadanie roli
                </h2>

                <p className="mt-2 text-sm text-white/60">
                    Wybierz rolę, o którą chcesz się ubiegać.
                </p>

                <div className="mt-6 flex flex-col gap-4 sm:flex-row">
                    <select
                        value={selectedRole}
                        onChange={(e) => {
                            setSelectedRole(e.target.value);
                            setSuccessMessage("");
                        }}
                        disabled={
                            requestRole.isPending ||
                            availableRoles.length === 0
                        }
                        className="min-h-12 flex-1 rounded-xl border border-white/10 bg-nav px-4 text-white outline-none transition focus:border-button disabled:opacity-50"
                    >
                        <option value="" className="bg-nav text-white">
                            Wybierz rolę...
                        </option>

                        {availableRoles.map((role) => (
                            <option
                                key={role.value}
                                value={role.value}
                                className="bg-nav text-white"
                            >
                                {role.label}
                            </option>
                        ))}
                    </select>

                    <button
                        type="button"
                        onClick={handleRequest}
                        disabled={
                            !selectedRole ||
                            requestRole.isPending
                        }
                        className="min-h-12 rounded-xl bg-button px-6 font-semibold text-white transition hover:brightness-110 disabled:cursor-not-allowed disabled:opacity-50"
                    >
                        {requestRole.isPending
                            ? "Wysyłanie..."
                            : "Wyślij wniosek"}
                    </button>
                </div>

                {availableRoles.length === 0 && (
                    <p className="mt-4 text-sm text-white/60">
                        Nie ma obecnie dostępnych ról do zgłoszenia.
                    </p>
                )}

                {successMessage && (
                    <p className="mt-4 text-sm text-green-400">
                        {successMessage}
                    </p>
                )}

                {requestRole.isError && (
                    <p className="mt-4 text-sm text-red-400">
                        Nie udało się wysłać wniosku. Spróbuj ponownie.
                    </p>
                )}
            </section>
        </main>
    );
}
