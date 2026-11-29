import { useState, type FormEvent } from "react";
import {Link, useNavigate, useSearchParams} from "react-router";
import {apiPost, getErrorMessage} from "../services/api"
import IconInput from "./FormInput";

interface ResetPasswordPayload
{
    email: string;
    token: string;
    newPassword: string;
}

export default function ResetPasswordForm()
{
    const [searchParams] = useSearchParams();
    const navigate = useNavigate();

    const email = searchParams.get("email") ?? "";
    const token = searchParams.get("token") ?? "";

    const [newPassword, setNewPassword] = useState("");
    const [repeatPassword, setRepeatPassword] = useState("");
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [isError, setIsError] = useState(false);
    const [message, setMessage] = useState("");

    const hasMissingParams = !email || !token;

    async function handleSumbit(e: FormEvent<HTMLFormElement>)
    {
        e.preventDefault();
        setMessage("");
        setIsError(false);

        if(hasMissingParams)
        {
            setIsError(true);
            setMessage("Link resetujący hasło jest niekompletny.");
            return;
        }

        if(newPassword !== repeatPassword)
        {
            setIsError(true);
            setMessage("Hasła są różne")
            return;
        }

        setIsSubmitting(true);

        try{
            const response = await apiPost<ResetPasswordPayload>("/Auth/reset-password", {
                email, token, newPassword
            });
            const data = await response.json().catch(() => null);
            setMessage( data?.message || "Hasło zostało zmienione")

            setTimeout(() => {navigate("/login"); }, 1500);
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
    return (
        <div>
            <div className="mx-auto my-8 w-full sm:w-3/4">
                <h1 className="text-center text-xl font-bold ">
                    Ustaw nowe hasło
                </h1>
                <p className="text-center">
                    {email ? `Dla konta ${email}` : ""}
                </p>
                
                
            </div>
            <form onSubmit={handleSumbit} className="flex w-full flex-col gap-6">
                <IconInput
                    id = "password"
                    label = "Hasło"
                    type="password"
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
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
                {message || 
                (hasMissingParams ? "Brak tokenu lub adresu e-mail w adresie URL." : "\u00A0")}
                    

                </p>


                <div className="mx-auto flex w-3/4 justify-end">
                    <button
                        type="submit"
                        disabled={isSubmitting}
                        className="mt-10 w-3/5 rounded-xl bg-button px-4 py-2 hover:bg-button-hover border border-white/20 font-bold">
                            {isSubmitting ? "Wysyłanie..." : "Zmień hasło"}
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