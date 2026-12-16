import { BrowserRouter, Route, Routes } from "react-router";

import DefaultLayout from "../layouts/DefaultLayout.tsx";
import HomePage from "../pages/HomePage.tsx";
import ProblemSetsPage from "../pages/ProblemSetsPage.tsx";

import AuthLayout from "../layouts/AuthLayout.tsx";
import LoginPage from "../pages/LoginPage.tsx";
import RegisterPage from "../pages/RegisterPage.tsx";


import ForgotPasswordPage from "../pages/ForgotPasswordPage.tsx"
import ResetPasswordPage from "../pages/ResetPasswordPage.tsx"

import InformationLayout from "../layouts/InformationLayout.tsx";
import ConfirmEmailPage from "../pages/ConfirmEmailPage.tsx";
import AboutPage from "../pages/AboutPage.tsx";
import MePage from "../pages/MePage.tsx";
import ScrollProblemSetPage from "../pages/ScrollProblemSetPage.tsx";
import RoleRoute from "./RoleRoute.tsx";
import AdminLayout from "../layouts/AdminLayout.tsx";
import UsersPage from "../pages/UsersPage.tsx";
import RoleRequestPage from "../pages/RoleRequestsPage.tsx";
import GroupsPage from "../pages/GroupsPage.tsx";
import ConfirmedEmailPage from "../pages/ConfirmedEmailPage.tsx";

export default function AppRouter() {
    return (
        <BrowserRouter>
            <Routes>
                {/* AUTHORIZATION */}
                <Route element={<AuthLayout />}>
                    <Route path="login" element={<LoginPage/>} />
                    <Route path="register" element={<RegisterPage/>} />
                    <Route path="forgot-password" element={<ForgotPasswordPage/>} />
                    <Route path="reset-password" element={<ResetPasswordPage/>}/>
                </Route>

                <Route element={<RoleRoute 
                allowUnconfirmed
                views={{
                    Admin: <InformationLayout />,
                    Teacher: <InformationLayout />,
                    Student: <InformationLayout />
                }}/>}>
                    <Route path="confirm-email" element={<ConfirmEmailPage />} />
                    <Route path="confirmed-email" element={<ConfirmedEmailPage />} />
                </Route>

                {/* MAIN APPLICATION */}
                <Route element={<RoleRoute views={{
                    Admin: <AdminLayout />,
                    Teacher: <AdminLayout />,
                    Student: <DefaultLayout />
                }}/> }> 
                    <Route index element={<HomePage />}></Route>
                    <Route path="about" element={<AboutPage />}></Route>
                    <Route path="problemSets" element={<ProblemSetsPage />}></Route>
                    <Route path="problemSets/:id" element={<ScrollProblemSetPage />}></Route>
                    <Route path="me" element={<MePage />}></Route>

                    <Route 
                        path="users"
                        element={
                            <RoleRoute 
                                views={{
                                    Admin: <UsersPage />
                                }}
                            />
                        }
                    ></Route>
                    <Route 
                        path="role-requests"
                        element={
                            <RoleRoute 
                                views={{
                                    Admin: <RoleRequestPage />
                                }}
                            />
                        }
                    ></Route>
                    <Route path="classes" element={<GroupsPage />}/>
                </Route>
            </Routes>
        </BrowserRouter>
    )
}