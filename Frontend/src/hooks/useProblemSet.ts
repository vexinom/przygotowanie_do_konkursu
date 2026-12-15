import { useQuery } from "@tanstack/react-query";
import { ProblemSetService } from "../services/ProblemSetService";

export function useProblemSet() {
    const query = useQuery({
        queryKey: ["ProblemSets"],
        queryFn: () => ProblemSetService.getProblemSet({}),
        retry: 5
    })

    return {
        ...query
    }
}