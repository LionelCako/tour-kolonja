import { faFacebook, faInstagram } from '@fortawesome/free-brands-svg-icons';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountService } from '../../core/services/account-service';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { ContentService } from '../../core/services/content-service';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { themes } from '../theme';
import { BusyService } from '../../core/services/busy-service';
import { NgIcon } from '@ng-icons/core'; 
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  selector: 'app-nav',
  imports: [FormsModule, FontAwesomeModule, RouterLink, RouterLinkActive, NgIcon, TranslatePipe],
  templateUrl: './nav.html',
  styleUrl: './nav.css'
})
export class Nav implements OnInit{

  protected busyService = inject(BusyService);
  protected accountService = inject(AccountService);
  protected contentService = inject(ContentService);
  private router = inject(Router);

  protected isAdmin = computed(() => {
    // TODO: implement proper role check
    return this.accountService.currentUser() !== null;
  });

  protected selectedLang = signal<string>(localStorage.getItem('lang') ?? 'en')
  protected selectedFlag = computed(() => {
    const lang = this.languages.find(l => l.code === this.selectedLang());
    return lang ? lang.flag : 'flag-icon flag-icon-en';
  });
  
  protected selectedTheme = signal<string>(localStorage.getItem("theme") ?? "light");
  protected themes = themes;

  protected creds: any = {};

  faFacebook = faFacebook;
  faInstagram = faInstagram;

  ngOnInit(): void {
    document.documentElement.setAttribute("data-theme", this.selectedTheme());
  }

  handleSelectTheme(theme: string){
    this.selectedTheme.set(theme);
    localStorage.setItem('theme', theme);
    document.documentElement.setAttribute("data-theme", theme);
  }

  login() {
    this.accountService.login(this.creds).subscribe({
      next: result => {
        this.creds = {};
      },
      error: error => alert(error.message)
    })
  }

  logout(){
    this.router.navigateByUrl('/');
    this.accountService.logout();
  }

  protected languages = [
    { code: 'en', label: 'English', flag: 'flagGb' },
    { code: 'sq', label: 'Shqip', flag: 'customAl' },
    { code: 'it', label: 'Italiano', flag: 'flagIt'},
    { code: 'fr', label: 'Français', flag: 'flagFr' },
    { code: 'de', label: 'Deutch', flag: 'flagDe' },
    { code: 'es', label: 'Espanol', flag: 'flagEs' }
  ]

  handleSelectLang(langCode: string) {
    this.selectedLang.set(langCode);
    localStorage.setItem('lang', langCode);

    window.location.reload();
  }
}
