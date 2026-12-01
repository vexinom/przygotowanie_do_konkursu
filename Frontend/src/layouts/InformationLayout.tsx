import { Outlet } from "react-router";

export default function InformationLayout() {
    return (
        <main className="px-4 py-4 h-screen min-w-0 flex flex-1 flex-col overflow-hidden text-white">

            <div className="h-full box-border flex-1 overflow-auto rounded-2xl bg-main-bg p-6">
                <Outlet />  {/* Placeholder for child elements defined in AppRouter.tsx automatically replaced. */}
            </div>
        </main>
    )
}