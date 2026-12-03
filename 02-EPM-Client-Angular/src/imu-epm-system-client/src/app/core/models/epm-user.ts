export interface IEpmUser{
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
