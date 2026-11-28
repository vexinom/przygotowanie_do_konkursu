import { Outlet, useNavigate } from "react-router";
import avatarImg from "../assets/avatar_icon.png";
import treeImg from "../assets/tree.png";
import logoImg from "../assets/logo.png";
import LoginForm from "../components/LoginForm";

export default function LoginLayout()
{
    const navigate = useNavigate();
    return(
        <div className="flex min-h-dvh w-full p-0 py-4 sm:p-4 text-white">

            <div className="box-border flex flex-1 flex-h-dvh sm:min-h-[calc(100dvh-2rem)] rounded-2xl">
                
                <div className="flex w-full min-h-full flex-col items-stretch lg:flex-row rounded-2xl bg-main-bg">

                    <div className="flex w-full py-3 sm:p-6 lg:w-1/2">

                        <div className="flex w-full flex-col items-center justify-center rounded-none sm:rounded-2xl sm:border sm:border-main-border py-3 sm:p-4 "> 
                            
                            <div className="relative w-full sm:w-3/4 mt-14 py-8 flex-col rounded-2xl bg-white/10 border border-white/10">
                            
                                <div className="absolute -top-12 left-1/2 h-24 w-24 -translate-x-1/2 overflow-hidden rounded-full border border-white/40 bg-[#2b2727]">
                                    <img
                                        src={avatarImg}
                                        alt=""
                                        className="h-full w-full object-cover"
                                    />
                                </div>

                                <div className="mx-auto my-8 w-full sm:w-3/4">
                                    <h1 className="text-center text-xl font-bold ">
                                        Witaj ponownie na MathScroll
                                    </h1>
                                    <p className="text-center">
                                       Jakiś losowy opis idk
                                    </p>
                                    
                                    
                                </div>

                                <LoginForm/>
                                <Outlet/>


                            

                            

                            </div>

                        </div>
                    </div>

                    <div className="relative hidden flex-1 self-stretch p-6 lg:block lg:w-1/2">
                        <img
                                src={logoImg}
                                alt=""
                                className="pointer-events-none relative z-10 mx-auto mt-4 max-h-1/3 w-auto object-contain"
                        />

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