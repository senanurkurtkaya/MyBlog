import { apiGet } from "./client";
import type { Category } from "../types/category";

export function getCategories(): Promise<Category[]> {
    return apiGet<Category[]>("/api/categories");
}