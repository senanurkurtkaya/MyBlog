export interface ProblemDetails {
    title : string;
    status :number;
    detail? : string | null;
    type? : string | null;
    errors? : Record<string , string[]>; 
}