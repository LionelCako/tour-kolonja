import { inject, Injectable } from '@angular/core';
import { AccountService } from './account-service';
import { Observable, of } from 'rxjs';
import { ContentService } from './content-service';

@Injectable({
  providedIn: 'root'
})
export class InitService {
  private accountService = inject(AccountService);

  private contentService = inject(ContentService);
  
  async init(): Promise<void> {
    const userString = localStorage.getItem('user');
    if (userString) {
      const user = JSON.parse(userString);
      this.accountService.currentUser.set(user);
    }

    // Wait for content to load before resolving
    await this.contentService.loadContents();
  }
}
