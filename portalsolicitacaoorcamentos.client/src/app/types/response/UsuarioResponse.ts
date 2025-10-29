import { TokenUsuario } from "../internal/TokenUsuario";

export type UsuarioResponse = {
  id: number;
  nome: string;
  token: string;
  CodigoEmpresa: number;
  NomeEmpresa: string;
} & TokenUsuario;
