import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface CertificateTemplate {
  id: string;
  name: string;
  description: string | null;
  examTrackId: string;
  htmlTemplate: string;
  isActive: boolean;
  createdAt: string;
}

export interface IssuedCertificate {
  id: string;
  templateId: string;
  userId: string;
  userName: string;
  userEmail: string;
  verificationCode: string;
  issueDate: string;
  expiryDate: string | null;
  isValid: boolean;
  metadata: string | null;
  createdAt: string;
}

export interface VerifyCertificateResult {
  isValid: boolean;
  certificate: IssuedCertificate | null;
}

// ─── API ────────────────────────────────────────────────────

export const certificateApi = {
  // ── Templates (Admin) ──
  listTemplates: () =>
    apiClient.get<CertificateTemplate[]>("/api/certificates/templates"),

  getTemplate: (id: string) =>
    apiClient.get<CertificateTemplate>(`/api/certificates/templates/${id}`),

  // ── Certificates ──
  listCertificates: () =>
    apiClient.get<IssuedCertificate[]>("/api/certificates"),

  getCertificate: (id: string) =>
    apiClient.get<IssuedCertificate>(`/api/certificates/${id}`),

  getMyCertificates: () =>
    apiClient.get<IssuedCertificate[]>("/api/certificates/mine"),

  /** Verify a certificate by its verification code (public) */
  verify: (code: string) =>
    apiClient.get<VerifyCertificateResult>(`/api/certificates/verify/${code}`),
};
