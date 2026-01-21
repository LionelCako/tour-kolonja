import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Activity, Include, Necessity } from '../../../types/activity';

@Component({
  selector: 'app-activity-extension',
  imports: [],
  templateUrl: './activity-extension.html',
  styleUrl: './activity-extension.css'
})
export class ActivityExtension implements OnInit {
  private route = inject(ActivatedRoute);
  protected activity = signal<Activity | undefined>(undefined);
  protected activityIncludes = signal<Include[]>([]); 
  protected activityNecessities = signal<Necessity[]>([]); 

  ngOnInit(): void {
    this.route.parent?.data.subscribe({
      next: data => {
        const activityData = data['activity'].activity as Activity;
        this.activity.set(activityData);
        this.activityIncludes.set(activityData.includes?.filter(x => x.isItenerary == false) || []);
        this.activityNecessities.set(activityData.necessities || []);
      }
    })
  }
}
