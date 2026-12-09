import { cloneElement, type ReactElement, type ReactNode } from "react";
import { Navigate, useLocation } from "react-router";
import { useAuth } from "../hooks/useAuth"; // adjust paths to your project
import { ROLE_PRIORITY, type Role } from "../types/Role";

const CONFIRM_EMAIL_PATH: string = "/confirm-email";

interface RoleRouteProps {
    views: Partial<Record<Role, ReactElement>>; // a page or a layout per role
    children?: ReactNode; // content rendered inside the chosen layout
    fallback?: ReactElement; // shown when none of the user's roles has a view
    allowUnconfirmed?: boolean; // let users with an unconfirmed email in (default: false)
}

export default function RoleRoute({
    views,
    children,
    fallback,
    allowUnconfirmed = false,
}: RoleRouteProps) {
    const { user, isLoading } = useAuth();
    const location = useLocation();

    if (isLoading) return null; // or a spinner

    if (user === null) {
        return <Navigate to="/login" state={{ from: location.pathname }} replace />;
    }

    // Logged in, but the email isn't confirmed yet: block the page
    if (!user.emalConfirmed && !allowUnconfirmed) {
        return (
            <Navigate
                to={CONFIRM_EMAIL_PATH}
                state={{ from: location.pathname }}
                replace
            />
        );
    }

    // Highest-priority role the user has AND that this route has a view for
    const role: Role | undefined = ROLE_PRIORITY.find(
        (r: Role) => user.roles.includes(r) && views[r] !== undefined
    );
    const view: ReactElement | undefined =
        role !== undefined ? views[role] : undefined;

    if (view === undefined) {
        return fallback ?? <Navigate to="/" replace />;
    }

    // With children: pass them into the chosen layout.
    // Without: render the view as is (it can use <Outlet /> for nested routes).
    return children !== undefined ? cloneElement(view, undefined, children) : view;
}
