import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { ProblemService } from "../services/ProblemService";
import type { Solution } from "../types/Solution"; // adjust path
import type { SolutionResult } from "../types/SolutionResult";

export const NEXT_PROBLEM_KEY = ["problems", "next"] as const;

export function useRandomProblem() {
    return useQuery({
        queryKey: NEXT_PROBLEM_KEY,
        queryFn: () => ProblemService.getRandomProblem(),
        retry: 5,
        staleTime: Infinity,
        refetchOnWindowFocus: false,
    });
}

export function useSubmitSolution() {
    return useMutation<SolutionResult, Error, Solution>({
        mutationFn: (body: Solution) => ProblemService.postSolution(body),
    });
}