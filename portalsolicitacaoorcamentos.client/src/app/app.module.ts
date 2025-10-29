import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './pages/login/login.component';
import { RotaPrincipalComponent } from './pages/rota-principal/rota-principal.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { ToastrModule } from 'ngx-toastr';
import { MenuComponent } from './pages/menu/menu.component';
import { MatPaginatorIntlPTBR, TIDSoftwareModule } from 'angular-tidsoftware';
import { MatCardModule } from '@angular/material/card';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { HeaderComponent } from './components/header/header.component';
import { NavMenuComponent } from './components/nav-menu/nav-menu.component';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { NgxSpinnerModule } from "ngx-spinner";
import { CommonModule } from '@angular/common';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { MatMultiSortModule } from 'ngx-mat-multi-sort';
import { MatDividerModule } from '@angular/material/divider';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorIntl, MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { TrocaEmpresaComponent } from './pages/troca-empresa/troca-empresa.component';
import { DateAdapter, MatNativeDateModule } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DATE_LOCALE, MAT_DATE_FORMATS } from '@angular/material/core';
import { MatInputModule } from '@angular/material/input';
import { MatMomentDateModule, MomentDateAdapter } from '@angular/material-moment-adapter';
import { NgxMaskDirective, NgxMaskPipe, provideNgxMask } from 'ngx-mask';
import { NgxCurrencyDirective } from "ngx-currency";
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialogModule } from '@angular/material/dialog';
import { SelecionaUsuariosTIDSCIComponent } from './modals/seleciona-usuarios-tidsci/seleciona-usuarios-tidsci.component';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTabsModule } from '@angular/material/tabs';
import { LoginWebViewComponent } from './pages/login-web-view/login-web-view.component';
import { ListarOrcamentosComponent } from './pages/listar-orcamentos/listar-orcamentos.component';
import { TabelaOrcamentosComponent } from './components/tabela-orcamentos/tabela-orcamentos.component';
import { MatChipsModule } from '@angular/material/chips';
import { DropzoneCdkModule } from '@ngx-dropzone/cdk';
import { DropzoneMaterialModule } from '@ngx-dropzone/material';
import { IncluirOrcamentoComponent } from './pages/incluir-orcamento/incluir-orcamento.component';

export const MY_DATE_FORMATS = {
  parse: {
    dateInput: 'DD/MM/YYYY',
  },
  display: {
    dateInput: 'DD/MM/YYYY',
    monthYearLabel: 'MM YYYY',
    dateA11yLabel: 'DD/MM/YYYY',
    monthYearA11yLabel: 'MM YYYY',
  },
};

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RotaPrincipalComponent,
    MenuComponent,
    HeaderComponent,
    NavMenuComponent,
    TrocaEmpresaComponent,
    SelecionaUsuariosTIDSCIComponent,
    LoginWebViewComponent,
    ListarOrcamentosComponent,
    TabelaOrcamentosComponent,
    IncluirOrcamentoComponent,
  ],
  imports: [
    MatChipsModule,
    DropzoneCdkModule,
    DropzoneMaterialModule,
    MatTabsModule,
    MatTooltipModule,
    MatCheckboxModule,
    MatSortModule,
    MatPaginatorModule,
    MatTableModule,
    MatDividerModule,
    MatMultiSortModule,
    FontAwesomeModule,
    CommonModule,
    MatIconModule,
    MatMenuModule,
    MatButtonModule,
    TIDSoftwareModule,
    FormsModule,
    ReactiveFormsModule,
    BrowserModule,
    HttpClientModule,
    AppRoutingModule,
    MatFormFieldModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BrowserAnimationsModule,
    MatDialogModule,
    ToastrModule.forRoot({
      timeOut: 3000,
      positionClass: 'toast-top-right',
      preventDuplicates: true,
    }),
    MatInputModule,
    MatCardModule,
    MatMomentDateModule,
    NgxMaskDirective,
    NgxMaskPipe,
    NgxCurrencyDirective,
    NgxSpinnerModule.forRoot({ type: 'ball-scale-multiple' }),
  ],
  providers:
    [
      provideNgxMask(),
      {
        provide: MatPaginatorIntl,
        useClass: MatPaginatorIntlPTBR
      },
      { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
      { provide: MAT_DATE_LOCALE, useValue: 'pt-BR' },
      { provide: MAT_DATE_FORMATS, useValue: MY_DATE_FORMATS },
      provideAnimationsAsync()
    ],
  bootstrap: [AppComponent]
})
export class AppModule { }
