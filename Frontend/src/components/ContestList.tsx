import { useContest } from "../hooks/useContest";
import { ContestCard } from "./ContestCard";
import logo from "../assets/logo.png"
import "./ContestScroll.css"
import { useNavigate } from "react-router";

export function ContestList() {
  const navigate = useNavigate()
  const query = useContest()

  return (
    <div className="h-full overflow-y-auto p-4 custom-scrollbar">
      <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
        {query.data?.map((contest) => (
          <ContestCard
            key={contest.id}
            contest={contest}
            image={logo}
            onClick={() => navigate(contest.id)}
          />
        ))}
      </div>
    </div>
  );
}
