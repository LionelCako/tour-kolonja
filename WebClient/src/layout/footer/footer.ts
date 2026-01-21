import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { BusyService } from '../../core/services/busy-service';
import { AccountService } from '../../core/services/account-service';
import { ContentService } from '../../core/services/content-service';
import { Router, RouterLink } from '@angular/router';
import { faFacebook, faInstagram } from '@fortawesome/free-brands-svg-icons';
import { themes } from '../theme';
import { FontAwesomeModule } from "@fortawesome/angular-fontawesome";

@Component({
  selector: 'app-footer',
  imports: [RouterLink, FontAwesomeModule],
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer implements OnInit{

  protected busyService = inject(BusyService);
  protected accountService = inject(AccountService);
  protected contentService = inject(ContentService);
  private router = inject(Router);

  protected isAdmin = computed(() => {
    // TODO: implement proper role check
    return this.accountService.currentUser() !== null;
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
}
