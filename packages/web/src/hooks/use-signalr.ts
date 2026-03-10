"use client";

import { useEffect, useRef, useCallback } from "react";
import {
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from "@microsoft/signalr";
import type { HubConnection } from "@microsoft/signalr";
import { useQueryClient } from "@tanstack/react-query";
import { useAuthStore } from "@/lib/auth-store";
import { notificationKeys } from "@/hooks/use-notifications";

const API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000";

/**
 * Manages a persistent SignalR connection for real-time notifications.
 * Automatically connects when authenticated and disconnects on logout.
 * Invalidates React Query notification caches when a push arrives.
 */
export function useSignalRNotifications() {
  const connectionRef = useRef<HubConnection | null>(null);
  const queryClient = useQueryClient();
  const token = useAuthStore((s) => s.accessToken);

  const handleNotification = useCallback(
    (notification: {
      id: string;
      title: string;
      message: string;
      type: string;
      actionUrl: string | null;
      createdAt: string;
    }) => {
      // Invalidate all notification queries so they refetch
      queryClient.invalidateQueries({ queryKey: notificationKeys.all });

      // Show browser notification if permission granted
      if (typeof Notification !== "undefined" && Notification.permission === "granted") {
        new Notification(notification.title, {
          body: notification.message,
          icon: "/favicon.ico",
        });
      }
    },
    [queryClient]
  );

  useEffect(() => {
    if (!token) {
      // No token => disconnect existing connection
      connectionRef.current?.stop();
      connectionRef.current = null;
      return;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/notifications`, {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on("ReceiveNotification", handleNotification);

    connection
      .start()
      .catch((err) =>
        console.error("[SignalR] Failed to connect:", err)
      );

    connectionRef.current = connection;

    return () => {
      connection.off("ReceiveNotification", handleNotification);
      if (connection.state !== HubConnectionState.Disconnected) {
        connection.stop();
      }
    };
  }, [token, handleNotification]);
}
