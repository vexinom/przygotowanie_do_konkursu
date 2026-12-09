import type { ReactNode } from "react";

interface MessageCardProps {
    children: ReactNode;
}

export default function MessageCard({ children }: MessageCardProps) {
    return (
        <div className="mx-auto my-8 w-full max-w-xl rounded-2xl bg-nav px-8 py-10 text-center text-white">
            {children}
        </div>
    );
}
