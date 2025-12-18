export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  role?: string;
}

// Standard API response wrapper
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  error?: {
    code: string;
    details?: Record<string, string[]>;
  };
  timestamp: string;
}

export interface LoginResponseData {
  token: string;
  role: string;
  username: string;
  userId: string;
}

// For backward compatibility
export interface LoginResponse {
  token: string;
}

export interface TokenPayload {
  sub: string;
  username: string;
  role: string;
  exp: number;
}

