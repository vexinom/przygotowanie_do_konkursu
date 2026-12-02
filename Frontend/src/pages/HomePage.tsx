interface Highlight {
  title: string;
  description: string;
}

const HIGHLIGHTS: Highlight[] = [
  {
    title: "Przewijaj zadania",
    description:
      "Zadania z konkursów matematycznych w jednym strumieniu. Przewijasz, rozwiązujesz i idziesz dalej.",
  },
  {
    title: "Poznaj swoje mocne strony",
    description:
      "Statystyki pokazują, co już umiesz, a nad czym warto jeszcze popracować przed konkursem.",
  },
  {
    title: "Zdobywaj nagrody",
    description:
      "System gratyfikacji motywuje do nauki, także wtedy, gdy zadanie nie wyjdzie za pierwszym razem.",
  },
];

export default function HomePage() {
  return (
    <main className="mr-4 mb-4 flex flex-col gap-4 text-white">
      <section className="rounded-2xl bg-nav px-8 py-12">
        <h1 className="text-4xl font-semibold">MathScroll</h1>
        <p className="mt-2 text-2xl text-white/90">
          Przygotuj się do konkursu matematycznego w swoim tempie.
        </p>
        <p className="mt-6 max-w-2xl text-lg font-normal leading-relaxed text-white/70">
          Konkursy matematyczne wymagają regularnej praktyki, a o motywację bywa trudno. MathScroll zamienia naukę w płynne przewijanie zadań konkursowych: uczeń rozwiązuje kolejne zadania, śledzi swoje postępy i dostaje nagrody za wytrwałość, a nauczyciel widzi, jak radzi sobie cała klasa. Wszystko działa w przeglądarce i na telefonie z Androidem.
        </p>
      </section>

      <section className="grid gap-4 md:grid-cols-3">
        {HIGHLIGHTS.map((item: Highlight) => (
          <div key={item.title} className="rounded-2xl bg-nav px-6 py-8">
            <h2 className="text-xl font-semibold">{item.title}</h2>
            <p className="mt-3 text-base font-normal text-white/70">
              {item.description}
            </p>
          </div>
        ))}
      </section>
    </main>
  );
}