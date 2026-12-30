import { getPostBySlug } from "@/lib/api/posts";
import MarkdownContent from "@/components/MarkdownContent";
import Image from "next/image";
import Link from "next/link";
import { notFound } from "next/navigation";
import { ApiError } from "@/lib/api/client";


export default async function PostDetailPage(props: PageProps<"/yazilar/[slug]">) {

    const params = await props.params;
    let post;
    try {
        post = await getPostBySlug(params.slug);
    } catch (error) {
        if (error instanceof ApiError && error.status === 404) {
            notFound();
        }
        throw error;
    }
    const publishedAt = post.publishedAtUtc;
    return (
        <main className=" max-w-4xl mx-auto px-6 py-10">
            <Link className="inline-block text-sm text-primary mb-6 hover:underline" href={"/yazilar"}> ← Tüm yazılar</Link>
            <div className="flex flex-wrap gap-2 mb-4">
                {post.categories.map(category =>
                    <span style={{ color: category.color ?? "var(--color-primary)" }} className="rounded-full px-3 py-1 text-sm font-medium bg-primary-soft " key={category.id}>{category.name}
                    </span>
                )}
            </div>
            <h1 className="text-4xl font-bold text-foreground mb-4" >{post.title}
            </h1>
            <p className="text-sm text-muted mb-6">{publishedAt && (<span>{new Date(publishedAt).toLocaleDateString("tr-TR", { day: "numeric", month: "long", year: "numeric" })} · </span>)}{post.readingTimeMinutes} dk okuma</p>
            {post.coverImage && (
                <Image
                    src={post.coverImage.url}
                    alt={post.coverImage.altText ?? ""}
                    width={post.coverImage.width}
                    height={post.coverImage.height}
                    className="w-full h-auto rounded-xl mb-8"

                >
                </Image>)}
            {post.summary &&
                <p className="text-lg text-muted leading-relaxed mb-8">{post.summary}</p>}

            <MarkdownContent content={post.contentMarkdown}
                media={post.media} />
        </main>);
}