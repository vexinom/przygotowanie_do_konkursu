import { useState, type FormEvent } from "react";
import { useNavigate, Link } from "react-router";
import {apiPost, getErrorMessage} from "../services/api"
import {config} from "../config"
import IconInput from "./FormInput";


export default function LoginForm()
{
    const navigate = useNavigate();
    const[email, setEmail] = useState("");
    const[password, setPassword] = useState("");
    const[message, setMessage] = useState("");
    const[isLoggedIn, setIsLoggedIn] = useState(false);

    async function handleSubmit(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();

        setMessage("");

        try{
            console.log("config.API_URL:", config.API_URL);
            await apiPost<{email: string, password: string}>(
                "/Auth/login",
                {email, password}
            );
            setIsLoggedIn(true);
        }
        catch (error){
            setMessage(getErrorMessage(error));
        }
    }

    if(isLoggedIn)
    {
        return(
            <div className="flex h-full w-full flex-col items-center justify-center gap-4 rounded-2xl bg-main-bg p-6 text-white">
                <h1 className="text-2xl font-bold">Testowa strona po zalogowaniu</h1>
                <p>Zalogowano jako: {email}</p>
                <button
                    type="button"
                    onClick={() => {
                        setIsLoggedIn(false);
                        setPassword("");
                        setMessage("");
                    }}
                    className="rounded-xl bg-button px-4 py-2 font-bold border border-white/20"
                >
                    Wróć do logowania
                </button>
            </div>
        );
    }

    return (
        <div>

            <div className="mx-auto my-8 w-full sm:w-3/4">
                <h1 className="text-center text-xl font-bold ">
                    Witaj ponownie na MathScroll
                </h1>
                <p className="text-center">
                    Jakiś losowy opis idk
                </p>
                
                
            </div>

            <form onSubmit={handleSubmit} className=" flex flex-col gap-4 ">

                <IconInput
                    id = "email"
                    label = "Email"
                    iconName="icon-user"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    placeholder="Enter e-mail"
                />

                <IconInput
                    id="password"
                    label="password"
                    iconName="icon-lock"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                    placeholder="Enter password"
                />

                

                <div className="mx-auto mt-7 flex w-11/12 sm:w-3/4 gap-2.5">
                    <input
                        id="remember"
                        name="remember"
                        type="checkbox"
                        className="h-5 w-5 cursor-pointer rounded-md bg-[#9b9b9b]"
                    />
                    <label
                        htmlFor="remember"
                        className="text-sm font-semibold text-gray-300"
                    >
                        Remember me
                    </label>
            
                </div>

                <p
                    role="alert"
                    aria-live="polite"
                    className={`mx-auto w-11/12 min-h-5 sm:w-3/4 text-sm font-bold text-rose-300 transition-opacity ${
                        message ? "opacity-100" : "opacity-0"
                    }`}
                >
                    {message || " "}
                </p>

                <div className="mx-auto w-11/12 flex flex-col items-start text-left font-bold text-gray-300 sm:w-3/4">
                    <Link
                        to="/forgot-password"
                        className="hover:underline">
                        I don't remember password
                    </Link>
                
                </div>
                
                <div className="mx-auto flex w-3/4 justify-end">
                    <button
                        type="submit"
                        className="mt-10 w-3/5 rounded-xl bg-button px-4 py-2 hover:bg-button-hover border border-white/20 font-bold">
                            Log in
                    </button>
                </div>

                <div className="mx-auto mt-4 flex items-center justify-center gap-1.5 p-4 w-11/12 border-t border-white/15 text-center text-sm">
                    <span>Nie masz konta?</span>
                    <Link
                        to="/register"
                        className="font-bold text-white underline-offset-4 hover:underline">
                    Zarejestruj się
                    </Link>
                    
                </div>

                

                
            </form>
        </div>

        
    );
}