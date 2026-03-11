import { useQuery } from "@tanstack/react-query";
import { certificateApi } from "@/lib/certificate-api";
import type {
  IssuedCertificate,
  VerifyCertificateResult,
} from "@/lib/certificate-api";

const certKeys = {
  mine: ["my-certificates"] as const,
  verify: (code: string) => ["verify-certificate", code] as const,
};

export function useMyCertificates() {
  return useQuery<IssuedCertificate[]>({
    queryKey: certKeys.mine,
    queryFn: () => certificateApi.getMyCertificates(),
  });
}

export function useVerifyCertificate(code: string) {
  return useQuery<VerifyCertificateResult>({
    queryKey: certKeys.verify(code),
    queryFn: () => certificateApi.verify(code),
    enabled: !!code,
    retry: false,
  });
}
