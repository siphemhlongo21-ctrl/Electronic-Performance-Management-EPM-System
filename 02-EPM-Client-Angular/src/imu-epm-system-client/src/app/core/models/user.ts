import { IRole } from './role';

export interface IUser{
  id: string;
  firstName: string;
  surname: string;
  username: string;
  email: string;
  isActive: boolean;
  roles: IRole[]
}
export interface IUserView{
  users: IUser[],
  filteredUsers: number;
  totalUsers: number;
}

export interface IUserRoleRequest{
  adminServiceNumber: string;
  userServiceNumber: string;
  activeDirectoryUsername: string;
}
