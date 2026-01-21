import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { LoginCreds, RegisterCreds, User } from '../../types/user';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http = inject(HttpClient);

  currentUser = signal<User | null>(null);

  baseUrl = environment.authenticationUrl;

  register(creds: RegisterCreds, photo?: File | null){
    const formData = new FormData();
      Object.entries(creds).forEach(([key, value]) => {
        if (value !== null && value !== undefined) {
          formData.append(key, value);
        }
      });

      if (photo) {
        formData.append('formFile', photo);
    }

    console.log(formData);

    return this.http.post<User>(this.baseUrl + "account/register", formData).pipe(
      tap(user => {
        this.setCurrentUser(user);
      })
    );
  }

  login(creds:LoginCreds){
    return this.http.post<User>(this.baseUrl + "account/login", creds).pipe(
      tap(user => {
        this.setCurrentUser(user);
      })
    );
  }

  uploadPhoto(file: File){
    const formData = new FormData;
    formData.append('formFile', file);
    return this.http.post<User>(this.baseUrl + "account/add-photo", formData);
  }

  setCurrentUser(user: User){
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUser.set(user);
  }

  logout(){
    localStorage.removeItem('user');
    localStorage.removeItem('filters');
    this.currentUser.set(null);
  }

}
