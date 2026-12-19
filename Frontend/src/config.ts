import type { Config } from "./types/Config"

export const config: Config = {
    API_URL: import.meta.env.DEV ? "https://localhost:7147/api" : "/api"
}