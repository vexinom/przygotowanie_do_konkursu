import { createContext, useCallback, useEffect, useMemo, useState } from "react";
import type { ReactNode } from "react";

import { apiGet, apiPost } from "../services/api";

import type { User } from "../types/User";
import type { AuthContextValue } from "../types/AuthContextValue";

export const AuthContext = createContext<AuthContextValue | null>(null);
interface AuthProviderProps { children: ReactNode; }

export function AuthProvider({ children }: AuthProviderProps) {
    const [user, setUser] = useState<User | null>(null);
    const [isLoading, setIsLoading] = useState<boolean>(true);

    const fetchUser = useCallback(async (): Promise<User | null> => {
        try {
            return await apiGet<User>("/Auth/me");
        } catch {
            return null; // 401 = not logged in
        }
    }, []);

    // Ask the backend who we are on every page load / refresh
    useEffect(() => {
        let cancelled = false;

        fetchUser().then((u: User | null) => {
        if (cancelled) return;
            setUser(u);
            setIsLoading(false);
        });

        return () => {
            cancelled = true;
        };
    }, [fetchUser]);

    const login = useCallback(
        async (email: string, password: string): Promise<void> => {
        await apiPost<{ email: string; password: string }>("/Auth/login", {
            email,
            password,
        });
        setUser(await fetchUser());
        },
        [fetchUser]
    );

    const logout = useCallback(async (): Promise<void> => {
        try {
            await apiPost<Record<string, never>>("/Auth/logout", {});
        } 
        finally {
            setUser(null);
        }
    }, []);

    const refreshUser = useCallback(async (): Promise<User | null> => {
    const refreshed: User | null = await fetchUser();
    setUser(refreshed);
    return refreshed;
}, [fetchUser]);

    const value: AuthContextValue = useMemo(
        () => ({ user, isLoading, login, logout, refreshUser }),
        [user, isLoading, login, logout, refreshUser]
    );

    return (
        <AuthContext.Provider value={value}>
            {children}
        </AuthContext.Provider>
    );
}