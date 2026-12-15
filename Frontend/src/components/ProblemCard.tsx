import { useCallback, useEffect, useRef, useState } from "react";
import type { Answer } from "../types/Answer";
import type { Problem } from "../types/Problem";
import type { SolutionResult } from "../types/SolutionResult";

interface ProblemCardProps {
    problem: Problem;
    breadcrumb: string;
    selectedAnswerId: string | undefined;
    result: SolutionResult | undefined;
    disabled: boolean;
    onSelect: (answerId: string) => void;
    onScrollUp?: () => void;
    onScrollDown?: () => void;
    alwaysShowArrows?: boolean;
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
    onScrollUp,
    onScrollDown,
    alwaysShowArrows = false,
}: ProblemCardProps) {
    const panelRef = useRef<HTMLDivElement>(null);
    const [canScrollUp, setCanScrollUp] = useState(false);
    const [canScrollDown, setCanScrollDown] = useState(false);

    const updateScrollState = useCallback(() => {
        const el = panelRef.current;
        if (!el) return;
        setCanScrollUp(el.scrollTop > 4);
        setCanScrollDown(el.scrollTop + el.clientHeight < el.scrollHeight - 4);
    }, []);

    useEffect(() => {
        updateScrollState();
        window.addEventListener("resize", updateScrollState);
        return () => window.removeEventListener("resize", updateScrollState);
    }, [problem.id, problem.content, updateScrollState]);

    const handleUp = () => {
        if (onScrollUp) {
            onScrollUp();
            return;
        }
        panelRef.current?.scrollBy({ top: -160, behavior: "smooth" });
    };

    const handleDown = () => {
        if (onScrollDown) {
            onScrollDown();
            return;
        }
        panelRef.current?.scrollBy({ top: 160, behavior: "smooth" });
    };

    const hasExternalUp = onScrollUp !== undefined;
    const hasExternalDown = onScrollDown !== undefined;

    const showTopArrow = hasExternalUp
        ? onScrollUp !== undefined
        : alwaysShowArrows || canScrollUp;

    const showBottomArrow = hasExternalDown
        ? onScrollDown !== undefined
        : alwaysShowArrows || canScrollDown;

    return (
        <section className="relative flex h-full min-h-0 w-full flex-col px-6 pt-8 pb-8 font-mono text-white">
            {showTopArrow && (
                <button
                    type="button"
                    aria-label="Przewiń w górę"
                    onClick={handleUp}
                    className="absolute top-1 left-1/2 z-20 flex h-10 w-10 -translate-x-1/2 items-center justify-center rounded-full border border-white/25 bg-[#1b0b18]/95 text-white shadow-lg transition hover:scale-105 hover:bg-[#7a1a3a]"
                >
                    <svg className="h-5 w-5" fill="none" stroke="currentColor" strokeWidth="2.2" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" d="M5 15l7-7 7 7" />
                    </svg>
                </button>
            )}

            <div className="relative flex min-h-0 flex-1 flex-col">
                <div
                    ref={panelRef}
                    onScroll={updateScrollState}
                    className="relative flex min-h-0 flex-1 flex-col overflow-y-auto rounded-xl border border-white/15 px-6 py-4"
                >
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
            </div>

            <div className="mt-4 grid shrink-0 grid-cols-1 gap-4 sm:grid-cols-2">
                {problem.answers.map((answer: Answer, index: number) => {
                    const isSelected: boolean = answer.id === selectedAnswerId;
                    const isCorrectAnswer: boolean =
                        result?.correctAnswerIds.includes(answer.id) ?? false;
                    const letter: string = String.fromCharCode(65 + index);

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

            {showBottomArrow && (
                <button
                    type="button"
                    aria-label="Przewiń w dół"
                    onClick={handleDown}
                    className="absolute bottom-1 left-1/2 z-20 flex h-10 w-10 -translate-x-1/2 items-center justify-center rounded-full border border-white/25 bg-[#1b0b18]/95 text-white shadow-lg transition hover:scale-105 hover:bg-[#7a1a3a]"
                >
                    <svg className="h-5 w-5" fill="none" stroke="currentColor" strokeWidth="2.2" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" d="M19 9l-7 7-7-7" />
                    </svg>
                </button>
            )}
        </section>
    );
}