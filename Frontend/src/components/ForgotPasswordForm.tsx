import { useState, type FormEvent } from "react";
import {Link} from "react-router";
import {apiPost, getErrorMessage} from "../services/api"
import IconInput from "./FormInput";

interface ForgotPasswordPayload
{
    email: string;
}    

export default function ForgotPasswordForm()
{
    const[email, setEmail] = useState("");
    const [message, setMessage] = useState("");
    const [isError, setIsError] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);
    
    async function handleSubmit(e: FormEvent<HTMLFormElement>) 
    {
        e.preventDefault();
        setMessage("");
        setIsError(false);
        setIsSubmitting(true);


        try
        {
            const response = await apiPost<ForgotPasswordPayload>("/Auth/forgot-password", {email});
            const data = await response.json().catch(() => null);

            setMessage( data?.message || "Wiadomość z resetem hasła została wysłana na wskazany mail")

        }
        catch (error)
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
            <div className="mx-auto my-8 w-full sm:w-3/4">
                <h1 className="text-center text-xl font-bold ">
                    Znajdź swoje konto
                </h1>
                <p className="text-center">
                    Wprowadź adres e-mail
                </p>
            </div>

            <form onSubmit={handleSubmit} className=" flex flex-col gap-4 ">
                <IconInput
                    id = "email"
                    label = "E-mail"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    placeholder="Wprowadż e-mail"
                />

                <p role="alert"
                    aria-live="polite"
                    className={`mx-auto min-h-10 w-full sm:w-3/4 text-left text-sm font-bold transition-opacity ${
                        isError? "text-rose-300" : "text-emerald-300" 
                    } ${message ? "opacity-100" : "opacity-0"}`}>

                    {message || "\u00A0"}

                </p>

                <div className="mx-auto flex w-3/4 justify-end">
                    <button
                        type="submit"
                        disabled={isSubmitting}
                        className="mt-10 w-3/5 rounded-xl bg-button px-4 py-2 hover:bg-button-hover border border-white/20 font-bold">
                            {isSubmitting ? "Wysyłanie..." : "Kontynuuj"}
                    </button>
                </div>

                <div className="mx-auto mt-4 flex items-center justify-center gap-1.5 p-4 w-11/12 border-t border-white/15 text-center text-sm">
                    <Link
                        to="/login"
                        className="font-bold text-white underline-offset-4 hover:underline">
                    Wróć do logowania
                    </Link>
                    
                </div>

            </form>
        </div>
    );
}