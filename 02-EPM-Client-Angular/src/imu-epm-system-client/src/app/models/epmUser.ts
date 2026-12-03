export class EpmUser{
    userId: number;
    activeDirectoryUsername: string;
    serviceNumber: string;
    password: string;
    email : string;
    token: string;
    managerToken: string;
    isManager : boolean;
    isDelegated: boolean;
    claims: string;
}
