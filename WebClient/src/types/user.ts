export type User = {
    id: string,
    username: string,
    imageUrl?: string,
    token:string,
    email:string
}

export type LoginCreds = {
    email: string,
    password: string
}

export type RegisterCreds = {
    email: string,
    username: string,
    password: string
}