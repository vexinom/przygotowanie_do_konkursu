import { useEffect, useState } from "react";
import { Outlet } from "react-router";
import Sidebar from "../components/Sidebar";
import DefaultNavbar from "../components/DefaultNavbar";

export default function DefaultLayout() {
    const [sidebarOpen, setSidebarOpen] = useState(false);

    useEffect(() => {
        if (!sidebarOpen) return;
        const handleKeyDown = (e: KeyboardEvent) => {
            if (e.key === "Escape") setSidebarOpen(false);
        };
        window.addEventListener("keydown", handleKeyDown);
        return () => window.removeEventListener("keydown", handleKeyDown);
    }, [sidebarOpen]);

    return (
        <div className="relative flex min-h-dvh w-full max-w-full flex-col overflow-x-hidden md:h-dvh md:flex-row md:overflow-hidden">
            {sidebarOpen && (
                <div
                    className="fixed inset-0 z-30 bg-black/70 backdrop-blur-[2px] md:hidden"
                    onClick={() => setSidebarOpen(false)}
                />
            )}

            <aside
                className={`fixed inset-y-0 left-0 z-40 w-72 max-w-[85vw] shrink-0 overflow-y-auto border-r border-white/10 bg-[#0d0710] shadow-2xl transition-transform duration-200 ease-out md:static md:z-auto md:flex md:h-full md:w-auto md:max-w-none md:translate-x-0 md:flex-col md:overflow-y-auto md:border-r-0 md:bg-transparent md:shadow-none [&>*]:md:flex-1 [&>*]:md:h-full ${
                    sidebarOpen ? "translate-x-0" : "-translate-x-full"
                }`}
            >
                <Sidebar />
            </aside>

            <div className="flex min-w-0 flex-1 flex-col md:overflow-hidden">
                <div className="flex items-center gap-2 pt-2 pr-2 pl-2 md:gap-0 md:pt-0 md:pr-0 md:pl-0">
                    <button
                        type="button"
                        aria-label="Toggle menu"
                        onClick={() => setSidebarOpen((prev) => !prev)}
                        className="flex h-14 w-14 shrink-0 items-center justify-center rounded-2xl border border-white/10 bg-main-bg text-white transition hover:bg-white/10 md:hidden"
                    >
                        <svg className="h-8 w-8" fill="none" stroke="currentColor" strokeWidth="2.2" viewBox="0 0 24 24">
                            <path strokeLinecap="round" strokeLinejoin="round" d="M4 6h16M4 12h16M4 18h16" />
                        </svg>
                    </button>
                    <div className="min-w-0 flex-1 overflow-x-auto [&>*]:min-w-max">
                        <DefaultNavbar />
                    </div>
                </div>

                <main className="m-2 flex min-w-0 flex-1 flex-col text-white sm:mt-0 sm:mr-4 sm:mb-4 sm:ml-0 md:overflow-hidden">
                    <div className="box-border min-w-0 flex-1 overflow-auto rounded-2xl bg-main-bg p-4 sm:p-6">
                        <Outlet />
                    </div>
                </main>
            </div>
        </div>
    );
}