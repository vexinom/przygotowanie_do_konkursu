import { useContext } from "react";
import { AuthContext } from "../contexts/AuthContext";
import type { AuthContextValue } from "../types/AuthContextValue";

export function useAuth(): AuthContextValue {
    const ctx: AuthContextValue | null = useContext(AuthContext);
    if (ctx === null) {
        throw new Error("useAuth must be used inside <AuthProvider>");
    }
    return ctx;
}