import { useMutation, useQueryClient } from "@tanstack/react-query";
import { profileApi, type UpdateProfileDto, type ChangePasswordDto } from "@/lib/profile-api";

export function useUpdateProfile() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: UpdateProfileDto) => profileApi.update(data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["auth", "me"] });
    },
  });
}

export function useChangePassword() {
  return useMutation({
    mutationFn: (data: ChangePasswordDto) => profileApi.changePassword(data),
  });
}

export function useUploadAvatar() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (file: File) => profileApi.uploadAvatar(file),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["auth", "me"] });
    },
  });
}

export function useDeactivateAccount() {
  return useMutation({
    mutationFn: () => profileApi.deactivateAccount(),
  });
}
