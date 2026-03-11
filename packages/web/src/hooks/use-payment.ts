import { useQuery, useMutation } from "@tanstack/react-query";
import { paymentApi, type PaymentOrder, type CouponValidation, type PaymentGateway } from "@/lib/payment-api";

export function useMyOrders() {
  return useQuery<PaymentOrder[]>({
    queryKey: ["orders", "my"],
    queryFn: () => paymentApi.listMyOrders(),
  });
}

export function useOrder(id: string) {
  return useQuery<PaymentOrder>({
    queryKey: ["orders", id],
    queryFn: () => paymentApi.getOrder(id),
    enabled: !!id,
  });
}

export function useCreateOrder() {
  return useMutation({
    mutationFn: ({
      planId,
      gateway,
      currency,
      couponCode,
    }: {
      planId: string;
      gateway: PaymentGateway;
      currency?: string;
      couponCode?: string;
    }) => paymentApi.createOrder(planId, gateway, currency, couponCode),
  });
}

export function useInitiatePayment() {
  return useMutation({
    mutationFn: ({ orderId, returnUrl }: { orderId: string; returnUrl?: string }) =>
      paymentApi.initiatePayment(orderId, returnUrl),
  });
}

export function useValidateCoupon() {
  return useMutation<CouponValidation, Error, { code: string; originalAmount: number }>({
    mutationFn: ({ code, originalAmount }) =>
      paymentApi.validateCoupon(code, originalAmount),
  });
}
