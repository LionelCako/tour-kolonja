import { Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { ActivityService } from '../../../core/services/activity-service';
import { PaginatedResult } from '../../../types/pagination';
import { ActivityFilter, ActivityListDTO } from '../../../types/activity';
import { Paginator } from "../../../shared/paginator/paginator";
import { FilterModal } from '../filter-modal/filter-modal';
import { AsyncPipe, SlicePipe } from '@angular/common';
import { ToastService } from '../../../core/services/toast-service';
import { TimeAgoPipe } from '../../../core/pipes/time-ago-pipe';
import { CustomTranslateService } from '../../../core/services/translate-service';
import { forkJoin } from 'rxjs';
import { TranslatePipe, TranslateService } from "@ngx-translate/core";
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-activity-list',
  imports: [Paginator, FilterModal, SlicePipe, TimeAgoPipe, AsyncPipe, TranslatePipe, RouterLink],
  templateUrl: './activity-list.html',
  styleUrl: './activity-list.css'
})
export class ActivityList implements OnInit{
  @ViewChild('filterModal') modal!: FilterModal;

  private activityService = inject(ActivityService);
  protected toastService = inject(ToastService);
  private customTranslateService = inject(CustomTranslateService);
  private translateService = inject(TranslateService);

  protected paginatedActivities = signal<PaginatedResult<ActivityListDTO> | null>(null);
  translatedActivities: any[] = [];

  params = new ActivityFilter();
  private stringParams = new ActivityFilter();
  
  constructor(){
    const filters = localStorage.getItem('filters');
    if(filters){
      this.params = JSON.parse(filters);
    }
  }
  
  ngOnInit(): void {
    this.loadActivities();
  }
  
  loadActivities() {
    this.activityService.getActivitiesPaged(this.params).subscribe({
      next: result => {
        if (result.items.length > 0) {
          this.stringParams = this.params;
          localStorage.setItem('filters', JSON.stringify(this.stringParams));

          const lang = localStorage.getItem('lang') ?? 'en';
          
          if (lang != 'en') {
            const translationObservables = result.items.map(activity =>
              forkJoin({
                title: this.customTranslateService.translate(activity.title, lang, 'en'),
                description: this.customTranslateService.translate(activity.description, lang, 'en')
              })
            );

            forkJoin(translationObservables).subscribe(translations => {
              const translatedItems = result.items.map((activity, i) => ({
                ...activity,
                title: translations[i].title,
                description: translations[i].description
              }));

              this.paginatedActivities.set({
                ...result,
                items: translatedItems
              });
            });

          } else {
            this.paginatedActivities.set(result);
          }

        } else {
          this.toastService.error(
            "No activities found for selected filters : " + this.displayMessage
          );
        }
      }
    });
  }

  onPageChange(event: {pageNumber: number, pageSize: number}){
    this.params.pageSize = event.pageSize;
    this.params.page = event.pageNumber;

    this.loadActivities();
  }

  openModal(){
    this.modal.open();
  }

  closeModal(){
    console.log("modal closed!");
  }

  onFilterChange(data: ActivityFilter){
    this.params = data;
    this.loadActivities();
  }

  resetFilters(){
    this.params = new ActivityFilter();
    this.loadActivities();
  }

  get displayMessage(): string{
    const filters: string[] = [];

  if (this.stringParams.minPrice) {
    filters.push(this.translateService.instant('app.MIN_PRICE') + ' : ' + this.stringParams.minPrice);
  }
  if (this.stringParams.maxPrice) {
    filters.push(this.translateService.instant('app.MAX_PRICE') + ' : ' + this.stringParams.maxPrice);
  }
  if (this.stringParams.minDuration) {
    filters.push(this.translateService.instant('app.MIN_DURATION') + ' : ' + this.stringParams.minDuration);
  }
  if (this.stringParams.maxDuration) {
    filters.push(this.translateService.instant('app.MAX_DURATION') + ' : ' + this.stringParams.maxDuration);
  }

  filters.push(
    this.translateService.instant('app.ORDERED_BY') +
      ' : ' +
      this.stringParams.orderBy +
      ' ' +
      this.stringParams.sortDirection
  );

  return filters.length > 0
    ? `${this.translateService.instant('app.SELECTED')} - ${filters.join('  |  ')}`
    : '';
    }
}
