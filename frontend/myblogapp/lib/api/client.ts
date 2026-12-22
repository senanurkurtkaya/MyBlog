
import "server-only";
import type { ProblemDetails } from "../types/api";

const apiBaseUrl = process.env.API_BASE_URL;

if (!apiBaseUrl) {
    throw new Error("API_BASE_URL tanımlı değil. .env.local dosyasını kontrol et.");
}

export async function apiGet<T>(path: string): Promise<T> {
    const response = await fetch(apiBaseUrl + path, {
        cache: "no-store"
    });
    if (!response.ok) {

        let problem: ProblemDetails | null = null;
        try {
            problem = await response.json() as ProblemDetails;
        }
        catch {
            problem = null;
        }

        const message = problem?.detail ?? problem?.title ?? " API isteği başarısız oldu. ";

        throw new Error(message);

    }
    return await response.json() as T;
}