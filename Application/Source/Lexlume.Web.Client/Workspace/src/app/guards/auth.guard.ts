import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../services/auth.service";
import { RouteConstants } from "../constants";
import { map } from "rxjs";

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  const isAuthRoute = state.url.startsWith(`/${RouteConstants.ROUTE_AUTH}`);

  return authService.loadCurrentUser().pipe(
    map((user) => {
      if (!user && !isAuthRoute) {
        return router.createUrlTree([RouteConstants.ROUTE_AUTH, RouteConstants.ROUTE_LOG_IN]);
      }

      if (user && isAuthRoute) {
        return router.createUrlTree([RouteConstants.ROUTE_HOME]);
      }

      return true;
    }),
  );
};
