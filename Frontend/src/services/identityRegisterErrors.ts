type IdentityErrorItem = {
    code?: string;
    description?: string;
}

function extractQuotedValue(description?: string): string | null {
    if (!description) return null;
    const match = description.match(/'([^']+)'/);
    return match ? match[1] : null;
}

export function formatIdentityError(error: IdentityErrorItem): string {
    const value = extractQuotedValue(error.description);

    switch (error.code) {
        case "DuplicateUserName":
            return value
                ? `Nazwa użytkownika '${value}' jest już zajęta.`
                : "Ta nazwa użytkownika jest już zajęta.";

        case "DuplicateEmail":
            return value
                ? `Adres e-mail '${value}' jest już zajęty.`
                : "Ten adres e-mail jest już zajęty.";

        case "PasswordRequiresUpper":
            return "Hasło musi zawierać co najmniej jedną wielką literę (A–Z).";

        case "PasswordRequiresLower":
            return "Hasło musi zawierać co najmniej jedną małą literę (a–z).";

        case "PasswordRequiresDigit":
            return "Hasło musi zawierać co najmniej jedną cyfrę (0–9).";

        case "PasswordRequiresNonAlphanumeric":
            return "Hasło musi zawierać co najmniej jeden znak specjalny (np. !, @, #).";

        case "PasswordTooShort": {
            const minLength = error.description?.match(/\d+/)?.[0];
            return minLength
                ? `Hasło jest za krótkie — powinno mieć co najmniej ${minLength} znaków.`
                : "Hasło jest za krótkie.";
        }

        case "InvalidUserName":
            return value
                ? `Nazwa użytkownika '${value}' jest niepoprawna — użyj tylko dozwolonych znaków.`
                : "Nazwa użytkownika jest niepoprawna.";

        case "InvalidEmail":
            return value
                ? `Adres '${value}' nie jest poprawnym adresem e-mail.`
                : "Podany adres e-mail jest niepoprawny.";

        default:
            return error.description || "Wystąpił błąd podczas rejestracji.";
    }
}