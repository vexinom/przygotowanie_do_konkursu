import { useEffect, useRef, useState } from "react";
import ProblemCard from "../components/ProblemCard";
import { useRandomProblem, useSubmitSolution } from "../hooks/useProblem";
import { getErrorMessage } from "../services/api";
import { ProblemService } from "../services/ProblemService";
import type { Problem } from "../types/Problem"; // adjust paths
import type { SolutionResult } from "../types/SolutionResult";

interface FeedItem {
    problem: Problem;
    selectedAnswerId?: string;
    result?: SolutionResult;
}

export default function ScrollProblemSetPage() {
    const { data: firstProblem, isPending, isError, error } = useRandomProblem();
    const submit = useSubmitSolution();
    const [items, setItems] = useState<FeedItem[]>([]);
    const [errorMessage, setErrorMessage] = useState<string>("");
    const feedRef = useRef<HTMLDivElement>(null);

    // Seed the feed with the first problem once it has loaded
    useEffect(() => {
        if (firstProblem === undefined) return;
        setItems((prev: FeedItem[]) =>
            prev.length === 0 ? [{ problem: firstProblem }] : prev
        );
    }, [firstProblem]);

    function updateItem(index: number, patch: Partial<FeedItem>): void {
        setItems((prev: FeedItem[]) =>
            prev.map((item: FeedItem, i: number) =>
                i === index ? { ...item, ...patch } : item
            )
        );
    }

    function scrollBySlide(direction: -1 | 1): void {
        const el = feedRef.current;
        if (!el) return;
        const step = el.clientHeight + 16; // card height + gap-4 (16px)
        el.scrollBy({ top: direction * step, behavior: "smooth" });
    }

    async function handleSelect(index: number, answerId: string): Promise<void> {
        const item: FeedItem | undefined = items[index];
        if (item === undefined || item.selectedAnswerId !== undefined) return;

        setErrorMessage("");
        updateItem(index, { selectedAnswerId: answerId });

        // 1. Save the answer and show whether it was correct
        let result: SolutionResult;
        try {
            // adjust the body to your Solution type
            result = await submit.mutateAsync({
                problemId: item.problem.id,
                selectedAnswerIds: [answerId],
            });
        } catch (e: unknown) {
            updateItem(index, { selectedAnswerId: undefined }); // let the user retry
            setErrorMessage(getErrorMessage(e));
            return;
        }
        updateItem(index, { result });

        // 2. Append the next card below, so the user can scroll to it
        try {
            const next: Problem = await ProblemService.getRandomProblem();
            setItems((prev: FeedItem[]) => [...prev, { problem: next }]);
        } catch (e: unknown) {
            setErrorMessage(getErrorMessage(e));
        }
    }

    if (isPending) {
        return <p className="text-white/70">Ładowanie…</p>;
    }
    if (isError) {
        return <p className="text-rose-300">{getErrorMessage(error)}</p>;
    }
    if (items.length === 0) {
        return null;
    }

    return (
        <main aria-label="Zadania" className="flex h-full min-h-0 flex-col">
            {errorMessage && (
                <p role="alert" className="mb-2 shrink-0 text-sm text-rose-300">
                    {errorMessage}
                </p>
            )}

            {/* TikTok-style feed: one card per screen, snaps on scroll */}
            <div
                ref={feedRef}
                className="flex min-h-0 flex-1 snap-y snap-mandatory flex-col gap-4 overflow-y-auto overscroll-contain [scrollbar-width:none] [&::-webkit-scrollbar]:hidden"
            >
                {items.map((item: FeedItem, index: number) => (
                    <div
                        key={`${index}-${item.problem.id}`}
                        className="h-full shrink-0 snap-start snap-always overflow-hidden rounded-2xl"
                    >
                        <ProblemCard
                            problem={item.problem}
                            // adjust to the fields your Problem type has
                            breadcrumb={item.problem.problemSetIds.join(" › ")}
                            selectedAnswerId={item.selectedAnswerId}
                            result={item.result}
                            disabled={item.selectedAnswerId !== undefined}
                            onSelect={(answerId: string) => void handleSelect(index, answerId)}
                            onScrollUp={index > 0 ? () => scrollBySlide(-1) : undefined}
                            onScrollDown={
                                index < items.length - 1
                                    ? () => scrollBySlide(1)
                                    : undefined
                            }
                        />
                    </div>
                ))}
            </div>
        </main>
    );
}