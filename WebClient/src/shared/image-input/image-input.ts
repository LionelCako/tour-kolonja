import { Component, input, output, Self, signal } from '@angular/core';
import { ControlValueAccessor, NgControl, ReactiveFormsModule, FormControl } from '@angular/forms';

@Component({
  selector: 'app-image-input',
  imports: [ReactiveFormsModule],
  templateUrl: './image-input.html',
  styleUrl: './image-input.css'
})
export class ImageInput implements ControlValueAccessor {

  label = input<string>('');
  type = input<string>('file')

  previewUrl: string | null = null;

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  constructor(@Self() public ngControl: NgControl) {
    this.ngControl.valueAccessor = this;
  }

  writeValue(obj: any): void {
    if (typeof obj === 'string') {
      this.previewUrl = obj; 
    }
  }

  // Save callbacks so we can notify Angular
  registerOnChange(fn: any): void {
    this.onChange = fn;
  }
  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];
      const reader = new FileReader();

      reader.onload = () => {
        this.previewUrl = reader.result as string;
        // notify Angular form immediately
        this.onChange(file); 
      };

      reader.readAsDataURL(file);
      this.onTouched();
    }
  }

  get control(): FormControl {
    return this.ngControl.control as FormControl;
  }
}