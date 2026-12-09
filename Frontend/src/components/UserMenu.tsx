import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router";
import { useAuth } from "../hooks/useAuth"; // adjust paths to your project
import type { User } from "../types/User";

interface UserMenuProps {
    user: User;
}

export default function UserMenu({ user }: UserMenuProps) {
    const { logout } = useAuth();
    const navigate = useNavigate();
    const [open, setOpen] = useState<boolean>(false);
    const containerRef = useRef<HTMLDivElement>(null);

    // Close on outside click and on Escape (only while open)
    useEffect(() => {
        if (!open) return;

        const handleMouseDown = (e: MouseEvent): void => {
            if (
                containerRef.current &&
                !containerRef.current.contains(e.target as Node)
            ) {
                setOpen(false);
            }
        };
        const handleKeyDown = (e: KeyboardEvent): void => {
            if (e.key === "Escape") setOpen(false);
        };

        document.addEventListener("mousedown", handleMouseDown);
        document.addEventListener("keydown", handleKeyDown);
        return () => {
            document.removeEventListener("mousedown", handleMouseDown);
            document.removeEventListener("keydown", handleKeyDown);
        };
    }, [open]);

    async function handleLogout(): Promise<void> {
        setOpen(false);
        await logout();
        navigate("/login");
    }

    const initial: string = user.email.charAt(0).toUpperCase();

    return (
        <div ref={containerRef} className="relative">
            <button
                type="button"
                onClick={() => setOpen((prev: boolean) => !prev)}
                aria-haspopup="true"
                aria-expanded={open}
                className="flex items-center gap-3 rounded px-3 py-2 hover:bg-nav-button-hover"
            >
                <span
                    aria-hidden="true"
                    className="flex h-8 w-8 items-center justify-center rounded-full bg-button text-base font-bold"
                >
                    {initial}
                </span>
                <svg
                    aria-hidden="true"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className={`h-4 w-4 transition-transform ${open ? "rotate-180" : ""}`}
                >
                    <path d="M3 8l9 9 9-9" />
                </svg>
            </button>

            {open && (
                <div className="absolute right-0 z-50 mt-2 w-64 rounded-2xl border border-white/15 bg-side-nav p-4 shadow-lg">
                    <div 
                      className="flex items-center gap-3 transition-all duration-200 hover:-translate-y-1 hover:shadow-xl cursor-pointer"
                      onClick={() => navigate("/me")}
                    >
                        <span
                            aria-hidden="true"
                            className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-button text-lg font-bold"
                        >
                            {initial}
                        </span>
                        <div className="min-w-0">
                            <p className="truncate text-base font-semibold">{user.email}</p>
                            <p className="text-sm font-normal text-white/70">{user.roles.join(", ")}</p>
                        </div>
                    </div>

                    <div className="my-4 border-t border-white/15" />

                    <button
                        type="button"
                        onClick={handleLogout}
                        className="w-full rounded bg-button px-4 py-2 text-base font-bold hover:bg-button-hover"
                    >
                        Logout
                    </button>
                </div>
            )}
        </div>
    );
}