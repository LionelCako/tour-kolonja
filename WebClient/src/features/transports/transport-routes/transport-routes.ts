import { Component, computed, HostListener, inject, OnInit, signal } from '@angular/core';
import { TransportService } from '../../../core/services/transport-service';
import { Schedule } from '../../../types/transport';
import { DatePipe } from '@angular/common';
import { AccountService } from '../../../core/services/account-service';
import { FormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-transport-routes',
  imports: [DatePipe, FormsModule, TranslatePipe],
  templateUrl: './transport-routes.html',
  styleUrl: './transport-routes.css'
})
export class TransportRoutes implements OnInit{
  @HostListener('window:beforeunload', ['$event']) notify($event:BeforeUnloadEvent){
    if(this.hasUnsavedChanges()){
      $event.preventDefault();
    }
  };
  private transportService = inject(TransportService);
  private accountService = inject(AccountService);

  // signals for edit modes
  protected editFromMode = signal(false);
  protected editToMode = signal(false);

  protected editableFromSchedules = signal<Schedule[]>([]);
  protected editableToSchedules = signal<Schedule[]>([]);

  protected editableFromSchedulesId = signal<number | null>(null);
  protected editableToSchedulesId = signal<number | null>(null);

  //saved changes
  private savedFromSchedules: Schedule[] = [];
  private savedToSchedules: Schedule[] = [];

  protected isAdmin = computed(() => {
    // TODO: implement proper role check
    return this.accountService.currentUser() !== null;
  });

  ngOnInit() {
    this.transportService.getSchedules('Ersekë', 'Other').subscribe(res => {
      this.editableFromSchedules.set(res.schedules ?? []);
      this.editableFromSchedulesId.set(res.transportationId)

      this.savedFromSchedules = [...res.schedules];
    });

    this.transportService.getSchedules('Other', 'Ersekë').subscribe(res => {
      this.editableToSchedules.set(res.schedules ?? []);
      this.editableToSchedulesId.set(res.transportationId)

      this.savedToSchedules = [...res.schedules];
    });
  }

  hasUnsavedChanges(): boolean {
    const fromChanged = JSON.stringify(this.editableFromSchedules()) !== JSON.stringify(this.savedFromSchedules);
    const toChanged = JSON.stringify(this.editableToSchedules()) !== JSON.stringify(this.savedToSchedules);

    return fromChanged || toChanged;
  }

  saveFromSchedules() {
    // call backend to persist changes
    this.transportService.updateSchedules(this.editableFromSchedulesId() ?? 0, this.editableFromSchedules()).subscribe(() => {
      this.editFromMode.set(false);

      // Update saved copy
      this.savedFromSchedules = [...this.editableFromSchedules()];
    });
  }

  saveToSchedules() {
    this.transportService.updateSchedules(this.editableToSchedulesId() ?? 0, this.editableToSchedules()).subscribe(() => {
      this.editToMode.set(false);

      // Update saved copy
      this.savedToSchedules = [...this.editableToSchedules()];
    });
  }

  // Add a new empty schedule
  addFromSchedule() {
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const newSchedule: Schedule = {
      startLocation: '',
      endLocation: '',
      departureTime: today,
      arrivalTime: today,
      dayOfWeek: 0
    };
    this.editableFromSchedules.set([...this.editableFromSchedules(), newSchedule]);
  }

  // Delete a schedule by index
  deleteFromSchedule(index: number) {
    const updated = [...this.editableFromSchedules()];
    updated.splice(index, 1);
    this.editableFromSchedules.set(updated);
  }

  // Same for "To Kolonja"
  addToSchedule() {
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const newSchedule: Schedule = {
      startLocation: '',
      endLocation: '',
      departureTime: today,
      arrivalTime: today,
      dayOfWeek: 0
    };
    this.editableToSchedules.set([...this.editableToSchedules(), newSchedule]);
  }

  deleteToSchedule(index: number) {
    const updated = [...this.editableToSchedules()];
    updated.splice(index, 1);
    this.editableToSchedules.set(updated);
  }

  onTimeChange(route: Schedule, field: 'departureTime' | 'arrivalTime', value: string) {
    if (!value) return;

    const [hours, minutes] = value.split(':').map(Number);

    // Create a valid date "today at HH:mm"
    const newDate = new Date();
    newDate.setHours(hours, minutes, 0, 0);

    route[field] = newDate;
  }
}
