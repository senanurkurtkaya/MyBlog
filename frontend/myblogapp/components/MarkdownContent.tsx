import ReactMarkdown from "react-markdown";
import remarkGfm from "remark-gfm";
import type { MediaDimensions } from "@/lib/types/post";
import Image from "next/image";

export interface MarkdownContentProps {
    content: string;
    media: Record<string, MediaDimensions>;
}

export default function MarkdownContent(props: MarkdownContentProps) {
    return (
        <div
            className="
                text-foreground leading-relaxed
                [&_p]:mb-4
                [&_h2]:text-2xl [&_h2]:font-bold
                [&_h2]:mt-8 [&_h2]:mb-4
                [&_ul]:list-disc [&_ul]:pl-6 [&_ul]:mb-4
                [&_ol]:list-decimal [&_ol]:pl-6 [&_ol]:mb-4
                [&_a]:text-primary
                [&_a]:underline
                [&_pre]:bg-code-bg
                [&_pre]:text-white
                [&_pre]:p-4
                [&_pre]:rounded-xl
                [&_pre]:overflow-x-auto
                [&_pre]:mb-6
            "
        >
            <ReactMarkdown remarkPlugins={[remarkGfm]}
                components={{
                    img(imageProps) {
                        const src = imageProps.src;
                        if (typeof src !== "string") {

                            return null;
                        }
                        const dimensions = props.media[src];
                        if (!dimensions) {
                            return null;
                        }

                        return (
                            <Image className="
                            max-w-full
                             h-auto 
                            rounnded-xl
                             my-6 " src={src} alt={imageProps.alt ?? ""}
                                width={dimensions.width}
                                height={dimensions.height}></Image>
                        );
                    }
                }}
            >
                {props.content}

            </ReactMarkdown>
        </div>
    );
}