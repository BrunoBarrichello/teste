export type APIResponse<T = unknown> = {
  sucesso: boolean;
  mensagem: string;
  retorno?: T;
}
