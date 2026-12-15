interface ProblemSet {
    id: string
    name: string 
    description: string 
}

interface ProblemSetDto {
    id: string
    name: string
    description: string | null
    ownerId: string | null
    problemIds: string[]
}

export type { ProblemSet, ProblemSetDto }
