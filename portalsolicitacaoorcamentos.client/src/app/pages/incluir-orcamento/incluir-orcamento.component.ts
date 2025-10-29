import { Component, effect, signal } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { faCheck, faBan } from '@fortawesome/free-solid-svg-icons';
import { TipoProjeto } from '../../types/enums/tipo-projeto.enum';
import { OrcamentoResponse } from '../../types/response/OrcamentoResponse';
import { OrcamentoService } from '../../services/orcamento.service';
import { Router } from '@angular/router';
import { NgxSpinnerService } from 'ngx-spinner';
import { ToastrService } from 'ngx-toastr';

export type FileAndDescriptions = {
  id: number;
  file: File;
  description: string;
};

@Component({
  selector: 'app-incluir-orcamento',
  templateUrl: './incluir-orcamento.component.html',
  styleUrl: './incluir-orcamento.component.css'
})
export class IncluirOrcamentoComponent {
  tiposProjeto: { value: number; label: string }[] = [];
  descricaoPorArquivo: Record<string, string> = {};
  filesCtrl = new FormControl<File[]>([]);
  tipoSelecionado: number | null = null;
  incomingFiles = signal<File[]>([]);
  tipoProjetoEnum = TipoProjeto;
  faCheck = faCheck;
  faBan = faBan;

  formInclusaoOrcamento = this.fb.group<OrcamentoResponse>({
    codigoOrcamento: 0,
    quantidadeVezesRepetirProjeto: 0,
    projetoParcialOuTotal: '',
    observacao: ''
  });

  get files(): File[] {
    const value = this.filesCtrl.value;
    if (!value) return [];
    return Array.isArray(value) ? value : [value];
  }

  constructor(
    private fb: FormBuilder,
    private ngxSpinnerService: NgxSpinnerService,
    private toastr: ToastrService,
    private orcamentoService: OrcamentoService,
    private router: Router
  ) {
    this.tiposProjeto = Object.keys(this.tipoProjetoEnum)
      .filter(key => !isNaN(Number(this.tipoProjetoEnum[key as any])))
      .map(key => ({
        value: this.tipoProjetoEnum[key as keyof typeof this.tipoProjetoEnum],
        label: key
      }));

    effect(() => {
      const novosArquivos = this.incomingFiles();
      if (novosArquivos.length === 0) return;

      const acumulado = [...this.files, ...novosArquivos];
      const unicos = acumulado.filter(
        (file, index, self) =>
          index === self.findIndex(f => f.name === file.name && f.lastModified === file.lastModified)
      );

      this.filesCtrl.setValue(unicos);
    }, { allowSignalWrites: true });
  }

  updateIncomingFiles(fileList: FileList | null) {
    if (!fileList || fileList.length === 0) return;

    const selected = Array.from(fileList);
    const current = this.files;
    const combined = [...current, ...selected];
    const unique = combined.filter(
      (file, index, self) =>
        index === self.findIndex(f => f.name === file.name && f.lastModified === file.lastModified)
    );

    this.filesCtrl.setValue(unique);
  }

  atualizarDescricao(file: File, descricao: string) {
    this.descricaoPorArquivo[file.name + file.lastModified] = descricao;
  }

  getDescricao(file: File): string {
    return this.descricaoPorArquivo[file.name + file.lastModified] ?? '';
  }

  remove(file: File): void {
    const atualizados = this.files.filter(f => f !== file);
    delete this.descricaoPorArquivo[file.name + file.lastModified];
    this.filesCtrl.setValue(atualizados);
  }

  onInputFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    const files = input.files;
    this.updateIncomingFiles(files);
  }

  doubleClick: boolean = false;
  async enviar() {
    if (this.doubleClick)
      return;

    this.doubleClick = true;
    try {
      this.ngxSpinnerService.show("detalhamento");

      const formData = new FormData();

      const dados = this.formInclusaoOrcamento.value;
      if (!dados) return;

      Object.entries(dados).forEach(([chave, valor]) => {
        if (valor !== null && valor !== undefined) {
          formData.append(chave, valor.toString());
        }
      });

      this.files.forEach((file, index) => {
        formData.append(`arquivos[${index}].arquivo`, file);
        formData.append(`arquivos[${index}].descricao`, this.getDescricao(file));
      });

      const response = await this.orcamentoService.incluirDetalhamentoComArquivos(formData)

      if (!response.sucesso) {
        this.toastr.error(response.mensagem);
        this.ngxSpinnerService.hide("detalhamento");
        this.doubleClick = false;
        return;
      }
      else {
        this.toastr.success('Despesa salva com sucesso!');
        this.router.navigate(['/ListarOrcamentos']);
      }
    }
    catch (err) {
      this.toastr.error('Erro interno!');
      console.log(err)
      this.ngxSpinnerService.hide("detalhamento");
    }
  }

  cancelarButton(){
    this.router.navigate(["/ListarOrcamentos"])
  }
}