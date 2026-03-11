import { apiClient } from "./api-client";

// ─── Types ──────────────────────────────────────────────────

export interface CertificateTemplate {
  id: string;
  name: string;
  description: string | null;
  templateHtml: string;
  backgroundImageUrl: string | null;
  isActive: boolean;
  examTrackId: string | null;
  createdAt: string;
}

export interface IssuedCertificate {
  id: string;
  studentId: string;
  studentName: string;
  courseName: string;
  examTrackName: string | null;
  scorePercentage: number | null;
  verificationCode: string;
  status: string;
  isValid: boolean;
  issuedAt: string;
  expiresAt: string | null;
  pdfUrl: string | null;
  templateName: string | null;
}

export interface VerifyCertificateResult {
  isValid: boolean;
  verificationCode: string;
  studentName: string | null;
  courseName: string | null;
  examTrackName: string | null;
  scorePercentage: number | null;
  issuedAt: string | null;
  expiresAt: string | null;
  status: string | null;
  message: string;
}

// ─── Request Types ─────────────────────────────────────────

export interface CreateTemplateRequest {
  name: string;
  templateHtml: string;
  description?: string;
  backgroundImageUrl?: string;
  examTrackId?: string;
}

export interface UpdateTemplateRequest {
  name: string;
  templateHtml: string;
  description?: string;
  backgroundImageUrl?: string;
  examTrackId?: string;
}

// ─── API ────────────────────────────────────────────────────

export const certificateApi = {
  // ── Templates (Admin) ──
  listTemplates: (includeInactive = true) =>
    apiClient.get<CertificateTemplate[]>(
      `/api/certificate-templates?includeInactive=${includeInactive}`
    ),

  getTemplate: (id: string) =>
    apiClient.get<CertificateTemplate>(`/api/certificate-templates/${id}`),

  createTemplate: (data: CreateTemplateRequest) =>
    apiClient.post<CertificateTemplate>("/api/certificate-templates", data),

  updateTemplate: (id: string, data: UpdateTemplateRequest) =>
    apiClient.put<void>(`/api/certificate-templates/${id}`, data),

  activateTemplate: (id: string) =>
    apiClient.post<void>(`/api/certificate-templates/${id}/activate`, {}),

  deactivateTemplate: (id: string) =>
    apiClient.post<void>(`/api/certificate-templates/${id}/deactivate`, {}),

  deleteTemplate: (id: string) =>
    apiClient.delete<void>(`/api/certificate-templates/${id}`),

  // ── Certificates ──
  listCertificates: () =>
    apiClient.get<IssuedCertificate[]>("/api/certificates"),

  getCertificate: (id: string) =>
    apiClient.get<IssuedCertificate>(`/api/certificates/${id}`),

  getMyCertificates: () =>
    apiClient.get<IssuedCertificate[]>("/api/certificates/my"),

  /** Verify a certificate by its verification code (public) */
  verify: (code: string) =>
    apiClient.get<VerifyCertificateResult>(
      `/api/certificates/verify/${code}`
    ),
};
