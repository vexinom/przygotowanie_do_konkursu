import type { ProblemSetCardProps } from "../types/ProblemSetCardProps";

export function ProblemSetCard({
  problemSet,
  image,
  onClick,
}: ProblemSetCardProps) {
  return (
    <div
      onClick={onClick}
      className="group w-full max-w-sm overflow-hidden
        rounded-2xl bg-[#604e4e] shadow-md
        transition-all duration-200 hover:-translate-y-1
        hover:shadow-xl cursor-pointer"
    >
      {/* Banner */}
      <div className="h-60 w-full overflow-hidden">
        <img
          src={image}
          alt={`${problemSet.name} banner`}
          className="w-full object-cover
            transition-transform duration-300
            group-hover:scale-105"
        />
      </div>

      {/* Content */}
      <div className="min-h-30 px-4 py-4">
        <h2 className="text-2xl font-bold tracking-tight
          text-white">
          {problemSet.name}
        </h2>

        <p className="mt-3 px-2 text-lg leading-relaxed
          text-white/80">
          {problemSet.description}
        </p>
      </div>
    </div>
  );
}
