/**
 * API client configuration for communicating with the FAME v2 backend.
 * Automatically attaches JWT Bearer token and handles refresh.
 */

const API_BASE_URL = (() => {
  const url = process.env.NEXT_PUBLIC_API_URL;
  if (!url) {
    throw new Error(
      "NEXT_PUBLIC_API_URL environment variable is required. " +
      "Set it in .env.local (development) or as an environment variable (production)."
    );
  }
  return url;
})();

/** Default request timeout: 30 seconds */
const REQUEST_TIMEOUT_MS = 30_000;

export interface ApiError {
  type: string;
  title: string;
  status: number;
  message?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

class ApiClient {
  private baseUrl: string;
  private isRefreshing = false;
  private refreshPromise: Promise<boolean> | null = null;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  private getAuthHeaders(): Record<string, string> {
    if (typeof window === "undefined") return {};
    const token = localStorage.getItem("fame_access_token");
    return token ? { Authorization: `Bearer ${token}` } : {};
  }

  /**
   * Attempt to refresh the access token using the stored refresh token.
   * Returns true on success, false on failure (logout occurs on failure).
   */
  private async tryRefreshToken(): Promise<boolean> {
    // Deduplicate concurrent refresh attempts
    if (this.isRefreshing && this.refreshPromise) {
      return this.refreshPromise;
    }

    this.isRefreshing = true;
    this.refreshPromise = (async () => {
      try {
        const accessToken = localStorage.getItem("fame_access_token");
        const refreshToken = localStorage.getItem("fame_refresh_token");
        if (!accessToken || !refreshToken) return false;

        const res = await fetch(`${this.baseUrl}/api/auth/refresh`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ accessToken, refreshToken }),
        });

        if (!res.ok) return false;

        const data = await res.json();
        localStorage.setItem("fame_access_token", data.accessToken);
        localStorage.setItem("fame_refresh_token", data.refreshToken);
        return true;
      } catch {
        return false;
      } finally {
        this.isRefreshing = false;
        this.refreshPromise = null;
      }
    })();

    return this.refreshPromise;
  }

  private async request<T>(
    path: string,
    options: RequestInit = {},
    _isRetry = false
  ): Promise<T> {
    const url = `${this.baseUrl}${path}`;

    const controller = new AbortController();
    const timeout = setTimeout(() => controller.abort(), REQUEST_TIMEOUT_MS);

    try {
      const response = await fetch(url, {
        ...options,
        signal: controller.signal,
        headers: {
          "Content-Type": "application/json",
          ...this.getAuthHeaders(),
          ...options.headers,
        },
      });

      if (!response.ok) {
        // 401 Unauthorized — try refreshing the token once
        if (response.status === 401 && !_isRetry && typeof window !== "undefined") {
          const refreshed = await this.tryRefreshToken();
          if (refreshed) {
            return this.request<T>(path, options, true);
          }
          // Refresh failed — clear tokens and redirect to login
          localStorage.removeItem("fame_access_token");
          localStorage.removeItem("fame_refresh_token");
          document.cookie = "fame_authenticated=; path=/; max-age=0";
          window.location.href = "/login";
        }

        const error: ApiError = await response.json().catch(() => ({
          type: "UnknownError",
          title: "An unexpected error occurred",
          status: response.status,
          message: `Request failed with status ${response.status}`,
        }));
        // Normalize message field
        if (!error.message) {
          error.message = error.detail || error.title;
        }
        throw error;
      }

      // 204 No Content
      if (response.status === 204) {
        return undefined as T;
      }

      return response.json();
    } catch (err) {
      if (err instanceof DOMException && err.name === "AbortError") {
        throw {
          type: "Timeout",
          title: "Request timed out",
          status: 408,
          message: "The request took too long to complete. Please try again.",
        } satisfies ApiError;
      }
      throw err;
    } finally {
      clearTimeout(timeout);
    }
  }

  async get<T>(path: string): Promise<T> {
    return this.request<T>(path, { method: "GET" });
  }

  async post<T>(path: string, body?: unknown): Promise<T> {
    return this.request<T>(path, {
      method: "POST",
      body: body ? JSON.stringify(body) : undefined,
    });
  }

  async put<T>(path: string, body?: unknown): Promise<T> {
    return this.request<T>(path, {
      method: "PUT",
      body: body ? JSON.stringify(body) : undefined,
    });
  }

  async patch<T>(path: string, body?: unknown): Promise<T> {
    return this.request<T>(path, {
      method: "PATCH",
      body: body ? JSON.stringify(body) : undefined,
    });
  }

  async delete<T>(path: string): Promise<T> {
    return this.request<T>(path, { method: "DELETE" });
  }

  async upload<T>(path: string, formData: FormData): Promise<T> {
    const token = typeof window !== "undefined" ? localStorage.getItem("fame_access_token") : null;
    const headers: Record<string, string> = {};
    if (token) headers["Authorization"] = `Bearer ${token}`;

    const res = await fetch(`${this.baseUrl}${path}`, {
      method: "POST",
      headers,
      body: formData,
    });

    if (!res.ok) {
      const text = await res.text().catch(() => "");
      throw new Error(text || `HTTP ${res.status}`);
    }

    return res.json();
  }
}

export const apiClient = new ApiClient(API_BASE_URL);
export { ApiClient };
