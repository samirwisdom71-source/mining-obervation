export interface authUser {
    id?: string
    message: any
    userId: string;
    profileImage: string;
    isAuthenticated: boolean
    username: string
    email: string
    roles: string[]
    token: string
    expiresOn: string
}







export interface signupModel {
    email: string;
    userName: string;
    phoneNumber: string;
    participantType: number;
    password: string;
    confirmPassword: string
}

export interface loginModel {
    email: string;
    passWord: string
    turnstileToken: string

}