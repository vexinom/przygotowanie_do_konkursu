import type { Answer } from "../types/Answer";
import type { Problem } from "../types/Problem";
import type { SolutionResult } from "../types/SolutionResult";

interface ProblemCardProps {
    problem: Problem;
    breadcrumb: string; // e.g. "Kangurek 2022 › Żak"
    selectedAnswerId: string | undefined;
    result: SolutionResult | undefined;
    disabled: boolean;
    onSelect: (answerId: string) => void;
}

function answerStyle(
    isSelected: boolean,
    isCorrectAnswer: boolean,
    result: SolutionResult | undefined
): string {
    if (result === undefined) {
        return isSelected
            ? "border-white/80 bg-[#7a1a3a]"
            : "border-transparent bg-[#7a1a3a]";
    }
    if (isCorrectAnswer) return "border-emerald-300 bg-emerald-700";
    if (isSelected) return "border-red-400 bg-[#7a1a3a]";
    return "border-transparent bg-[#7a1a3a] opacity-50";
}

export default function ProblemCard({
    problem,
    breadcrumb,
    selectedAnswerId,
    result,
    disabled,
    onSelect,
}: ProblemCardProps) {
    return (
        <section className="flex h-full min-h-0 w-full flex-col p-6 font-mono text-white">
            {/* Problem panel */}
            <div className="relative flex min-h-0 flex-1 flex-col overflow-y-auto rounded-xl border border-white/15 px-6 py-4">
                <span className="absolute right-4 top-3 text-xs font-normal text-white/40">
                    {breadcrumb}
                </span>

                <h2 className="text-center text-2xl font-bold uppercase tracking-wide">
                    Zadanie
                </h2>

                <p className="mt-4 text-xl font-normal leading-snug">
                    {problem.content}
                </p>
            </div>

            {/* Answers */}
            <div className="mt-4 grid shrink-0 grid-cols-1 gap-4 sm:grid-cols-2">
                {problem.answers.map((answer: Answer, index: number) => {
                    const isSelected: boolean = answer.id === selectedAnswerId;
                    const isCorrectAnswer: boolean =
                        result?.correctAnswerIds.includes(answer.id) ?? false;
                    const letter: string = String.fromCharCode(65 + index); // A, B, C...

                    return (
                        <button
                            key={answer.id}
                            type="button"
                            disabled={disabled}
                            aria-pressed={isSelected}
                            onClick={() => onSelect(answer.id)}
                            className={`rounded-xl border px-4 py-3 text-left text-xl font-bold transition-colors enabled:hover:bg-[#8c2046] ${answerStyle(
                                isSelected,
                                isCorrectAnswer,
                                result
                            )}`}
                        >
                            {letter}. {answer.content}
                            {result !== undefined && isCorrectAnswer && (
                                <span className="sr-only"> (poprawna odpowiedź)</span>
                            )}
                            {result !== undefined && isSelected && !isCorrectAnswer && (
                                <span className="sr-only"> (twoja błędna odpowiedź)</span>
                            )}
                        </button>
                    );
                })}
            </div>
        </section>
    );
}