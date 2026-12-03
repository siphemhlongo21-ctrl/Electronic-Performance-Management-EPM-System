export enum messageType{
  error = 1,
  information = 2,
  success = 3,
  warning = 4
}

export interface IMessage{
  messageType: messageType,
  multiple: boolean;
  messages: string[],
  message: string;
  statusCode: number;
}
