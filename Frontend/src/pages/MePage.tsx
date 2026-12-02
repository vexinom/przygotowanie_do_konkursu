import { Navigate } from "react-router";
import { useAuth } from "../hooks/useAuth"; // adjust path to your project

const FIELD_LABELS: Record<string, string> = {
    email: "E-mail",
    userName: "Nazwa użytkownika",
    roles: "Role",
};

export default function MePage() {
    const { user, isLoading } = useAuth();

    if (isLoading) return null; // or a spinner
    if (user === null) return <Navigate to="/login" replace />;

    const initial: string = user.email.charAt(0).toUpperCase();
    const fields: [string, unknown][] = Object.entries(user);

    return (
        <main className="mr-4 mb-4 flex flex-col gap-4 text-white">
            <section className="flex items-center gap-6 rounded-2xl bg-nav px-8 py-10">
                <span
                    aria-hidden="true"
                    className="flex h-20 w-20 shrink-0 items-center justify-center rounded-full bg-button text-4xl font-bold"
                >
                    {initial}
                </span>
                <div className="min-w-0">
                    <h1 className="truncate text-3xl font-semibold">Mój profil</h1>
                    <p className="mt-1 truncate text-lg font-normal text-white/70">
                        {user.email}
                    </p>
                </div>
            </section>

            <section className="rounded-2xl bg-nav px-8 py-10">
                <h2 className="text-2xl font-semibold">Dane konta</h2>
                <dl className="mt-6 grid gap-x-8 gap-y-4 sm:grid-cols-[auto_1fr]">
                    {fields.map(([key, value]: [string, unknown]) => (
                        <div key={key} className="contents">
                            <dt className="text-base font-normal text-white/60">
                                {FIELD_LABELS[key] ?? key}
                            </dt>
                            <dd className="text-base font-semibold">{Array.isArray(value) ? value.join(", ") : String(value)}</dd>
                        </div>
                    ))}
                </dl>
            </section>
        </main>
    );
}