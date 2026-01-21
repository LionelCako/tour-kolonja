import { Component, inject} from '@angular/core';
import { Nav } from "../layout/nav/nav";
import { Router, RouterOutlet } from '@angular/router';
import {
    TranslateService,
} from "@ngx-translate/core";


@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
  imports: [Nav, RouterOutlet]
})
export class App {
  protected router = inject(Router);
  private translate = inject(TranslateService);

  constructor() {
      this.translate.addLangs(['al','de', 'en','it','es']);
      this.translate.setFallbackLang('en');
      this.translate.use(localStorage.getItem('lang') ?? 'en');
  }
}
