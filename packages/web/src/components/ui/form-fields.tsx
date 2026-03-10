"use client";

import {
  useForm,
  type FieldValues,
  type UseFormReturn,
  type DefaultValues,
  type Path,
} from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import type { ZodSchema } from "zod";
import type { ReactNode } from "react";

// ── Form Field ─────────────────────────────────────────────

interface FormFieldProps {
  label: string;
  name: string;
  error?: string;
  children: ReactNode;
  description?: string;
}

export function FormField({
  label,
  name,
  error,
  children,
  description,
}: FormFieldProps) {
  return (
    <div className="space-y-1.5">
      <label
        htmlFor={name}
        className="block text-sm font-medium text-gray-700"
      >
        {label}
      </label>
      {children}
      {description && !error && (
        <p className="text-xs text-gray-500">{description}</p>
      )}
      {error && (
        <p className="text-xs text-red-600" role="alert">
          {error}
        </p>
      )}
    </div>
  );
}

// ── Form Input ─────────────────────────────────────────────

interface FormInputProps<T extends FieldValues> {
  form: UseFormReturn<T>;
  name: Path<T>;
  label: string;
  type?: "text" | "email" | "password" | "tel" | "url" | "number";
  placeholder?: string;
  description?: string;
  autoComplete?: string;
  disabled?: boolean;
}

export function FormInput<T extends FieldValues>({
  form,
  name,
  label,
  type = "text",
  placeholder,
  description,
  autoComplete,
  disabled,
}: FormInputProps<T>) {
  const error = form.formState.errors[name]?.message as string | undefined;

  return (
    <FormField label={label} name={name} error={error} description={description}>
      <input
        id={name}
        type={type}
        placeholder={placeholder}
        autoComplete={autoComplete}
        disabled={disabled}
        className={`block w-full rounded-lg border px-3 py-2 text-sm text-gray-900 placeholder:text-gray-400 focus:outline-none focus:ring-2 focus:ring-offset-1 disabled:cursor-not-allowed disabled:bg-gray-50 disabled:text-gray-500 ${
          error
            ? "border-red-300 focus:border-red-500 focus:ring-red-500"
            : "border-gray-300 focus:border-teal-500 focus:ring-teal-500"
        }`}
        {...form.register(name)}
      />
    </FormField>
  );
}

// ── Form Textarea ──────────────────────────────────────────

interface FormTextareaProps<T extends FieldValues> {
  form: UseFormReturn<T>;
  name: Path<T>;
  label: string;
  placeholder?: string;
  rows?: number;
  description?: string;
  disabled?: boolean;
}

export function FormTextarea<T extends FieldValues>({
  form,
  name,
  label,
  placeholder,
  rows = 4,
  description,
  disabled,
}: FormTextareaProps<T>) {
  const error = form.formState.errors[name]?.message as string | undefined;

  return (
    <FormField label={label} name={name} error={error} description={description}>
      <textarea
        id={name}
        placeholder={placeholder}
        rows={rows}
        disabled={disabled}
        className={`block w-full rounded-lg border px-3 py-2 text-sm text-gray-900 placeholder:text-gray-400 focus:outline-none focus:ring-2 focus:ring-offset-1 disabled:cursor-not-allowed disabled:bg-gray-50 ${
          error
            ? "border-red-300 focus:border-red-500 focus:ring-red-500"
            : "border-gray-300 focus:border-teal-500 focus:ring-teal-500"
        }`}
        {...form.register(name)}
      />
    </FormField>
  );
}

// ── Submit Button ──────────────────────────────────────────

interface SubmitButtonProps {
  isSubmitting?: boolean;
  label?: string;
  loadingLabel?: string;
}

export function SubmitButton({
  isSubmitting,
  label = "Save",
  loadingLabel = "Saving...",
}: SubmitButtonProps) {
  return (
    <button
      type="submit"
      disabled={isSubmitting}
      className="inline-flex items-center gap-2 rounded-lg bg-teal-700 px-4 py-2 text-sm font-medium text-white hover:bg-teal-800 focus:outline-none focus:ring-2 focus:ring-teal-500 focus:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
    >
      {isSubmitting && (
        <div className="h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white" />
      )}
      {isSubmitting ? loadingLabel : label}
    </button>
  );
}

// ── Hook: useZodForm ───────────────────────────────────────

export function useZodForm<T extends FieldValues>(
  schema: ZodSchema<T>,
  defaultValues?: DefaultValues<T>,
) {
  return useForm<T>({
    resolver: zodResolver(schema),
    defaultValues,
    mode: "onBlur",
  });
}
