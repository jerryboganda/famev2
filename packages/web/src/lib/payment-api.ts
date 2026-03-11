import { apiClient } from "./api-client";

// ——— Types ———————————————————————————————————————————

export type PaymentGateway = "Stripe" | "JazzCash" | "Easypaisa" | "BankTransfer";
export type OrderStatus = "Pending" | "Processing" | "Paid" | "Failed" | "Refunded" | "Cancelled";

export interface PaymentOrder {
  id: string;
  studentId: string;
  planId: string;
  orderNumber: string;
  amountPkr: number;
  amountUsd: number | null;
  currency: string;
  gateway: string;
  status: OrderStatus;
  gatewayTransactionId: string | null;
  couponId: string | null;
  discountAmount: number;
  finalAmount: number;
  paidAt: string | null;
  failureReason: string | null;
  notes: string | null;
  createdAt: string;
}

export interface CouponValidation {
  isValid: boolean;
  code: string | null;
  discountAmount: number;
  finalAmount: number;
  message: string | null;
}

export interface InitiatePaymentResponse {
  redirectUrl?: string;
  gatewayTransactionId?: string;
  instructions?: string;
}

// ——— API Functions ————————————————————————————————————

export const paymentApi = {
  /** Create an order for a subscription plan */
  createOrder: (planId: string, gateway: PaymentGateway, currency = "PKR", couponCode?: string) =>
    apiClient.post<PaymentOrder>("/api/orders", {
      planId,
      gateway,
      currency,
      couponCode,
    }),

  /** Get order details */
  getOrder: (id: string) =>
    apiClient.get<PaymentOrder>(`/api/orders/${id}`),

  /** List my orders */
  listMyOrders: () =>
    apiClient.get<PaymentOrder[]>("/api/orders/my"),

  /** Initiate payment for an order (redirect to gateway) */
  initiatePayment: (orderId: string, returnUrl?: string) =>
    apiClient.post<InitiatePaymentResponse>(`/api/orders/${orderId}/pay`, {
      returnUrl,
    }),

  /** Validate a coupon code */
  validateCoupon: (code: string, originalAmount: number) =>
    apiClient.post<CouponValidation>("/api/coupons/validate", {
      code,
      originalAmount,
    }),
};
