import { useContest } from "../hooks/useContest"

import { ContestList } from "../components/ContestList";
import SearchBar from "../components/SearchBar";

export default function ContestsPage() {
    const { isError, error, data, isLoading } = useContest();

    if (isLoading) return (<h1>Loading in progress.</h1>)
    if (isError) return (<h1>Unexpected error ocurred. Error: {error.message}</h1>)
    if (!data) return (<h1>Nothing was found.</h1>)

    return (
        <>
            <div>
                <h1 className="text-center text-white text-xl font-semibold">My classes</h1>
                <SearchBar 
                    onSearch={(value: string) => {
                        console.log(value)
                    }}
                    onSortChange={(value: string) => {
                        console.log(value)
                    }}
                />
            </div>
            <div className="">
                <ContestList />
            </div>
        </>
    )
}