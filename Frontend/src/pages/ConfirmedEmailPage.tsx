import { useEffect } from "react";
import { Link, useLocation, useNavigate } from "react-router";
import MessageCard from "../components/MessageCard"; // adjust paths to your project
import { useAuth } from "../hooks/useAuth";
import { useConfirmEmail } from "../hooks/useConfirmEmail";
import type { User } from "../types/User";

const REDIRECT_DELAY_MS: number = 2000;

interface LocationState {
    from?: string;
}

// Route: /confirmed-email  (the link in the email points here)
export default function ConfirmedEmailPage() {
    const { isLoading, isSuccess, isError, error } = useConfirmEmail();
    const { refreshUser } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const from: string = (location.state as LocationState | null)?.from ?? "/";

    // After a successful confirmation: reload the user, then leave the page
    useEffect(() => {
        if (!isSuccess) return;

        let cancelled = false;
        let timer: ReturnType<typeof setTimeout> | undefined;

        refreshUser().then((refreshed: User | null) => {
            if (cancelled) return;
            timer = setTimeout(
                () => navigate(refreshed === null ? "/login" : from, { replace: true }),
                REDIRECT_DELAY_MS
            );
        });

        return () => {
            cancelled = true;
            if (timer !== undefined) clearTimeout(timer);
        };
    }, [isSuccess, refreshUser, navigate, from]);

    if (isLoading) {
        return (
            <MessageCard>
                <h1 role="status" className="text-xl font-bold">
                    Potwierdzamy twój adres e-mail. Prosimy o cierpliwość...
                </h1>
            </MessageCard>
        );
    }

    if (isError) {
        return (
            <MessageCard>
                <p role="alert" className="text-base font-semibold text-rose-300">
                    Nie udało się potwierdzić adresu e-mail. {error?.message}
                </p>
                <Link
                    to="/login"
                    className="mt-4 block text-white underline-offset-4 hover:underline"
                >
                    Przejdź do logowania
                </Link>
            </MessageCard>
        );
    }

    if (isSuccess) {
        return (
            <MessageCard>
                <h1 role="status" className="text-xl font-bold">
                    Gratulacje! Poprawnie zatwierdziłeś swój e-mail.
                </h1>
                <p className="mt-2 text-base font-normal text-white/70">
                    Za chwilę zostaniesz przekierowany…
                </p>
                <Link
                    to={from}
                    className="mt-4 block text-white underline-offset-4 hover:underline"
                >
                    Możesz teraz przejść do serwisu.
                </Link>
            </MessageCard>
        );
    }

    return null;
}
