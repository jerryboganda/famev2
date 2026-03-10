import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { ambassadorApi } from "@/lib/ambassador-api";
import type {
  ReferralCode,
  ReferralConversion,
  Commission,
  CreateReferralCodeRequest,
} from "@/lib/ambassador-api";

// ─── Query Keys ─────────────────────────────────────────────

export const ambassadorKeys = {
  all: ["ambassador"] as const,
  myCodes: () => [...ambassadorKeys.all, "my-codes"] as const,
  allCodes: () => [...ambassadorKeys.all, "all-codes"] as const,
  code: (id: string) => [...ambassadorKeys.all, "code", id] as const,
  conversions: () => [...ambassadorKeys.all, "conversions"] as const,
  myCommissions: () => [...ambassadorKeys.all, "my-commissions"] as const,
  allCommissions: () => [...ambassadorKeys.all, "all-commissions"] as const,
};

// ─── Hooks ──────────────────────────────────────────────────

export function useMyReferralCodes() {
  return useQuery<ReferralCode[]>({
    queryKey: ambassadorKeys.myCodes(),
    queryFn: () => ambassadorApi.listMyCodes(),
  });
}

export function useAllReferralCodes() {
  return useQuery<ReferralCode[]>({
    queryKey: ambassadorKeys.allCodes(),
    queryFn: () => ambassadorApi.listAllCodes(),
  });
}

export function useConversions() {
  return useQuery<ReferralConversion[]>({
    queryKey: ambassadorKeys.conversions(),
    queryFn: () => ambassadorApi.listConversions(),
  });
}

export function useMyCommissions() {
  return useQuery<Commission[]>({
    queryKey: ambassadorKeys.myCommissions(),
    queryFn: () => ambassadorApi.listMyCommissions(),
  });
}

export function useCreateReferralCode() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateReferralCodeRequest) =>
      ambassadorApi.createCode(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.myCodes() });
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.allCodes() });
    },
  });
}

export function useActivateCode() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => ambassadorApi.activateCode(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.myCodes() });
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.allCodes() });
    },
  });
}

export function useDisableCode() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => ambassadorApi.disableCode(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.myCodes() });
      queryClient.invalidateQueries({ queryKey: ambassadorKeys.allCodes() });
    },
  });
}
