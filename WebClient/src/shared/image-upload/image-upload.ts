import { Component, input, output, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-image-upload',
  imports: [TranslatePipe],
  templateUrl: './image-upload.html',
  styleUrl: './image-upload.css'
})
export class ImageUpload {
  protected imageSrc = signal<string|ArrayBuffer|null|undefined>(null);
  protected isDragging? = false;
  private fileToUpload?: File | null = null;

  uploadFile = output<File | null>();
  loading = input<boolean>(false);

  onDragOver(event: DragEvent){
    event.preventDefault();
    event.stopPropagation();

    this.isDragging = true;
  }

    onDragLeave(event: DragEvent){
    event.preventDefault();
    event.stopPropagation();

    this.isDragging = false;
  }
  
   onDrop(event: DragEvent){
    event.preventDefault();
    event.stopPropagation();

    this.isDragging = false;

    if(event.dataTransfer?.files.length){
      const file = event.dataTransfer?.files[0];
      
      this.previewImage(file);
      this.fileToUpload = file;
      this.uploadFile.emit(file);
    }
  }

  private previewImage(file: File){
    const reader = new FileReader;
    reader.onload = (e) => {
      this.imageSrc.set(e.target?.result);
    };
    reader.readAsDataURL(file);
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
      if (input.files && input.files[0]) {
        const file = input.files[0];
        this.previewImage(file);
        this.fileToUpload = file;
        this.uploadFile.emit(file);
    }
  }
  removeImage(event: MouseEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.imageSrc.set(null);
    this.fileToUpload = null;
    
    const input = document.getElementById('dropzone-file') as HTMLInputElement;
    if (input) {
      input.value = '';
      this.uploadFile.emit(null as any); 
    }
  }
}
