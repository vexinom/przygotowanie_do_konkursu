import { Outlet, useNavigate } from "react-router";
import avatarImg from "../assets/avatar_icon.png";
import treeImg from "../assets/tree.png";
import LoginForm from "../components/LoginForm";
import RegisterForm from "../components/RegisterForm";

export default function LoginLayout()
{
    const navigate = useNavigate();
    return(
        <div className="flex min-h-dvh w-full p-0 py-4 sm:p-4 text-white">

            <div className="box-border flex flex-1 flex-h-dvh sm:min-h-[calc(100dvh-2rem)] rounded-2xl">
                
                <div className="flex w-full min-h-full flex-col items-stretch lg:flex-row rounded-2xl bg-main-bg">

                    <div className="flex w-full py-3 sm:p-6 lg:w-1/2">

                        <div className="flex w-full flex-col items-center justify-center rounded-none sm:rounded-2xl sm:border sm:border-main-border py-3 sm:p-4 "> 
                            
                            <div className="relative w-full sm:w-3/4 mt-10 py-16 px-6 flex-col rounded-2xl bg-white/10 border border-white/10">
                                
                                <div className="mx-auto mb-6 w-full sm:w-3/4">
                                    <h1 className="text-left text-xl font-bold">
                                        Zarejestruj się już dziś
                                    </h1>
                                    <br/>
                                    <p>Jakiś kolejny losowy opis</p>
                                    
                                </div>

                                <RegisterForm/>

                                <Outlet/>

                            </div>                           
                        </div>
                    </div>

                    <div className="relative hidden flex-1 self-stretch p-6 lg:block lg:w-1/2">
                        <img
                            src={treeImg}
                            alt=""
                            className="pointer-events-none absolute bottom-0 left-1/2 max-h-[65%] max-w-full -translate-x-1/2 object-contain object-bottom"
                        />
                    </div>

            
                </div>
            </div>
        </div>
    )
}