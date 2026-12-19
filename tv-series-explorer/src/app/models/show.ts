
export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  rating: {
    average: number | null;
  } | null;
  runtime: number | null;
  averageRuntime?: number | null;
  status: string;
  image: {
    medium: string;
    original: string;
  } | null;
  summary: string | null;
  premiered: string | null;
  ended?: string | null;
  officialSite: string | null;
  url: string;
  network?: {
    name: string;
  } | null;
  webChannel?: {
    name: string;
  } | null;
}
