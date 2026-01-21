import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ApiError } from '../../../types/error';

@Component({
  selector: 'app-internal-server-error',
  imports: [],
  templateUrl: './internal-server-error.html',
  styleUrl: './internal-server-error.css'
})
export class InternalServerError {
  protected error: ApiError;
  private router = inject(Router);
  protected showDetails = false;

  constructor() {
    const nagivation = this.router.currentNavigation();
    this.error = nagivation?.extras?.state?.['error'];
  }

  detailsToggle(){
    this.showDetails = !this.showDetails;
  }
}
