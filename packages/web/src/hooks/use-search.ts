import { useQuery } from "@tanstack/react-query";
import { searchApi, type UnifiedSearchResponse } from "@/lib/search-api";

/**
 * Debounced unified search hook. Only fires when query is >= 2 chars.
 */
export function useSearch(query: string, enabled = true) {
  return useQuery<UnifiedSearchResponse>({
    queryKey: ["search", query],
    queryFn: () => searchApi.search(query, { type: "all", limit: 8 }),
    enabled: enabled && query.length >= 2,
    staleTime: 30_000,
    placeholderData: (prev) => prev,
  });
}
