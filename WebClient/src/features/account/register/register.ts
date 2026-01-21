import { Component, inject, signal, output, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RegisterCreds, LoginCreds } from '../../../types/user';
import { AccountService } from '../../../core/services/account-service';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastService } from '../../../core/services/toast-service';
import { Location } from '@angular/common';
import { ImageUpload } from "../../../shared/image-upload/image-upload";
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-register',
  imports: [FormsModule, ImageUpload, TranslatePipe],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register implements OnInit{

  private accountService = inject(AccountService);
  private activatedRoute = inject(ActivatedRoute);
  private location = inject(Location);
  private router = inject(Router);
  private toast = inject(ToastService);

  protected loading = signal<boolean>(false);
  protected validationErrors = signal<string[]>([]);
  protected isRegisterMode = signal<boolean>(true);

  cancelRegister = output<boolean>();
  
  protected creds = {} as RegisterCreds;
  protected loginCreds = {} as LoginCreds;

  protected selectedFile?: File | null;

  ngOnInit(): void {
    if (this.activatedRoute.snapshot.routeConfig?.path === 'login') {
      this.isRegisterMode.set(false);
    } else {
      this.isRegisterMode.set(true);
    }
  }

  register(){
    this.accountService.register(this.creds, this.selectedFile).subscribe({
      next: () => {
        this.router.navigateByUrl('/');
        this.toast.success("Registration was Successful");
      },
      error: error => {
        console.log(error);
        this.validationErrors.set(error);
      }
    })
  }

  login(){
    this.accountService.login(this.loginCreds).subscribe({
        next: () => {
          this.router.navigateByUrl('/');
          this.toast.success("Log In was Successful");
        },
        error: error => {
          console.log(error);
          this.validationErrors.set(error);
        }
      })
  }

  cancel(){
    this.location.back();
  }

  onFileUploaded(file: File | null) {
    this.selectedFile = file;
  }
}
