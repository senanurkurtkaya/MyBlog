import { getPosts } from "../../lib/api/posts"
import PostCard from "@/components/PostCard";
import Link from "next/link";
import { getCategories } from "../../lib/api/categories";
import EmptyState from "@/components/EmptyState";

export default async function YazilarPage(props: PageProps<"/yazilar">) {
    const searchParams = await props.searchParams;
    let category: string | undefined = undefined;
    if (typeof searchParams.category === "string") {
        category = searchParams.category

    }
    let search: string | undefined = undefined;
    if (typeof searchParams.q === "string") {
        search = searchParams.q
    }
    const rawPage = Number(searchParams.page ?? "1");
    let page = 1;
    if (Number.isInteger(rawPage) && rawPage > 0) {
        page = rawPage;
    }
    const result = await getPosts(page, 9, category, search);
    const categories = await getCategories();
    const totalPages = Math.ceil(result.totalCount / result.pageSize);
    const hasPosts = result.items.length > 0;

    function buildPageUrl(targetPage: number): string {

        const params = new URLSearchParams();
        params.set("page", targetPage.toString());
        if (category) {
            params.set("category", category);
        }
        if (search) {
            params.set("q", search)
        }
        return `/yazilar?${params.toString()}`;
    }

    function buildCategoryUrl(targetCategory?: string): string {
        const params = new URLSearchParams()
        if (targetCategory) {
            params.set("category", targetCategory);
        }
        if (search) {
            params.set("q", search)
        }
        return `/yazilar?${params.toString()}`;
    }

    return (<main className="max-w-6xl mx-auto px-6 py-10">
        <h1
            className="text-4xl  font-bold text-primary mb-8">Yazılar ({result.totalCount})
        </h1>

        <form className="flex gap-2 mb-6" action={"/yazilar"} method="GET">
            <input className="flex-1 min-w-0 border rounded-lg px-4 py-2" type="text" name="q" placeholder="Yazılarda ara..." defaultValue={search} />
            {category && <input type="hidden" name="category" value={category} />}
            <button className="bg-primary text-white rounded-lg px-6 py-2 hover:opacity-90 " type="submit">Ara</button>

        </form>

        <div className="flex flex-wrap gap-2 mb-6">
            <Link
                className={`rounded-full px-4 py-2 text-sm ${!category
                    ? "bg-primary text-white"
                    : "bg-primary-soft text-primary"
                    }`}
                href={buildCategoryUrl()}
            >
                Tümü
            </Link>
            {
                categories.map(cat => <Link className={`rounded-full px-4 py-2 text-sm ${category === cat.slug
                    ? "bg-primary text-white"
                    : "bg-primary-soft text-primary"
                    }`} key={cat.id} href={buildCategoryUrl(cat.slug)}>{cat.name}</Link>)
            }

        </div>
        <ul className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 ">
            {
                result.items.map(post =>
                    <PostCard key={post.id} post={post} />
                )
            }
        </ul>
        {!hasPosts && <EmptyState />}

        { totalPages > 1 && <div className="flex justify-center gap-4 mt-8">
            {page > 1 && (
                <Link href={buildPageUrl(page - 1)}>← Önceki
                </Link>
            )}
            <span>{page}/{totalPages}</span>
            {page < totalPages && (
                <Link href={buildPageUrl(page + 1)}>Sonraki →
                </Link>
            )}
        </div>}
    </main>);
};