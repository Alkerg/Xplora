export interface UserRequest{
    email: string;
    password: string
}

export interface UserResponse{
    id: number;
    email: string;
    role: string;
    expiresAt: string
}