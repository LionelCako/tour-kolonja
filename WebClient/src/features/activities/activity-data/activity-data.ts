import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Activity, Include } from '../../../types/activity';
import { ActivityService } from '../../../core/services/activity-service';

@Component({
  selector: 'app-activity-data',
  imports: [],
  templateUrl: './activity-data.html',
  styleUrl: './activity-data.css'
})
export class ActivityData implements OnInit {
  private route = inject(ActivatedRoute);
  protected activity = signal<Activity | undefined>(undefined);
  protected activityItenerary = signal<Include[]>([]); 
  protected activityService = inject(ActivityService);

  ngOnInit(): void {
    this.route.parent?.data.subscribe({
      next: data => {
        const activityData = data['activity'].activity as Activity;;
        this.activity.set(activityData);
        this.activityItenerary.set(activityData.includes?.filter(x => x.isItenerary == true) || []);
      }
    })
  }
}