import api from './axiosInstance'

export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest {
  username: string
  email: string
  firstName: string
  lastName: string
  password: string
  confirmPassword: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresIn: number
  username: string
  role: string
  userId: number
  firstName: string
  lastName: string
  email: string
  refId?: number
  refType?: string
}

export const authApi = {
  login: (data: LoginRequest) =>
    api.post<AuthResponse>('/auth/login', data),

  register: (data: RegisterRequest) =>
    api.post<AuthResponse>('/auth/register', data),

  me: () => api.get('/auth/me'),
}