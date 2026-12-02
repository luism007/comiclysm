import { baseApi } from "../../services/baseApi";
import type { StoreResponse } from "./types";

export const storesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getStores: builder.query<StoreResponse[], void>({
      query: () => "/stores",
      providesTags: ["Stores"],
    }),
    getStoreById: builder.query<StoreResponse, number>({
      query: (storeId) => `/stores/${storeId}`,
    }),
    getStoreBySlug: builder.query<StoreResponse, string>({
      query: (slug) => `/stores/by-slug/${encodeURIComponent(slug)}`,
    }),
  }),
});

export const {
  useGetStoresQuery,
  useGetStoreByIdQuery,
  useGetStoreBySlugQuery,
} = storesApi;
