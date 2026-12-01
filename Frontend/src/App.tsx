import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import AppRouter from "./routes/AppRouter"
import { AuthProvider } from "./contexts/AuthContext"

// Create a client
const queryClient = new QueryClient()

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <AppRouter />
      </AuthProvider>
    </QueryClientProvider>
  )
}

