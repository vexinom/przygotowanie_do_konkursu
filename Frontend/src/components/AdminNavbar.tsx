import { useNavigate } from "react-router";
import { useAuth } from "../hooks/useAuth";
import UserMenu from "./UserMenu";

export default function AdminNavbar() {
    const navigate = useNavigate();
    const { user, isLoading } = useAuth();

    return (
        <nav className="mt-4 mb-4 mr-4 ml-0 h-24 rounded-2xl grid grid-cols-[1fr_auto_1fr] items-center bg-nav px-8 py-4 text-white text-xl font-semibold">
            {/* left column: empty spacer (put a logo here later if you want) */}
            <div />

            {/* center column: links */}
            <div className="flex items-center">
                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/")}
                >
                    Home
                </button>

                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/about")}
                >
                    About
                </button>

                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/problemSets")}
                >
                    ProblemSets
                </button>

                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/users")}
                >
                    Users
                </button>

                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/roles")}
                >
                    Roles
                </button>

                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/classes")}
                >
                    Classes
                </button>
                <button
                    className="px-4 py-2 rounded hover:bg-nav-button-hover"
                    onClick={() => navigate("/role-requests")}
                >
                    Role Requests
                </button>
            </div>

            {/* right column: login / user menu */}
            <div className="flex items-center gap-3 justify-self-end">
                {isLoading ? null : user ? (
                    <UserMenu user={user} />
                ) : (
                    <button
                        onClick={() => navigate("/login")}
                        className="rounded bg-button px-4 py-2 hover:bg-button-hover"
                    >
                        Login
                    </button>
                )}
            </div>
        </nav>
    );
}