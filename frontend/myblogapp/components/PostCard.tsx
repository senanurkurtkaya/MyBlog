import type { PostListItem } from "@/lib/types/post";
import Image from "next/image";
import Link from "next/link";

export interface PostCardProps {
    post: PostListItem;
}
export default function PostCard(props: PostCardProps) {
    const post = props.post;
    return (
        <li className=" flex flex-col bg-card border border-border rounded-2xl p-5" key={post.id}>
            {post.coverImage && (<Image className="w-full aspect-video object-cover rounded-xl mb-4" src={post.coverImage.url} alt={post.coverImage.altText ?? ""} width={post.coverImage.width} height={post.coverImage.height}></Image>)}
            <div className="flex flex-wrap gap-2 mb-3">{post.categories.map(category =>
                <span style={{ color: category.color ?? "var(--color-primary)" }} className="rounded-full px-3 py-1 text-xs font-medium bg-primary-soft" key={category.id}>{category.name}
                </span>)}

            </div>
            <h2 className="text-xl font-bold text-foreground mb-3">
                <Link className="hover:text-primary transition-colors" href={'/yazilar/' + post.slug}> {post.title}
                </Link>
            </h2>
            {post.summary && <p className="text-sm text-muted leading-relaxed mb-4">{post.summary}</p>}

            <p className=" mt-auto text-sm text-muted">{post.readingTimeMinutes}  dk okuma</p>
        </li>
    );

}
