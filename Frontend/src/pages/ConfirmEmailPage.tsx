import { Link } from "react-router";
import { useConfirmEmail } from "../hooks/useConfirmEmail";

export default function ConfirmedEmailPage() {
    const {
        isLoading,
        isSuccess,
        isError,
        error,
    } = useConfirmEmail();

    if (isLoading) 
        return (<>
            <div className="mx-auto my-8 w-full sm:w-3/4">
                <h1 className="text-center text-xl font-bold ">
                    Potwierdzamy twój adres e-mail. Prosimy o cierpliwość...
                </h1>
            </div>
        </>) 
    else if (isError)
        return (<>
            <div className="mx-auto my-8 w-full sm:w-3/4">
                <div className="flex items-center gap-3 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-red-700">
                    <span className="text-lg">⚠️</span>
                    <p className="text-sm font-medium">
                        Nie udało się potwierdzić adresu e-mail. {error?.message}
                    </p>
                </div>
            </div>
        </>)
    else if (isSuccess)
        return (<>
            <div className="mx-auto my-8 w-full sm:w-3/4">
                <h1 className="text-center text-xl font-bold ">
                    Gratulacje! Poprawnie zatwierdziłeś swój e-mail.
                </h1>
                <Link
                    to="/"
                    className="block text-center text-white underline-offset-4 hover:underline">
                    Możesz teraz przejść do serwisu.
                </Link>
            </div>
        </>)
    else
        return null
}