import type { Answer } from "./Answer"

interface Problem {
    id: string,
    content: string,
    answers: [Answer],
    contestId: string
}

export type { Problem }