import Image from "next/image";
import Link from "next/link";

export default function EmptyState() {
    return (
        <div className="flex flex-col items-center text-center py-16 gap-4">
            <Image loading="eager" src={"/empty-cat.png"} alt="Yazı arayan sevimli kedi" width={240} height={240} />
            <h2 className="text-2xl font-bold text-primary">Miyav... Burada hiçbir yazı yok!
            </h2>
            <p className="text-muted-foreground max-w-md">Minik patilerimiz aradığın yazıyı bulamadı. Başka bir kelime denemeye ne dersin?
            </p>
            <Link className="bg-primary text-white rounded-lg px-6 py-3 hover:opacity-90" href={"/yazilar"}>🐾 Tüm yazılara dön</Link>
        </div>)

}