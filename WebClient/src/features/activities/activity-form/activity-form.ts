import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivityService } from '../../../core/services/activity-service';
import { ToastService } from '../../../core/services/toast-service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ActivityUpdateRequest } from '../../../types/activity';
import * as L from 'leaflet';
import { HttpClient } from '@angular/common/http';
import { LocationTypeService } from '../../../core/services/location-type-service';
import { LocationType } from '../../../types/location';

@Component({
  selector: 'app-activity-form',
  imports: [CommonModule, FormsModule],
  templateUrl: './activity-form.html',
  styleUrl: './activity-form.css'
})
export class ActivityForm  implements OnInit {
  //#region Dependencies
  private http = inject(HttpClient);
  private route = inject(ActivatedRoute);
  protected activityService = inject(ActivityService);
  protected locationTypeService = inject(LocationTypeService)
  protected toastr = inject(ToastService);
  //#endregion

  //#region Map Properties
  private map!: L.Map;
  private currentMarker?: L.Marker;
  //#endregion

  //#region Activity Data
  protected activityId = signal<string | null>('0');
  totalSteps = 3;
  current = 1;

  activity = {
    id: this.activityId(),
    locationId: null as null | number | string,
    title: '',
    description: '',
    price: 0,
    durationInHours: 0,
    activityStatus: 2
  };

  itineraryList: Array<{ title: string; description: string; isItenerary: boolean }> = [];
  includesList: Array<{ title: string; description: string; isItenerary: boolean }> = [];
  necessitiesList: Array<{ title: string; description: string }> = [];

  locationTypes: LocationType[] = [];
  //#endregion

  //#region Lifecycle
  ngOnInit(): void {
    this.loadActivity();
    this.loadLocationTypes();
    this.initMap();
  }
  //#endregion

  //#region Initialization Helpers
  private loadActivity(): void {
    this.activityId.set(this.route.snapshot.paramMap.get('id'));
    const id = this.activityId();

    if (id && id !== '0') {
      this.activityService.getActivityById(id).subscribe({
        next: (result) => this.populateActivity(result.activity)
      });
    } else {
      this.resetActivityForm();
    }
  }

  private populateActivity(act: any): void {
    this.activity = {
      id: this.activityId(),
      title: act.title,
      description: act.description,
      price: act.price,
      durationInHours: act.durationInHours,
      activityStatus: act.activityStatus,
      locationId: act.locationId
    };

    this.itineraryList = act.includes.filter((x: any) => x.isItenerary);
    this.includesList = act.includes.filter((x: any) => !x.isItenerary);
    this.necessitiesList = act.necessities;

    if (!this.itineraryList.length) this.itineraryList.push({ title: '', description: '', isItenerary: true });
    if (!this.includesList.length) this.includesList.push({ title: '', description: '', isItenerary: false });
    if (!this.necessitiesList.length) this.necessitiesList.push({ title: '', description: '' });
  }

  private resetActivityForm(): void {
    this.activity = {
      id: '0',
      locationId: null,
      title: '',
      description: '',
      price: 0,
      durationInHours: 0,
      activityStatus: 1
    };

    this.itineraryList = [{ title: '', description: '', isItenerary: true }];
    this.includesList = [{ title: '', description: '', isItenerary: false }];
    this.necessitiesList = [{ title: '', description: '' }];
  }
  //#endregion

  //#region Location Helpers

  private loadLocationTypes(){
    this.locationTypeService.getLocationTypes().subscribe({
      next: (result) => {
        this.locationTypes = result.locationTypes;
      },
      error: () => {
        this.toastr.error("Location Types couldn't be fetched.");
      }
    })
  }

  //#endregion

  //#region Map Setup
  private initMap(): void {
    this.map = L.map('map', { center: [40.27, 20.68], zoom: 12 });

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors'
    }).addTo(this.map);

    this.loadBoundary();
    this.addKolonjaMarker();
  }

  private loadBoundary(): void {
    this.http.get('public/geojson/kolonja-boundary.geojson').subscribe((data: any) => {
      const boundary = L.geoJSON(data, {
        style: { weight: 2, opacity: 1, dashArray: '4', fillOpacity: 0.1 }
      }).addTo(this.map);

      const bounds = boundary.getBounds();
      this.map.fitBounds(bounds, { padding: [20, 20] });
      this.map.setMaxBounds(bounds);
      this.map.options.minZoom = 10;
      this.map.options.maxZoom = 16;

      this.map.on('click', (e: L.LeafletMouseEvent) => this.addMarker(e.latlng));
    });
  }

  private addKolonjaMarker(): void {
    const icon = L.icon({
      iconUrl: 'public/map-pings/blue-ping.png',
      iconSize: [32, 32],
      iconAnchor: [16, 32],
      popupAnchor: [0, -32]
    });

    L.marker([40.27, 20.68], { icon })
      .addTo(this.map)
      .bindPopup('Kolonja Activity Location')
      .openPopup();
  }

  private addMarker(latlng: L.LatLng): void {
    if (this.currentMarker) this.map.removeLayer(this.currentMarker);

    this.currentMarker = L.marker(latlng, { icon: L.icon({
        iconUrl: 'public/map-pings/blue-ping.png',
        iconSize: [32, 32],
        iconAnchor: [16, 32],
        popupAnchor: [0, -32]
      })})
      .addTo(this.map)
      .bindPopup(`${latlng.lat.toFixed(5)}, ${latlng.lng.toFixed(5)}`)
      .openPopup();
  }
  //#endregion

  //#region Step Navigation
  showStep(n: number): void {
    this.current = Math.min(this.totalSteps, Math.max(1, n));
  }

  next(): void {
    if (!this.validateCurrent()) return this.toastr.warning('Please fill required fields in this step.');
    this.showStep(this.current + 1);
  }

  prev(): void {
    this.showStep(this.current - 1);
  }
  //#endregion

  //#region Validation
  private validateCurrent(): boolean {
    switch (this.current) {
      case 1:
        return !!this.activity.title?.trim()
          && !!this.activity.description?.trim()
          && !Number.isNaN(this.activity.price)
          && !Number.isNaN(this.activity.durationInHours)
          && [1, 2, 3, 4].includes(Number(this.activity.activityStatus));

      case 2:
        return this.itineraryList.every(it => it.title?.trim() && it.description?.trim());

      case 3:
        return this.includesList.every(it => it.title?.trim() && it.description?.trim())
          && this.necessitiesList.every(n => n.title?.trim() && n.description?.trim());

      default:
        return true;
    }
  }
  //#endregion

  //#region List Helpers
  addItinerary(): void {
    this.itineraryList.push({ title: '', description: '', isItenerary: true });
  }

  removeItinerary(i: number): void {
    this.itineraryList.length > 1
      ? this.itineraryList.splice(i, 1)
      : (this.itineraryList[0] = { title: '', description: '', isItenerary: true });
  }

  addInclude(): void {
    this.includesList.push({ title: '', description: '', isItenerary: false });
  }

  removeInclude(i: number): void {
    this.includesList.length > 1
      ? this.includesList.splice(i, 1)
      : (this.includesList[0] = { title: '', description: '', isItenerary: false });
  }

  addNecessity(): void {
    this.necessitiesList.push({ title: '', description: '' });
  }

  removeNecessity(i: number): void {
    this.necessitiesList.length > 1
      ? this.necessitiesList.splice(i, 1)
      : (this.necessitiesList[0] = { title: '', description: '' });
  }
  //#endregion

  //#region Submit
  submitForm(event: Event): void {
    event.preventDefault();

    if (!this.validateCurrent()) {
      this.toastr.warning('Please complete required fields.');
      return;
    }

    const includesMerged = [
      ...this.itineraryList.map(it => ({ ...it, isItenerary: true })),
      ...this.includesList.map(it => ({ ...it, isItenerary: false }))
    ];

    const payload: ActivityUpdateRequest = {
      activity: {
        ...this.activity,
        price: Number(this.activity.price),
        durationInHours: Number(this.activity.durationInHours),
        activityStatus: Number(this.activity.activityStatus),
        includes: includesMerged,
        necessities: this.necessitiesList.map(n => ({ ...n }))
      }
    };

    console.log('PUT payload', payload);

    if (this.activity.id && this.activity.id !== '0') {
      this.activityService.updateActivity(payload).subscribe({
        next: () => {
          this.toastr.success('Activity Updated Successfully.');
          this.activityService.editMode.set(false);
        }
      });
    }
  }
  //#endregion
}
