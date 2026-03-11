import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
  certificateApi,
  type CertificateTemplate,
  type CreateTemplateRequest,
  type UpdateTemplateRequest,
} from "@/lib/certificate-api";

const keys = {
  templates: ["admin-templates"] as const,
};

export function useAdminTemplates() {
  return useQuery<CertificateTemplate[]>({
    queryKey: keys.templates,
    queryFn: () => certificateApi.listTemplates(true),
  });
}

export function useCreateTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateTemplateRequest) =>
      certificateApi.createTemplate(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.templates }),
  });
}

export function useUpdateTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateTemplateRequest }) =>
      certificateApi.updateTemplate(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.templates }),
  });
}

export function useActivateTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => certificateApi.activateTemplate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.templates }),
  });
}

export function useDeactivateTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => certificateApi.deactivateTemplate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.templates }),
  });
}

export function useDeleteTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => certificateApi.deleteTemplate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.templates }),
  });
}
