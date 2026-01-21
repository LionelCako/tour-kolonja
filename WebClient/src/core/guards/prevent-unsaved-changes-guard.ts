import { CanDeactivateFn } from '@angular/router';
import { TransportRoutes } from '../../features/transports/transport-routes/transport-routes';

export const preventUnsavedChangesGuard: CanDeactivateFn<TransportRoutes> = (component) => {
  if(component.hasUnsavedChanges()){
    return confirm("Are you sure you want to continue? All the unsaved changes will be lost!");
  }

  return true;
};
