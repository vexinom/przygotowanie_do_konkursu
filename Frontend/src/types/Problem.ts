import type { Answer } from "./Answer"

interface Problem {
    id: string,
    content: string,
    answers: [Answer],
    problemSetIds: string[]
}

export type { Problem }