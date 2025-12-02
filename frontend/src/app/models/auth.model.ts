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

export interface LoginResponse {
  token: string;
}

export interface TokenPayload {
  sub: string;
  username: string;
  role: string;
  exp: number;
}

