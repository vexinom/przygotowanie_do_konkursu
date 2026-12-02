import RegisterForm from "../components/RegisterForm";

export default function RegisterPage()
{
    return (
        <>
            <div className="mx-auto mb-6 w-full sm:w-3/4">
                <h1 className="text-left text-xl font-bold">
                    Zarejestruj się już dziś
                </h1>
                <br/>
                <p>Jakiś kolejny losowy opis</p>
                
            </div>

            <RegisterForm/>
        </>
    )
}