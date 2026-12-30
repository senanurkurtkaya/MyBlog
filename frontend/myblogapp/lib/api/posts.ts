import { apiGet } from "./client";
import type { PostListResult, PostDetail } from "../types/post";

export function getPosts(
    page: number = 1,
    pageSize: number = 9,
    categorySlug?: string,
    search?: string

): Promise<PostListResult> {

    const params = new URLSearchParams();
    params.set("page", page.toString());
    params.set("pageSize", pageSize.toString());
    if (categorySlug) {
        params.set("category", categorySlug);
    }
    if (search) {
        params.set("q", search);
    }
    return apiGet<PostListResult>(
        `/api/posts?${params.toString()}`);
}

export function getPostBySlug(slug: string): Promise<PostDetail> {
    return apiGet<PostDetail>(`/api/posts/${encodeURIComponent(slug)}`);
}

