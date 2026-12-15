import type { Answer } from "./Answer"

interface Problem {
    id: string,
    content: string,
    answers: [Answer],
    problemSetId: string
}

export type { Problem }