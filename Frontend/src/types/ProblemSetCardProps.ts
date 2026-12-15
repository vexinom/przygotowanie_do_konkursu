import type { ProblemSet } from "./ProblemSet";

interface ProblemSetCardProps {
  problemSet: ProblemSet 
  image: string;
  onClick?: () => void;
};

export type { ProblemSetCardProps }