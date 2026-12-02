import { apiDelete, apiGet, apiPost, apiPut } from "./api.ts"
import type { Problem } from "../types/Problem.ts";
import type { Solution } from "../types/Solution.ts";
import type { SolutionResult } from "../types/SolutionResult.ts";

export const ProblemService = {
    getRandomProblem: () => apiGet<Problem>(`/solving/next`),
    postSolution: async (body: Solution): Promise<SolutionResult> => {
        const response = await apiPost<Solution>("/solving/answer", body);
        return (await response.json()) as SolutionResult;
    },
    getProblems: ({/* possible pagination information */}) => apiGet<[Problem]>(`/Problem`),
    getProblemById: (id: string) => apiGet<Problem>(`/Problem/${id}`),
    deleteProblem: (id: string) => apiDelete(`/Problem/${id}`),
    editProblem: (id: string, body: Problem | {}) => apiPut<Problem>(`/Problem/${id}`, body),
    postProblem: (body: Problem | {}) => apiPost<Problem>(`/Problem`, body)
};