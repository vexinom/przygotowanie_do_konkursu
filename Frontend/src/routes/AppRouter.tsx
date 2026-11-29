import { BrowserRouter, Route, Routes } from "react-router";
import HomePage from "../pages/HomePage.tsx";
import LoginPage from "../pages/LoginPage.tsx";
import ScrollPage from "../pages/ScrollPage.tsx";
import RegisterPage from "../pages/RegisterPage.tsx";
import DefaultLayout from "../layouts/DefaultLayout.tsx";
import LoginLayout from "../layouts/LoginLayout.tsx";
import RegisterLayout from "../layouts/RegisterLayout.tsx";
import ForgotPasswordPage from "../pages/ForgotPasswordPage.tsx"
import ResetPasswordPage from "../pages/ResetPasswordPage.tsx"

export default function AppRouter() {
    return (
        <BrowserRouter>
            <Routes>
                <Route element={<LoginLayout />}>
                    <Route path="login" element={<LoginPage/>} />
                    <Route path="forgot-password" element={<ForgotPasswordPage/>} />
                    <Route path="reset-password" element={<ResetPasswordPage/>}/>
                </Route>

                <Route element={<RegisterLayout />}>
                    <Route path="register" element={<RegisterPage/>} />
                </Route>

                <Route element={<DefaultLayout />}>
                    <Route index element={<HomePage />}></Route>
                    <Route path="scroll" element={<ScrollPage />}></Route>
                </Route>
            </Routes>
        </BrowserRouter>
    )
}