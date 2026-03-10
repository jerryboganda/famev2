import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { ticketApi, type CreateTicketDto } from "@/lib/ticket-api";

const ticketKeys = {
  all: ["tickets"] as const,
  list: () => [...ticketKeys.all, "list"] as const,
  detail: (id: string) => [...ticketKeys.all, "detail", id] as const,
};

export function useMyTickets() {
  return useQuery({
    queryKey: ticketKeys.list(),
    queryFn: () => ticketApi.listMy(),
  });
}

export function useTicketDetail(id: string) {
  return useQuery({
    queryKey: ticketKeys.detail(id),
    queryFn: () => ticketApi.getById(id),
    enabled: !!id,
    refetchInterval: 15_000, // Poll for new replies every 15s
  });
}

export function useCreateTicket() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateTicketDto) => ticketApi.create(data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ticketKeys.list() });
    },
  });
}

export function useReplyTicket() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: string }) =>
      ticketApi.reply(id, body),
    onSuccess: (_data, variables) => {
      qc.invalidateQueries({ queryKey: ticketKeys.detail(variables.id) });
      qc.invalidateQueries({ queryKey: ticketKeys.list() });
    },
  });
}

export function useReopenTicket() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => ticketApi.reopen(id),
    onSuccess: (_data, id) => {
      qc.invalidateQueries({ queryKey: ticketKeys.detail(id) });
      qc.invalidateQueries({ queryKey: ticketKeys.list() });
    },
  });
}
