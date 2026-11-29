import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../services/auth.service";
import { map } from "rxjs";
import { RouteConstants } from "../constants";
import { eSystemRole } from "../_generated/enums";

export const adminGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  return authService.loadCurrentUser().pipe(
    map((user) => {
      if (!user) {
        return router.createUrlTree([RouteConstants.ROUTE_AUTH, RouteConstants.ROUTE_LOG_IN]);
      }

      if (user && user.roleId !== eSystemRole.Admin) {
        return router.createUrlTree([RouteConstants.ROUTE_HOME]);
      }

      return true;
    }),
  );
};
