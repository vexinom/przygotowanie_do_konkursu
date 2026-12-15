import { apiDelete, apiGet, apiPost, apiPut } from "./api.ts"
import type { ProblemSet } from "../types/ProblemSet.ts";

export const ProblemSetService = {
    getProblemSet: ({/* possible pagination information */}) => apiGet<[ProblemSet]>(`/ProblemSet`),
    getProblemSetById: (id: string) => apiGet<ProblemSet>(`/ProblemSet/${id}`),
    deleteProblemSet: (id: string) => apiDelete(`/ProblemSet/${id}`),
    editProblemSet: (id: string, body: ProblemSet | {}) => apiPut<ProblemSet>(`/ProblemSet/${id}`, body),
    postProblemSet: (body: ProblemSet | {}) => apiPost<ProblemSet>(`/ProblemSet`, body)
};