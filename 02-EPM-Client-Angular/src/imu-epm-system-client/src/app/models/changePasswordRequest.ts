export class ChangePasswordRequest{
    constructor(public serviceNumber: string
        , public oldPassword: string
        , public newPassword: string){}
}