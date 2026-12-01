import { useQuery } from "@tanstack/react-query";
import { ConfirmEmailService } from "../services/ConfirmEmailService";
import { useSearchParams } from "react-router";

export function useConfirmEmail() {
  const [searchParams] = useSearchParams()

  const email = searchParams.get("email")
  const token = searchParams.get("token")

  const query = useQuery({
      queryKey: ["confirmEmail", email],
      queryFn: async () => {
        if (!email || !token) {
          throw new Error("Missing email or token.")
        }
        return await ConfirmEmailService.confirmEmail({email, token})
      },
      retry: false
  })

  return {
    query,
    isLoading: query.isLoading,
    isSuccess: query.isSuccess,
    isError: query.isError,
    error: query.error,
    data: query.data
  };
}