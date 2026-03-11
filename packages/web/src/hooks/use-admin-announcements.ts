import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
  announcementApi,
  type Announcement,
  type CreateAnnouncementRequest,
  type UpdateAnnouncementRequest,
} from "@/lib/announcement-api";

const keys = {
  announcements: ["admin-announcements"] as const,
};

export function useAdminAnnouncements() {
  return useQuery<Announcement[]>({
    queryKey: keys.announcements,
    queryFn: () => announcementApi.list(),
  });
}

export function useCreateAnnouncement() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateAnnouncementRequest) =>
      announcementApi.create(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.announcements }),
  });
}

export function useUpdateAnnouncement() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: string;
      data: UpdateAnnouncementRequest;
    }) => announcementApi.update(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.announcements }),
  });
}

export function usePublishAnnouncement() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => announcementApi.publish(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.announcements }),
  });
}

export function useUnpublishAnnouncement() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => announcementApi.unpublish(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.announcements }),
  });
}

export function useDeleteAnnouncement() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => announcementApi.delete(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.announcements }),
  });
}
