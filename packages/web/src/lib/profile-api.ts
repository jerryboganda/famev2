import { apiClient } from "./api-client";

export interface UpdateProfileDto {
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  city?: string | null;
  country?: string | null;
  institution?: string | null;
  examTrackPreference?: string | null;
  dateOfBirth?: string | null;
}

export interface ChangePasswordDto {
  currentPassword: string;
  newPassword: string;
}

export interface UserDto {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  avatarUrl: string | null;
  roles: string[];
  isOnboarded: boolean;
}

export interface MessageResponse {
  message: string;
}

export const profileApi = {
  update: (data: UpdateProfileDto) =>
    apiClient.put<UserDto>("/api/profile", data),

  changePassword: (data: ChangePasswordDto) =>
    apiClient.post<MessageResponse>("/api/profile/change-password", data),

  uploadAvatar: async (file: File): Promise<UserDto> => {
    const formData = new FormData();
    formData.append("file", file);
    return apiClient.upload<UserDto>("/api/profile/avatar", formData);
  },

  deactivateAccount: () =>
    apiClient.post<MessageResponse>("/api/profile/deactivate", {}),
};