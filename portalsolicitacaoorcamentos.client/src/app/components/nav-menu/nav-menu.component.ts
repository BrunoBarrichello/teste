import { Component } from '@angular/core';
import {
  faArrowRightArrowLeft,
  faChevronDown,
  faChevronUp,
  faList,
  faTrafficLight,
  faTableCellsLarge,
  faFileInvoiceDollar,
  faMoneyCheck,
  faHandHoldingDollar
} from '@fortawesome/free-solid-svg-icons';


@Component({
  selector: 'app-nav-menu',
  templateUrl: './nav-menu.component.html',
  styleUrls: ['./nav-menu.component.css']
})

export class NavMenuComponent {

  public isOpenCompras: boolean = false;

  constructor() { }

  faList = faList;
  faChevronDown = faChevronDown;
  faChevronUp = faChevronUp;
  faArrowRightArrowLeft = faArrowRightArrowLeft;
  faTrafficLight = faTrafficLight;
  faTableCellsLarge = faTableCellsLarge;
  faFileInvoiceDollar = faFileInvoiceDollar;
  faMoneyCheck = faMoneyCheck;
  faHandHoldingDollar = faHandHoldingDollar;

  toggleCompras() {
    this.isOpenCompras = !this.isOpenCompras;
  }

  closeAllAccordions() {
    this.isOpenCompras = false;
  }
}

