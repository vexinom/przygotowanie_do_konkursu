import { useState, type ChangeEvent, type SubmitEvent } from "react";

interface GroupFormProps {
    onSubmit: (name: string) => void;
    onCancel: () => void;
    isPending: boolean;
    errorMessage?: string;
}

export default function GroupForm({
    onSubmit,
    onCancel,
    isPending,
    errorMessage,
}: GroupFormProps) {
    const [name, setName] = useState<string>("");

    function handleSubmit(e: SubmitEvent<HTMLFormElement>): void {
        e.preventDefault();

        const trimmed: string = name.trim();
        if (trimmed === "") return;

        onSubmit(trimmed);
    }

    return (
        <form
            onSubmit={handleSubmit}
            className="flex flex-col gap-3 rounded-xl border border-white/15 p-4"
        >
            <label htmlFor="group-name" className="text-base font-semibold">
                Nazwa grupy
            </label>
            <input
                id="group-name"
                type="text"
                value={name}
                onChange={(e: ChangeEvent<HTMLInputElement>) => setName(e.target.value)}
                placeholder="np. Klasa 5B"
                required
                className="h-11 rounded-xl border border-white/25 bg-white/10 px-3.5 text-base font-normal text-white outline-none placeholder:text-white/50 hover:border-white/40 focus-visible:border-white/70 focus-visible:ring-2 focus-visible:ring-white/20"
            />

            {errorMessage && (
                <p role="alert" className="text-sm text-rose-300">
                    {errorMessage}
                </p>
            )}

            <div className="flex justify-end gap-2">
                <button
                    type="button"
                    onClick={onCancel}
                    className="h-11 rounded-xl border border-white/20 px-5 text-base font-bold hover:bg-nav-button-hover"
                >
                    Anuluj
                </button>
                <button
                    type="submit"
                    disabled={isPending || name.trim() === ""}
                    className="h-11 rounded-xl border border-white/20 bg-button px-5 text-base font-bold enabled:hover:bg-button-hover disabled:opacity-50"
                >
                    {isPending ? "Tworzenie…" : "Utwórz"}
                </button>
            </div>
        </form>
    );
}
