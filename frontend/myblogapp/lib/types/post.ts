import type { Category  } from "./category";    

export type PostStatus = 0 | 1;
export interface CoverImage{
    url : string;
    width : number;
    height : number;
    altText : string | null;
}

export interface PostListResult{
    items : PostListItem[];
    totalCount: number ;
    page: number;
    pageSize : number;
}

export interface PostListItem{
    id : string;
    title : string;
    slug : string;
    summary: string | null;
    publishedAtUtc : string | null;
    createdAtUtc :string;
    updatedAtUtc : string | null;
    readingTimeMinutes : number ;
    status :PostStatus;
    coverImage : CoverImage | null;
    categories : Category[];
}

export interface PostDetail extends PostListItem {
     contentMarkdown : string;
     coverImageId : string | null;
     seoTitle : string | null ;
     seoDescription : string | null;
     media : Record<string ,MediaDimensions>;

}

export interface MediaDimensions {
    width: number ;
    height:number ;
}