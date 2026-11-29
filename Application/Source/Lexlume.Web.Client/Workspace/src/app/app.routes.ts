import { Routes } from "@angular/router";
import { RouteConstants } from "./constants";
import { authGuard } from "./guards/auth.guard";

export const routes: Routes = [
  {
    path: "",
    canActivate: [authGuard],
    children: [
      {
        path: RouteConstants.ROUTE_HOME,
        title: RouteConstants.TITLE_HOME,
        loadComponent: () => import("./pages/home/home").then((_) => _.Home),
        pathMatch: "full",
      },
    ],
  },

  //
  //  AUTH
  //
  {
    path: RouteConstants.ROUTE_AUTH,
    canActivate: [authGuard],
    children: [
      {
        path: "",
        redirectTo: RouteConstants.ROUTE_LOG_IN,
        pathMatch: "full",
      },
      {
        path: RouteConstants.ROUTE_REGISTER,
        title: RouteConstants.TITLE_REGISTER,
        loadComponent: () => import("./pages/auth/register/register").then((_) => _.Register),
      },
      {
        path: RouteConstants.ROUTE_LOG_IN,
        title: RouteConstants.TITLE_LOG_IN,
        loadComponent: () => import("./pages/auth/register/register").then((_) => _.Register), // currently while we test auth guard
      },
    ],
  },
];
