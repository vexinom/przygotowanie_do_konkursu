import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router";
import {apiPost, getErrorMessage} from "../services/api"
import IconInput from "./FormInput";
import { useAuth } from "../hooks/useAuth";

interface RegisterPayload{
    userName: string;
    email: string;
    password: string;
}

export default function RegisterForm()
{
    const navigate = useNavigate();
    const [email, setEmail] = useState("");
    const [userName, setUserName] = useState("");
    const [password, setPassword] = useState("");
    const [repeatPassword, setRepeatPassword] = useState("");
    const [message, setMessage] = useState("");
    const [isError, setIsError] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    const { login } = useAuth();

    async function handleSubmit(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();
        setMessage("");
        setIsError(false);

        if(password !== repeatPassword){
            setIsError(true);
            setMessage("Hasła są różne")
            return;
        }
        setIsSubmitting(true);
        try{
            await apiPost<RegisterPayload>("/Auth/register", {
                userName, email, password
            });
            setIsError(false);
            setMessage("Udało się zarejestrować.");
            login(email, password);
            setTimeout(() => {navigate("/"); }, 1500);

            
        }
        catch(error)
        {
            setIsError(true);
            setMessage(getErrorMessage(error));
        }
        finally
        {
            setIsSubmitting(false);
        }

    }



    return(
        
        <div>
            <form onSubmit={handleSubmit} className="flex w-full flex-col gap-6">
                
                <IconInput
                    id = "email"
                    label = "E-mail"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    placeholder="Wprowadż e-mail"
                    wrapperClassName="w-full"
                />

                <IconInput
                    id = "nickname"
                    label = "Nick użytkownika"
                    type="text"
                    value={userName}
                    onChange={(e) => setUserName(e.target.value)}
                    required
                    minLength={3}
                    placeholder="Wprowadź nick"
                    wrapperClassName="w-full"
                />

                <IconInput
                    id = "password"
                    label = "Hasło"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                    minLength={8}
                    placeholder="Wprowadź hasło"
                    wrapperClassName="w-full"
                />

                <IconInput
                    id = "repeatPassword"
                    label = "Powtórz hasło"
                    type="password"
                    value={repeatPassword}
                    onChange={(e) => setRepeatPassword(e.target.value)}
                    required
                    minLength={8}
                    placeholder="Powtórz hasło"
                    wrapperClassName="w-full"
                />

                 <p
                    role="alert"
                    aria-live="polite"
                    className={`mx-auto min-h-10 w-full sm:w-3/4 text-left text-sm font-bold transition-opacity ${
                        isError? "text-rose-300" : "text-emerald-300" 
                        } ${message ? "opacity-100" : "opacity-0"}`}
                >
                    
                {message
                    ?message.split("\n").map((line, index, arr) => (
                            <span key={index}>
                                {line}
                                {index < arr.length - 1 && <br/> }
                            </span>
                        ))
                    : ""}
                    

                </p>
                

                <div className="mx-auto mt-4 w-3/4 flex justify-end mt-10 border-t border-white/15">
                    <button
                        type="submit"
                        disabled={isSubmitting}
                        className=" mt-10 w-3/4 rounded-xl bg-button px-4 py-2 hover:bg-button-hover border border-white/20 font-bold">
                        {isSubmitting? "Rejestrowanie..." : "Zarejestruj"}
                    </button>
                </div>
                
            </form>
            
         </div>       
           
    );
}