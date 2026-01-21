import { Routes } from '@angular/router';
import { Home } from '../features/home/home';
import { ActivityList } from '../features/activities/activity-list/activity-list';
import { ActivityDetailed } from '../features/activities/activity-detailed/activity-detailed';
import { TransportRoutes } from '../features/transports/transport-routes/transport-routes';
import { ContentDetails } from '../features/contents/content-details/content-details';
import { Register } from '../features/account/register/register';
import { Myprofile } from '../features/account/myprofile/myprofile';
import { Companies } from '../features/companies/companies/companies';
import { CompaniesAll } from '../features/companies/companies-all/companies-all';
import { TourMaker } from '../features/activities/tour-maker/tour-maker';
import { Events } from '../features/events/events/events';
import { News } from '../features/events/news/news';
import { authGuard } from '../core/guards/auth-guard';
import { NotFound } from '../shared/errors/not-found/not-found';
import { InternalServerError } from '../shared/errors/internal-server-error/internal-server-error';
import { preventUnsavedChangesGuard } from '../core/guards/prevent-unsaved-changes-guard';
import { ActivityData } from '../features/activities/activity-data/activity-data';
import { ActivityExtension } from '../features/activities/activity-extension/activity-extension';
import { ActivityReviews } from '../features/activities/activity-reviews/activity-reviews';
import { activityResolver } from '../features/activities/activity-resolver';

export const routes: Routes = [
    {path: '', component: Home},
    {path: 'activities', component: ActivityList},
    {
        path: 'activities/:id', 
        component: ActivityDetailed,
        resolve: {
            activity: activityResolver
        },
        runGuardsAndResolvers: 'always',
        children: [
            {path: '', redirectTo: 'activity', pathMatch: 'full'},
            {path: 'activity', component: ActivityData, title: 'Activity'},
            {path: 'details', component: ActivityExtension, title: 'Details'},
            {path: 'reviews', component: ActivityReviews, title: 'Reviews'}
        ]
    },
    {
        path: '',
        runGuardsAndResolvers: 'always',
        canActivate: [authGuard],
        children: [
            
        ]
    },
    {path: 'transport', component: TransportRoutes, canDeactivate: [preventUnsavedChangesGuard]},
    {path: 'content/:id', component: ContentDetails},
    {path: 'register', component: Register},
    {path: 'login', component: Register},
    {path: 'companies', component: CompaniesAll},
    {path: 'companies/:id', component: Companies},
    {path: 'events', component: Events},
    {path: 'news', component: News},
    {path: 'myprofile', component: Myprofile},
    {path: 'server-error', component: InternalServerError},
    {path: '**', component: NotFound}
];
