import { Routes } from "@angular/router";
import { RouteConstants } from "./constants";
import { authGuard } from "./guards/auth.guard";
import { adminGuard } from "./guards/admin.guard";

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
  {
    path: RouteConstants.ROUTE_ADMIN,
    title: RouteConstants.TITLE_ADMIN,
    loadComponent: () => import("./pages/admin/admin").then((_) => _.Admin),
    canActivate: [authGuard, adminGuard],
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
        loadComponent: () => import("./pages/auth/log-in/log-in").then((_) => _.LogIn),
      },
    ],
  },

  ///
  /// Error Pages
  ///
  {
    path: RouteConstants.ROUTE_NOT_FOUND,
    title: RouteConstants.TITLE_NOT_FOUND,
    loadComponent: () => import("./pages/error/not-found").then((_) => _.NotFound),
  },
  {
    path: RouteConstants.ROUTE_UNAUTHORIZED,
    title: RouteConstants.TITLE_UNAUTHORIZED,
    loadComponent: () => import("./pages/error/unauthorized").then((_) => _.Unauthorized),
  },
  {
    path: "**",
    redirectTo: RouteConstants.ROUTE_NOT_FOUND,
    pathMatch: "full",
  },
];
