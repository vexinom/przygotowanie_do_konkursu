import type { Contest } from "./Contest";

interface ContestCardProps {
  contest: Contest 
  image: string;
  onClick?: () => void;
};

export type { ContestCardProps }