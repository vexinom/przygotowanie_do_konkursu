import { useState } from "react";
import type { ChangeEvent } from "react";

export interface SortOption {
    value: string;
    label: string;
}

export interface SearchBarProps {
    options?: SortOption[];
    sortPlaceholder?: string;
    searchPlaceholder?: string;
    onSortChange?: (value: string) => void;
    onSearch?: (query: string) => void;
    className?: string;
}

const DEFAULT_OPTIONS: SortOption[] = [
    { value: "newest", label: "Najnowsze" },
    { value: "oldest", label: "Najstarsze" },
    { value: "name", label: "Nazwa A–Z" },
];

export default function SearchBar({
    options = DEFAULT_OPTIONS,
    sortPlaceholder = "Sortuj według",
    searchPlaceholder = "Wyszukaj",
    onSortChange,
    onSearch,
    className = "",
}: SearchBarProps) {
    const [sort, setSort] = useState<string>("");
    const [query, setQuery] = useState<string>("");

    const handleSort = (e: ChangeEvent<HTMLSelectElement>): void => {
        setSort(e.target.value);
        onSortChange?.(e.target.value);
    };

    const handleSearch = (e: ChangeEvent<HTMLInputElement>): void => {
        setQuery(e.target.value);
        onSearch?.(e.target.value);
    };

    return (
        <div
        className={`flex w-full items-center gap-7 px-6 py-5 ${className}`}
        >
        {/* Sort select */}
        <div className="relative shrink-0">
            <select
                value={sort}
                onChange={handleSort}
                aria-label={sortPlaceholder}
                className="h-11 cursor-pointer appearance-none rounded-xl border border-white/30 bg-transparent py-0 pl-3.5 pr-11 text-sm font-bold text-white outline-none transition-colors hover:border-white/50 focus-visible:border-white/70 focus-visible:ring-2 focus-visible:ring-white/20"
            >
            <option value="" disabled hidden>
                {sortPlaceholder}
            </option>
            {options.map((o: SortOption) => (
                <option key={o.value} value={o.value} className="bg-[#1a1213] text-white">
                    {o.label}
                </option>
            ))}
            </select>
            <svg
                aria-hidden="true"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="1.5"
                strokeLinecap="round"
                strokeLinejoin="round"
                className="pointer-events-none absolute right-3 top-1/2 h-6 w-6 -translate-y-1/2 text-white"
            >
            <path d="M3 8l9 9 9-9" />
            </svg>
        </div>

        {/* Search input */}
        <input
            type="search"
            value={query}
            onChange={handleSearch}
            placeholder={searchPlaceholder}
            aria-label={searchPlaceholder}
            className="h-11 min-w-0 flex-1 rounded-xl border border-white/25 bg-white/10 px-3.5 text-sm text-white outline-none transition-colors placeholder:text-white/50 hover:border-white/40 focus-visible:border-white/70 focus-visible:ring-2 focus-visible:ring-white/20 [&::-webkit-search-cancel-button]:hidden"
        />
        </div>
    );
}