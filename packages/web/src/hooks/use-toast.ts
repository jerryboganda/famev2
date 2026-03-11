"use client";

import * as React from "react";
import type { ToastVariant } from "@/components/ui/toast";

/* ------------------------------------------------------------------ */
/*  Types                                                              */
/* ------------------------------------------------------------------ */

export interface ToastMessage {
  id: string;
  title?: string;
  description?: string;
  variant?: ToastVariant;
  duration?: number;
  action?: React.ReactNode;
}

type ToastAction =
  | { type: "ADD"; toast: ToastMessage }
  | { type: "DISMISS"; id: string }
  | { type: "REMOVE"; id: string };

/* ------------------------------------------------------------------ */
/*  State                                                              */
/* ------------------------------------------------------------------ */

const TOAST_LIMIT = 5;

interface ToastState {
  toasts: ToastMessage[];
}

function reducer(state: ToastState, action: ToastAction): ToastState {
  switch (action.type) {
    case "ADD":
      return {
        toasts: [action.toast, ...state.toasts].slice(0, TOAST_LIMIT),
      };
    case "DISMISS":
      return {
        toasts: state.toasts.map((t) =>
          t.id === action.id ? { ...t, open: false } : t,
        ),
      };
    case "REMOVE":
      return {
        toasts: state.toasts.filter((t) => t.id !== action.id),
      };
    default:
      return state;
  }
}

/* ------------------------------------------------------------------ */
/*  Global dispatcher (allows calling toast() from anywhere)          */
/* ------------------------------------------------------------------ */

const listeners: Array<(state: ToastState) => void> = [];
let memoryState: ToastState = { toasts: [] };

function dispatch(action: ToastAction) {
  memoryState = reducer(memoryState, action);
  listeners.forEach((fn) => fn(memoryState));
}

let toastCount = 0;

interface ToastOptions {
  title?: string;
  description?: string;
  variant?: ToastVariant;
  duration?: number;
  action?: React.ReactNode;
}

/**
 * Show a toast notification.
 *
 * ```ts
 * toast({ title: "Saved!", variant: "success" });
 * toast({ title: "Error", description: "Something went wrong", variant: "danger" });
 * ```
 */
export function toast(options: ToastOptions) {
  const id = `toast-${++toastCount}`;
  dispatch({
    type: "ADD",
    toast: { id, ...options },
  });
  return id;
}

toast.success = (title: string, description?: string) =>
  toast({ title, description, variant: "success" });

toast.error = (title: string, description?: string) =>
  toast({ title, description, variant: "danger" });

toast.warning = (title: string, description?: string) =>
  toast({ title, description, variant: "warning" });

/* ------------------------------------------------------------------ */
/*  Hook                                                               */
/* ------------------------------------------------------------------ */

export function useToast() {
  const [state, setState] = React.useState<ToastState>(memoryState);

  React.useEffect(() => {
    listeners.push(setState);
    return () => {
      const idx = listeners.indexOf(setState);
      if (idx > -1) listeners.splice(idx, 1);
    };
  }, []);

  return {
    toasts: state.toasts,
    toast,
    dismiss: (id: string) => dispatch({ type: "DISMISS", id }),
    remove: (id: string) => dispatch({ type: "REMOVE", id }),
  };
}
