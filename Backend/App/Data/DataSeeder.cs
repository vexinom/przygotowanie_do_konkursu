using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
    var context = serviceProvider.GetRequiredService<AppDbContext>();

    await SeedRolesAsync(roleManager);
    await SeedUsersAsync(userManager);
    await SeedProblemsAsync(context);
}

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles =
        {
            Roles.Student,
            Roles.Teacher,
            Roles.Admin
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole<Guid>(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Nie udało się utworzyć roli {role}: {FormatErrors(result)}");
                }
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<AppUser> userManager)
    {
        await EnsureUserAsync(userManager, "admin", "admin@amu.edu.pl", "Admin123!", Roles.Admin);
        await EnsureUserAsync(userManager, "nauczyciel", "nauczyciel@amu.edu.pl", "Teacher123!", Roles.Teacher);
        await EnsureUserAsync(userManager, "uczen", "uczen@amu.edu.pl", "Student123!", Roles.Student);
    }

    private static async Task EnsureUserAsync(
        UserManager<AppUser> userManager, string username,  string email, string password, string role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
            return;

        var user = new AppUser
        {
            UserName = username,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Nie udało się utworzyć użytkownika {email}: {FormatErrors(createResult)}");
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Nie udało się przypisać roli {role} użytkownikowi {email}: {FormatErrors(roleResult)}");
        }
    }

    private static async Task SeedProblemsAsync(AppDbContext context)
    {
        var math = await EnsureContestAsync(context,
            "Konkurs matematyczny", "Zadania z arytmetyki, geometrii i analizy.");
        var cs = await EnsureContestAsync(context,
            "Konkurs informatyczny", "Zadania z algorytmów i struktur danych.");

        context.Problems.AddRange(
            NewProblem(math, "Ile wynosi 7 · 8?",
                ("54", false), ("56", true), ("58", false), ("64", false)),

            NewProblem(math, "Ile wynosi suma miar kątów wewnętrznych trójkąta?",
                ("90°", false), ("180°", true), ("270°", false), ("360°", false)),

            NewProblem(math, "Jaka jest pochodna funkcji f(x) = x²?",
                ("x", false), ("2x", true), ("x²", false), ("2", false)),
            
            NewProblem(math, "Sześć szklanek stoi na stole dnem do dołu. W każdym ruchu odwracamy dokładnie cztery szklanki. Co najmniej ile ruchów potrzeba, by wszystkie szklanki stały dnem do góry?",
                ("2", false), ("3", true), ("4", false), ("5", false)),

            NewProblem(math, "Jan ma białe i czarne drewniane klocki w kształcie sześcianu o krawędzi 1 cm. Używając 27 spośród tych klocków, chce zbudować taki sześcian o krawędzi 3 cm, by połowa jego powierzchni była biała, a połowa czarna. Co najmniej ilu czarnych klocków musi użyć?",
                ("14", false), ("13", false), ("12", false), ("Innej liczby klocków", true)),

            NewProblem(math, "Elżbieta ma pewną liczbę symetrycznych dwunastościennych kostek. Ściany każdej kostki ponumerowane są liczbami od 1 do 12. Przy jednoczesnym rzucie wszystkimi kostkami prawdopodobieństwo wyrzucenia dokładnie jednej 12 jest takie samo jak prawdopodobieństwo tego, że liczba 12 nie wypadnie ani razu. Ile kostek ma Elżbieta? ",
                ("11", true), ("10", false), ("8", false), ("9", false)),

            NewProblem(math, "Ile jest dodatnich liczb naturalnych n, które mają dokładnie trzy dzielniki dodatnie równe odpowiednio 1, 2 i n?",
                ("0", false), ("2", false), ("1", true), ("3", false)),

            NewProblem(math, "Na ścianie szkolnego korytarza wiszą w jednym rzędzie 23 fotografie, z których każda przedstawia albo kangura, albo bobra. Każda fotografia sąsiaduje z fotografią kangura. Co najwyżej ile fotografii bobra wisi w tym rzędzie?",
                ("7", false), ("11", true), ("8", false), ("10", false)),

            NewProblem(math, "Renata ma 20 kart z liczbą 22 na każdej z nich i 22 karty z liczbą 20. Ile wynosi suma wszystkich cyfr zapisanych na tych kartach? ",
                ("120", false), ("124", true), ("128", false), ("132", false)),

            NewProblem(math, "Suma wszystkich rozwiązań równania (x² - 4)(x² - 9) = 0 jest równa",
                ("-13", false), ("0", true), ("5", false), ("13", false)),

            NewProblem(math, "Rozwiąż nierówność x(3x - 2) < 1.",
                ("x ∈ (-1, 1/3)", false), ("x ∈ (-∞, -1/3) ∪ (1, +∞)", false), ("x ∈ (-1/3, 1)", true), ("x ∈ (-1/3, 1/3)", false)),

            NewProblem(math, "Zbiorem wszystkich rozwiązań nierówności (2 - x)/4 > x - 1/2 jest przedział",
                ("(-∞, 4/5)", true), ("(-∞, 2/3)", false), ("(2/3, +∞)", false), ("(4/5, +∞)", false)),

            NewProblem(math, "Średnia arytmetyczna wszystkich rozwiązań równania (2x + 2)(3x - 6)(5x + 15) = 0 jest równa",
                ("-2/3", true), ("-1/3", false), ("0", false), ("1/3", false)),

            NewProblem(math, "Funkcja liniowa f jest określona wzorem f(x) = (10 - 2k)x + k/5, gdzie k jest liczbą rzeczywistą. Funkcja f jest malejąca. Liczba k należy do przedziału",
                ("(-∞, -5)", false), ("(-5, 5)", false), ("(-1/5, 1/5)", false), ("(5, +∞)", true)),
            
            NewProblem(math, "Liczba (√32 - √2)² jest równa",
                ("16", false), ("18", true), ("30", false), ("34", false)),

            NewProblem(math, "Liczba log₃ 108 - 2 log₃ 2 jest równa",
                ("3", true), ("9", false), ("log₃ 104", false), ("2 log₃ 54", false)),

            NewProblem(math, "Dla każdej liczby rzeczywistej x wartość wyrażenia (3x + 2)² - (2x - 3)² jest równa wartości wyrażenia",
                ("5x² - 5", false), ("5x² + 13", false), ("5x² + 24x - 5", true), ("5x² + 24x - 13", false)),

            NewProblem(math, "Równanie 2x(x + 3)(x² + 25) = 0 w zbiorze liczb rzeczywistych ma dokładnie",
                ("dwa rozwiązania: -3 oraz 0", true), ("dwa rozwiązania: -3 oraz 2", false), ("trzy rozwiązania: -5, -3 oraz 0", false), ("cztery rozwiązania: -5, -3, 0 oraz 5", false)),

            NewProblem(math, "Liczba log₉ 27 + log₉ 3 jest równa",
                ("81", false), ("9", false), ("4", false), ("2", true)),

            NewProblem(math, "Dla każdej liczby rzeczywistej a wyrażenie (2a - 3)² - (2a + 3)² jest równe",
                ("-24a", true), ("0", false), ("18", false), ("16a² - 24a", false)),

            NewProblem(math, "Jednym z rozwiązań równania √3(x² - 2)(x + 3) = 0 jest liczba",
                ("3", false), ("2", false), ("√3", false), ("√2", true)),

            NewProblem(math, "Liczba (√5 + 2√3)² jest równa",
                ("11", false), ("17", false), ("17 + 4√15", true), ("15 + 2√15", false)),

            NewProblem(math, "Najmniejszą liczbą całkowitą spełniającą nierówność 5(4 - x)/2 < x jest liczba",
                ("1", false), ("2", false), ("3", true), ("4", false)),

            NewProblem(math, "W zestawie 250 liczb występują jedynie liczby 4 i 2. Liczba 4 występuje 128 razy, a liczba 2 występuje 122 razy. Przyjęto przybliżenie średniej arytmetycznej zestawu tych wszystkich liczb do liczby 3. Błąd bezwzględny tego przybliżenia jest równy",
                ("0,024", true), ("0,24", false), ("0,0024", false), ("0,00024", false)),

            NewProblem(math, "Na początku miesiąca komputer kosztował 3 500 zł. W drugiej dekadzie tego miesiąca cenę komputera obniżono o 10%, a w trzeciej dekadzie cena tego komputera została jeszcze raz obniżona, tym razem o 15%. Innych zmian ceny tego komputera w tym miesiącu już nie było. Cena komputera na koniec miesiąca była równa",
                ("3 272,50 zł", false), ("2 625 zł", false), ("2 677,50 zł", true), ("2 800 zł", false)),

            NewProblem(math, "Funkcje liniowe f i g określone wzorami f(x) = -4x + 12 i g(x) = -2x + k + 3 mają wspólne miejsce zerowe. Stąd wynika, że",
                ("k = -6", false), ("k = -3", false), ("k = 3", true), ("k = 6", false)),

            NewProblem(math, "Zbiorem wartości funkcji kwadratowej f określonej wzorem f(x) = -(x + 9)² + m jest przedział (-∞, -5⟩. Wtedy",
                ("m = 5", false), ("m = -5", true), ("m = -9", false), ("m = 9", false)),

            NewProblem(math, "Osią symetrii wykresu funkcji kwadratowej f określonej wzorem f(x) = 1/3 x² + 4x + 7 jest prosta o równaniu",
                ("x = -6", true), ("y = -6", false), ("x = -2", false), ("y = -2", false)),

            NewProblem(cs, "Która struktura danych działa według zasady FIFO?",
                ("Stos", false), ("Kolejka", true), ("Drzewo BST", false), ("Zbiór", false)),

            NewProblem(cs, "Jaka jest złożoność wyszukiwania binarnego w posortowanej tablicy?",
                ("O(n)", false), ("O(n log n)", false), ("O(log n)", true), ("O(1)", false))

            
        );

        await context.SaveChangesAsync();
    }

    private static async Task<Contest> EnsureContestAsync(AppDbContext context, string name, string description)
    {
        var contest = await context.Contests
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.Name == name);

        if (contest is not null)
            return contest;

        contest = new Contest { Name = name, Description = description };
        context.Contests.Add(contest);
        return contest;
    }

    private static Problem NewProblem(
        Contest contest, string content, params (string Content, bool IsCorrect)[] answers) => new()
    {
        Content = content,
        ContestId = contest.Id,
        Answers = answers
            .Select(a => new Answer { Content = a.Content, IsCorrect = a.IsCorrect })
            .ToList()
    };

    private static string FormatErrors(IdentityResult result) =>
        string.Join(", ", result.Errors.Select(e => e.Description));    
}
