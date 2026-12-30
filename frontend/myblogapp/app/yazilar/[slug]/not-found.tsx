import Link from "next/link"
export default function NotFound() {
    return (
        <main className="max-w-4xl mx-auto px-6 py-20 text-center">
            <h1 className=" text-4xl  font-bold text-foreground mb-4">Yazı bulunamadı</h1>
            <p className="text-muted text-lg mb-6">Aradığın yazı kaldırılmış ya da adresi değişmiş olabilir.</p>
            <Link className="inline-block text-sm text-primary font-medium hover:underline" href="/yazilar">Tüm Yazılara dön </Link>
        </main>
    )
}