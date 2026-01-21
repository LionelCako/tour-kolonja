import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { ContentMain, ContentListDTO, ContentDTO } from '../../types/content';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ContentService {
  private httpClient = inject(HttpClient);
  
  baseUrl = environment.contentUrl;

  public contents = signal<ContentMain[]>([]);
  

  public async loadContents() {
    try{
      const contentData = await this.getContent();
      this.contents.set(contentData.content ?? []);
    }
    catch(ex){
      this.contents.set([]);
    }
  }

  async getContent(){
    try{
      return lastValueFrom(this.httpClient.get<ContentListDTO>(this.baseUrl + "content"));
    }
    catch(error){
      console.log(error);
      throw error;
    }
  }

  getContentById(id: string){
    return this.httpClient.get<ContentDTO>
          (this.baseUrl + "content/" + id);
  }

  storeContent(formData: FormData) {
    return this.httpClient.post<boolean>(
      this.baseUrl + "content",
      formData
    );
  }
}
