import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivityService } from '../../../core/services/activity-service';
import { ActivatedRoute, NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { Activity } from '../../../types/activity';
import { AccountService } from '../../../core/services/account-service';
import { ActivityForm } from "../activity-form/activity-form";

@Component({
  selector: 'app-activity-detailed',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, ActivityForm],
  templateUrl: './activity-detailed.html',
  styleUrl: './activity-detailed.css'
})
export class ActivityDetailed implements OnInit{

  private route = inject(ActivatedRoute);
  protected activity = signal<Activity | undefined>(undefined)
  protected accountService = inject(AccountService);
  protected activityService = inject(ActivityService);

  private router = inject(Router)
  protected page = signal<string | undefined>("activity");

  protected isAdmin = computed(() => {
    return this.accountService.currentUser()?.id
  })

  ngOnInit(): void {
    this.route.data.subscribe({
      next: data => {
        this.activity.set(data['activity'].activity);
      }
    })

    this.page.set(this.route.firstChild?.snapshot?.title);

    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd) 
    ).subscribe({
      next: () => {
        this.page.set(this.route.firstChild?.snapshot?.title);
      }
    })
  }
}
