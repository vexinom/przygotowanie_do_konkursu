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
        var (teacher, student) = await SeedUsersAsync(userManager);
        await SeedProblemsAsync(context);
        await SeedGroupAsync(context, teacher, student);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles = Roles.AllRoles;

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

    private static async Task<(AppUser Teacher, AppUser Student)> SeedUsersAsync(UserManager<AppUser> userManager)
    {
        await EnsureUserAsync(userManager, "admin", "admin@amu.edu.pl", "Admin123!", Roles.Admin);
        var teacher = await EnsureUserAsync(userManager, "nauczyciel", "nauczyciel@amu.edu.pl", "Teacher123!", Roles.Teacher);
        var student = await EnsureUserAsync(userManager, "uczen", "uczen@amu.edu.pl", "Student123!", Roles.Student);
        return (teacher, student);
    }

    private static async Task<AppUser> EnsureUserAsync(
        UserManager<AppUser> userManager, string username,  string email, string password, string role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
            return existingUser;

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

        return user;
    }

    private static async Task SeedGroupAsync(AppDbContext context, AppUser teacher, AppUser student)
    {
        // Po usunięciu grupy nie twórz ponownie materiałów nauczyciela.
        var groupId = Guid.Parse("d4770086-237a-4bf3-b7ae-492ab625529a");
        var practiceId = Guid.Parse("53f7fc65-05e9-4ad9-a780-26388103ab8a");
        if (await context.Groups.AnyAsync(g => g.Id == groupId) ||
            await context.ProblemSets.AnyAsync(s => s.Id == practiceId))
            return;

        var practice = new ProblemSet { Id = practiceId, OwnerId = teacher.Id, Name = "Powtórka z arytmetyki" };
        var shared = await context.Problems.FirstOrDefaultAsync(p =>
            p.OwnerId == null && !p.IsDeleted && p.Content == "Ile wynosi 7 · 8?");
        if (shared is not null)
            practice.Problems.Add(shared);

        var exercise = NewProblem(practice, "Ile wynosi 15% z 200?",
            ("15", false), ("30", true), ("45", false));
        exercise.OwnerId = teacher.Id;
        var loose = NewProblem(null, "Ile wynosi 3⁴?",
            ("12", false), ("64", false), ("81", true));
        loose.OwnerId = teacher.Id;

        context.Problems.AddRange(exercise, loose);
        context.Groups.Add(new Group
        {
            Id = groupId,
            Name = "Koło matematyczne",
            OwnerId = teacher.Id,
            Users = [teacher, student],
            ProblemSets = [practice]
        });

        var homework = await context.ProblemSets.FirstOrDefaultAsync(s =>
            s.OwnerId == null && !s.IsDeleted && s.Name == "Konkurs matematyczny");
        if (homework is not null)
        {
            var now = DateTime.UtcNow;
            context.Assignments.Add(new Assignment
            {
                GroupId = groupId,
                ProblemSetId = homework.Id,
                Title = "Przygotowanie do konkursu matematycznego",
                CreatedAt = now,
                DueDate = now.AddDays(7)
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedProblemsAsync(AppDbContext context)
    {
        var math = await EnsureProblemSetAsync(context,
            "Konkurs matematyczny", "Zadania z arytmetyki, geometrii i analizy.");
        var cs = await EnsureProblemSetAsync(context,
            "Konkurs informatyczny", "Zadania z algorytmów i struktur danych.");

        Problem[] examples =
        [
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
                ("O(n)", false), ("O(n log n)", false), ("O(log n)", true), ("O(1)", false)),

            NewProblem(cs, "Który z formatów zapisu dźwięku jest bezstratny:",
                ("MP3", false), ("OGG", false), ("WAV", true), ("ZIP", false)),

            NewProblem(cs, "Protokół HTTPS oznacza:",
                ("szyfrowane połączenie", true), ("zwiększoną szybkość transferu danych", false), ("optymalizację przesyłu danych dla przeglądarki CHROME", false), ("stronę napisaną w HTML-u w wersji 5", false)),

            NewProblem(cs, "Programem do obróbki plików z grafiką rastrową jest:",
                ("Excel", false), ("InkScape", false), ("Audacity", false), ("GIMP", true)),
            
            NewProblem(cs, "Kolega z innego miasta podał Ci adres swojego nowego serwera z grą: 192.168.13.127. Połączenie z serwerem nie działa. Przyczyną problemów z połączeniem jest:",
                ("atak hakerski", false), ("kolega podał adres dostępny tylko w sieci lokalnej", true), ("zbyt stara wersja gry", false), ("gra jest z wyższej kategorii wiekowej", false)),

            NewProblem(cs, "Który z adresów internetowych jest niepoprawny:",
                ("158.75.1.58.75", true), ("www.kuratorium.bydgoszcz.pl", false), ("158.75.158.75", false), ("google.pl", false)),

            NewProblem(cs, "Liczba 10010011(2) to w zapisie dziesiętnym:",
                ("148(10)", false), ("145(10)", false), ("147(10)", true), ("150(10)", false)),

            NewProblem(cs, "Przez port HDMI można przesyłać:",
                ("wyłącznie sygnał dźwiękowy", false), ("wyłącznie obraz", false), ("dane pomiędzy serwerami WWW", false), ("dźwięk i obraz", true)),

            NewProblem(cs, "Oblicz wynik działania 111101(2) - 100101(2) w systemie dziesiętnym:",
                ("25(10)", false), ("26(10)", false), ("24(10)", true), ("23(10)", false)),

            NewProblem(cs, "Które złącze komputera przeznaczone jest do podłączenia monitora?",
                ("e-SATA", false), ("HDMI", true), ("UBS", false), ("RJ-45", false)),

            NewProblem(cs, "Który z plików o podanej wielkości zajmuje najwięcej miejsca na dysku?",
                ("190 B", false), ("160 MB", false), ("3 GB", true), ("25 kB", false)),

            NewProblem(cs, "Co oznacza symbol # w kodzie Pythona?",
                ("to początek liczby", false), ("to komentarz", true), ("to zmienna", false), ("to stała", false)),

            NewProblem(cs, "Jaki jest rozmiar danych typu int?",
                ("2 bajty", false), ("4 bajty", true), ("8 bajtów", false), ("1 bajt", false)),

            NewProblem(cs, "Jak definiuje się klasę abstrakcyjną w C++?",
                ("poprzez słowo kluczowe abstract przed nazwą klasy", false), ("poprzez posiadanie co najmniej jednej czysto wirtualnej metody (= 0)", true), ("poprzez dziedziczenie po klasie struct", false), ("poprzez deklarację wszystkich pól jako private", false)),

            NewProblem(cs, "Która z poniższych instrukcji pozwala wczytać liczbę wprowadzoną z klawiatury i zapisać ją w zmiennej x typu int?",
                ("input x;", false), ("cin >> x;", true), ("get_integer(&x);", false), ("read(x);", false)),

            NewProblem(cs, "Ile najwięcej tablic zmiennych typu long long int rozmiaru 1000 x 1000 można umieścić w programie, aby jego zużycie pamięci nie przekroczyło 100 MB?",
                ("około dziesięciu", true), ("około miliona", false), ("żadnej", false), ("około tysiąca", false)),

            NewProblem(cs, "Rozważmy funkcję int f(int x) { return x * x; }. Wywołanie f(f(x)) oblicza:",
                ("x^2", false), ("x", false), ("x^3", false), ("x^4", true))
        ];

        var contents = examples.Select(p => p.Content).ToArray();
        var existing = await context.Problems
            .Where(p => p.OwnerId == null && contents.Contains(p.Content))
            .Select(p => p.Content)
            .ToHashSetAsync();
        context.Problems.AddRange(examples.Where(p => !existing.Contains(p.Content)));
        await context.SaveChangesAsync();
    }

    private static async Task<ProblemSet> EnsureProblemSetAsync(AppDbContext context, string name, string description)
    {
        var problemSet = await context.ProblemSets
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.OwnerId == null && c.Name == name);

        if (problemSet is not null)
            return problemSet;

        problemSet = new ProblemSet { Name = name, Description = description };
        context.ProblemSets.Add(problemSet);
        return problemSet;
    }

    private static Problem NewProblem(
        ProblemSet? problemSet, string content, params (string Content, bool IsCorrect)[] answers) => new()
    {
        Content = content,
        ProblemSets = problemSet is null ? [] : [problemSet],
        Answers = answers
            .Select(a => new Answer { Content = a.Content, IsCorrect = a.IsCorrect })
            .ToList()
    };

    private static string FormatErrors(IdentityResult result) =>
        string.Join(", ", result.Errors.Select(e => e.Description));
}
