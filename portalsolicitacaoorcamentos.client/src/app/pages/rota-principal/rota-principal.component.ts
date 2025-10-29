import { AfterViewInit, Component } from '@angular/core';
import { initFlowbite } from 'flowbite';

@Component({
  selector: 'app-rota-principal',
  templateUrl: './rota-principal.component.html',
  styleUrl: './rota-principal.component.css'
})
export class RotaPrincipalComponent implements AfterViewInit {
    ngAfterViewInit(): void {
      initFlowbite();
    }
}