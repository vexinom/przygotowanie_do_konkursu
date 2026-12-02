import { apiPost } from "./api.ts"
import type { EmailConfirmation } from "../types/EmailConfirmation.ts";

export const ConfirmEmailService = {
    confirmEmail: (body: EmailConfirmation | {}) => apiPost<EmailConfirmation>(`/Auth/confirm-email`, body)
};