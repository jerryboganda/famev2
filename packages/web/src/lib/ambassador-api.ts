import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export type ReferralCodeStatus = "Active" | "Disabled" | "Expired";
export type ConversionStatus = "Pending" | "Qualified" | "Paid" | "Rejected";
export type CommissionStatus = "Pending" | "Approved" | "Paid" | "Cancelled";

export interface ReferralCode {
  id: string;
  code: string;
  ambassadorUserId: string;
  commissionPercentage: number;
  discountPercentage: number;
  status: ReferralCodeStatus;
  expiresAt: string | null;
  totalClicks: number;
  totalConversions: number;
  createdAt: string;
}

export interface ReferralConversion {
  id: string;
  referralCodeId: string;
  referredUserId: string;
  orderAmount: number;
  status: ConversionStatus;
  createdAt: string;
}

export interface Commission {
  id: string;
  ambassadorUserId: string;
  referralConversionId: string;
  amount: number;
  currency: string;
  status: CommissionStatus;
  paidAt: string | null;
  paymentReference: string | null;
  createdAt: string;
}

export interface CreateReferralCodeRequest {
  code: string;
  commissionPercentage: number;
  discountPercentage: number;
  expiresAt?: string | null;
}

export interface MessageResponse {
  message: string;
}

// ─── API ────────────────────────────────────────────────────

export const ambassadorApi = {
  // ── Referral Codes ──
  listMyCodes: () =>
    apiClient.get<ReferralCode[]>("/api/ambassador/referral-codes/mine"),

  listAllCodes: () =>
    apiClient.get<ReferralCode[]>("/api/ambassador/referral-codes"),

  getCode: (id: string) =>
    apiClient.get<ReferralCode>(`/api/ambassador/referral-codes/${id}`),

  createCode: (data: CreateReferralCodeRequest) =>
    apiClient.post<ReferralCode>("/api/ambassador/referral-codes", data),

  activateCode: (id: string) =>
    apiClient.post<MessageResponse>(`/api/ambassador/referral-codes/${id}/activate`),

  disableCode: (id: string) =>
    apiClient.post<MessageResponse>(`/api/ambassador/referral-codes/${id}/disable`),

  // ── Conversions ──
  listConversions: () =>
    apiClient.get<ReferralConversion[]>("/api/ambassador/conversions"),

  getConversion: (id: string) =>
    apiClient.get<ReferralConversion>(`/api/ambassador/conversions/${id}`),

  // ── Commissions ──
  listMyCommissions: () =>
    apiClient.get<Commission[]>("/api/ambassador/commissions/mine"),

  listAllCommissions: () =>
    apiClient.get<Commission[]>("/api/ambassador/commissions"),

  getCommission: (id: string) =>
    apiClient.get<Commission>(`/api/ambassador/commissions/${id}`),
};
