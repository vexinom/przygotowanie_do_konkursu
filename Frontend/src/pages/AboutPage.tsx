interface Role {
  name: string;
  description: string;
}

interface TeamMember {
  name: string;
  role: string;
}

const ROLES: Role[] = [
  {
    name: "Uczeń",
    description:
      "Rozwiązuje zadania w scrollerze, śledzi własne postępy i zdobywa nagrody za naukę.",
  },
  {
    name: "Nauczyciel",
    description:
      "Tworzy klasy i grupy, dodaje zadania, przydziela je uczniom i monitoruje ich postępy.",
  },
  {
    name: "Administrator",
    description:
      "Zarządza materiałami i użytkownikami, w tym blokuje konta w przypadku nadużyć.",
  },
  {
    name: "Moderator",
    description:
      "Dba o porządek w aplikacji w ramach uprawnień nadanych przez administratora.",
  },
];

const TECHNOLOGIES: string[] = [
  ".Net 10 (C#) – aplikacja serwerowa",
  "React – aplikacja webowa",
  "Android 10+ – aplikacja mobilna",
  "PostgreSQL – baza danych",
];

const TEAM: TeamMember[] = [
  { name: "Franciszek Wiatr", role: "Backend, quality assurance, baza danych" },
  { name: "Piotr Suchoń", role: "Frontend" },
  { name: "Martyna Plenzler", role: "Frontend, projekt UX i UI" },
  { name: "Łukasz Woźniak", role: "Backend, baza danych, kontakt z klientem" },
];

export default function AboutPage() {
  return (
    <main className="mr-4 mb-4 flex flex-col gap-4 text-white">
      <section className="rounded-2xl bg-nav px-8 py-12">
        <h1 className="text-4xl font-semibold">O projekcie</h1>
        <p className="mt-4 max-w-3xl text-lg font-normal leading-relaxed text-white/70">
            MathScroll to aplikacja do nauki i przygotowania do konkursów matematycznych, skierowana do uczniów szkół podstawowych i ponadpodstawowych oraz ich nauczycieli. Na start udostępnia 60 zadań, po 20 z każdego z trzech konkursów, a jej architektura pozwala dodawać kolejne zadania, kategorie i rodzaje konkursów bez przebudowy systemu.
        </p>
        <p className="mt-4 max-w-3xl text-lg font-normal leading-relaxed text-white/70">
            Sercem aplikacji jest scroller, czyli interfejs do przewijania i rozwiązywania zadań. Uczeń widzi swoje statystyki i na ich podstawie dopasowuje naukę do słabych i mocnych stron, a system gratyfikacji pomaga utrzymać motywację.
        </p>
      </section>

      <section className="rounded-2xl bg-nav px-8 py-10">
        <h2 className="text-2xl font-semibold">Kto korzysta z aplikacji</h2>
        <div className="mt-6 grid gap-4 md:grid-cols-2">
          {ROLES.map((role: Role) => (
            <div key={role.name}>
              <h3 className="text-lg font-semibold">{role.name}</h3>
              <p className="mt-1 text-base font-normal text-white/70">
                {role.description}
              </p>
            </div>
          ))}
        </div>
      </section>

      <section className="grid gap-4 md:grid-cols-2">
        <div className="rounded-2xl bg-nav px-8 py-10">
          <h2 className="text-2xl font-semibold">Technologie</h2>
          <ul className="mt-4 flex flex-col gap-2 text-base font-normal text-white/70">
            {TECHNOLOGIES.map((tech: string) => (
              <li key={tech}>{tech}</li>
            ))}
          </ul>
          <p className="mt-4 text-sm font-normal text-white/50">
            Aplikacja webowa działa w przeglądarkach Chrome i Firefox, wymaga połączenia z internetem, a interfejs jest dostępny w języku polskim.
          </p>
        </div>

        <div className="rounded-2xl bg-nav px-8 py-10">
          <h2 className="text-2xl font-semibold">Zespół</h2>
          <ul className="mt-4 flex flex-col gap-3">
            {TEAM.map((member: TeamMember) => (
              <li key={member.name}>
                <p className="text-base font-semibold">{member.name}</p>
                <p className="text-sm font-normal text-white/70">
                  {member.role}
                </p>
              </li>
            ))}
          </ul>
          <p className="mt-4 text-sm font-normal text-white/50">
            Pracujemy w metodyce SCRUM.
          </p>
        </div>
      </section>
    </main>
  );
}