import { useProblemSet } from "../hooks/useProblemSet";
import { ProblemSetCard } from "./ProblemSetCard";
import logo from "../assets/logo.png"
import "./ProblemSetScroll.css"
import { useNavigate } from "react-router";

export function ProblemSetList() {
  const navigate = useNavigate()
  const query = useProblemSet()

  return (
    <div className="h-full overflow-y-auto p-4 custom-scrollbar">
      <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
        {query.data?.map((problemSet) => (
          <ProblemSetCard
            key={problemSet.id}
            problemSet={problemSet}
            image={logo}
            onClick={() => navigate(problemSet.id)}
          />
        ))}
      </div>
    </div>
  );
}
