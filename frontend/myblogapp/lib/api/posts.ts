import { apiGet } from "./client";
import type { PostListResult, PostDetail } from "../types/post";

export function getPosts():Promise<PostListResult> {
    return apiGet<PostListResult>("/api/posts");

}

export function getPostBySlug(slug: string): Promise<PostDetail> {
    return apiGet<PostDetail>(`/api/posts/${encodeURIComponent(slug)}`);
}