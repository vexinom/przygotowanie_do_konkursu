import type { InputHTMLAttributes, ReactNode } from "react";

interface IconInputProps extends InputHTMLAttributes<HTMLInputElement>{
    id: string;
    label: string;
    iconName?: ReactNode;
    wrapperClassName?: string;
}

export default function IconInput({
    id, label, iconName, wrapperClassName= "", className= "", ...props
}: IconInputProps)
{
    return(
        <div className={`flex flex-col items-center gap-1.5 ${wrapperClassName}`}>
            <label htmlFor={id} className="w-11/12 sm:w-3/4 text-left text-sm font-bold text-gray-300">
                {label}
            </label>

            <div className="flex h-10 w-11/12 sm:w-3/4 rounded-xl border border-white/40 bg-gradient-to-b from-[#727272]/20 to-[#D8D8D8]/20">

                {iconName && (
                <div className="flex w-11 shrink-0 items-center justify-center border-r border-white/10 bg-[#9b9b9b] rounded-tl-xl rounded-bl-xl">
                    <i className={`${iconName} text-black text-2xl`} aria-hidden="true"></i>
                </div>
                )}

                <input
                    id={id}
                    name={id}
                    {...props}
                    className={`h-full w-full bg-transparent p-4 ${className}`}
                />

            </div>

        </div>
    )
}