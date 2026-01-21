import { Component, ElementRef, output, ViewChild } from '@angular/core';
import { ActivityFilter } from '../../../types/activity';
import { FormsModule } from "@angular/forms";
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-filter-modal',
  imports: [FormsModule, TranslatePipe],
  templateUrl: './filter-modal.html',
  styleUrl: './filter-modal.css'
})
export class FilterModal {
  @ViewChild('filter') modalRef!: ElementRef<HTMLDialogElement>;

  closeModal = output();
  submitData = output<ActivityFilter>();

  params = new ActivityFilter();

  constructor() {
    const filters = localStorage.getItem('filters');
    if(filters){
      this.params = JSON.parse(filters);
    }
  }
  open(){
    this.modalRef.nativeElement.showModal();
  }

  close(){
    this.modalRef.nativeElement.close();
    this.closeModal.emit();
  }

  submit(){
    this.filterControl();

    this.submitData.emit(this.params);    
    this.close();
  }

  filterControl(){
    if(this.params.minPrice){
      if(this.params.minPrice < 0) this.params.minPrice = 0;

      if(this.params.maxPrice){
        if(this.params.maxPrice < this.params.minPrice){
          this.params.maxPrice = this.params.minPrice;
        }
      }
    }

    if(this.params.minDuration){
      if(this.params.minDuration < 0) this.params.minDuration = 0;

      if(this.params.maxDuration){
        if(this.params.maxDuration < this.params.minDuration){
          this.params.maxDuration = this.params.minDuration;
        }
      }
    }
  }
}
