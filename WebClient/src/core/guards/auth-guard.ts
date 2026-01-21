import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../services/account-service';
import { ToastService } from '../services/toast-service';

export const authGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const toastService = inject(ToastService);
  const router = inject(Router)

  if(accountService.currentUser()) return true
  else{
    router.navigateByUrl("/register");
    toastService.warning('Log in to use this service!');
    return false;
  }
};
