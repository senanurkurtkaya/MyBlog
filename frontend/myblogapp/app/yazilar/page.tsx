import { getPosts } from "../../lib/api/posts"
import PostCard from "@/components/PostCard";

export default async function YazilarPage() {
    const result = await getPosts();
    return (<main className="max-w-6xl mx-auto px-6 py-10">
        <h1 className="text-4xl  font-bold text-primary mb-8">Yazılar ({result.totalCount})</h1>
        <ul className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 ">
            {
                result.items.map(post =>
                    <PostCard key={post.id} post={post} />
                )
            }
        </ul>
    </main>);
};