
import { useState, useEffect } from "react";
import { Link, Navigate, useLocation, useNavigate } from "react-router";
import MessageCard from "../components/MessageCard";
import { useAuth } from "../hooks/useAuth";
import type { User } from "../types/User";
import { config } from "../config";

interface LocationState {
    from?: string;
}

export default function ConfirmEmailPage() {
    const { user, isLoading, refreshUser } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();

    const from =
        (location.state as LocationState | null)?.from ?? "/";

    const params = new URLSearchParams(location.search);
    const email = params.get("email");
    const token = params.get("token");

    const [isChecking, setIsChecking] = useState(false);
    const [notConfirmedYet, setNotConfirmedYet] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [confirmed, setConfirmed] = useState(false);

    useEffect(() => {
        if (!email || !token) {
            setError("Nieprawidłowy link potwierdzający.");
            return;
        }

        let cancelled = false;

        async function confirmEmail() {
            try {
                const response = await fetch(
                    `${config.API_URL}/Auth/confirm-email`,
                    {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json",
                            Accept: "*/*",
                        },
                        body: JSON.stringify({
                            email,
                            token,
                        }),
                    }
                );

                if (!response.ok) {
                    const data = await response.json().catch(() => null);
                    throw new Error(
                        data?.message ?? "Nie udało się potwierdzić adresu e-mail."
                    );
                }

                if (!cancelled) {
                    setConfirmed(true);
                }
            } catch (err) {
                if (!cancelled) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Wystąpił nieoczekiwany błąd."
                    );
                }
            }
        }

        confirmEmail();

        return () => {
            cancelled = true;
        };
    }, [email, token]);

    async function handleRecheck(): Promise<void> {
        setIsChecking(true);
        setNotConfirmedYet(false);

        try {
            const refreshed: User | null = await refreshUser();

            if (refreshed?.emalConfirmed) {
                navigate(from, { replace: true });
            } else {
                setNotConfirmedYet(true);
            }
        } finally {
            setIsChecking(false);
        }
    }

    if (isLoading) return null;

    if (user === null) {
        return (
            <MessageCard>
                <p className="text-base font-normal">
                    Zaloguj się, aby dokończyć potwierdzanie adresu e-mail.
                </p>
                <Link to="/login" className="mt-4 block underline">
                    Przejdź do logowania
                </Link>
            </MessageCard>
        );
    }

    if (confirmed && user.emalConfirmed) {
        return <Navigate to={from} replace />;
    }

    return (
        <MessageCard>
            <h1 className="text-xl font-bold">
                Potwierdź swój adres e-mail
            </h1>

            {confirmed ? (
                <>
                    <p className="mt-4">
                        Adres e-mail został potwierdzony pomyślnie!
                    </p>

                    <button
                        type="button"
                        onClick={handleRecheck}
                        disabled={isChecking}
                        className="mt-6 rounded-xl bg-button px-6 py-3 font-bold disabled:opacity-50"
                    >
                        {isChecking
                            ? "Sprawdzanie…"
                            : "Przejdź dalej"}
                    </button>
                </>
            ) : error ? (
                <p role="alert" className="mt-4 text-rose-300">
                    {error}
                </p>
            ) : (
                <p className="mt-4">
                    Potwierdzanie adresu e-mail...
                </p>
            )}

            {notConfirmedYet && (
                <p role="status" className="mt-4 text-rose-300">
                    Adres nie został jeszcze potwierdzony.
                </p>
            )}
        </MessageCard>
    );
}
