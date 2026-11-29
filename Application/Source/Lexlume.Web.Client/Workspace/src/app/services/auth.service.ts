import { HttpErrorResponse } from "@angular/common/http";
import { computed, Injectable, signal } from "@angular/core";
import { Router } from "@angular/router";
import { catchError, finalize, map, Observable, of, tap, throwError } from "rxjs";
import { AuthController, UserController } from "../_generated/services";
import { RouteConstants } from "../constants";
import { LoaderService } from "./loader.service";
import { ToastService } from "./toast.service";
import { IAuthenticatedUserDto } from "../_generated/interfaces";

@Injectable({
  providedIn: "root",
})
export class AuthService {
  currentUserSource = signal<IAuthenticatedUserDto | null>(null);
  isAuthenticated = computed(() => !!this.currentUserSource());

  private hasLoadedCurrentUser = signal(false);

  constructor(
    private router: Router,
    private toastService: ToastService,
    private loaderService: LoaderService,

    private userController: UserController,
    private authController: AuthController,
  ) {}

  onSuccessfullAuthentication() {
    this.toastService.success("Successfully authenticated.");
    this.hasLoadedCurrentUser.set(false);
    this.router.navigateByUrl(RouteConstants.ROUTE_HOME);
  }

  loadCurrentUser(): Observable<IAuthenticatedUserDto | null> {
    if (this.hasLoadedCurrentUser()) {
      return of(this.currentUserSource());
    }

    this.loaderService.showPageLoader();
    return this.userController.GetCurrent().pipe(
      map((response) => {
        if (!response) {
          this.toastService.danger();
          throw new Error("Current user response was empty.");
        }

        return response.data;
      }),

      tap((user) => {
        this.currentUserSource.set(user);
        this.hasLoadedCurrentUser.set(true);
      }),

      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.currentUserSource.set(null);
          this.hasLoadedCurrentUser.set(true);

          return of(null);
        }

        return throwError(() => error);
      }),

      finalize(() => this.loaderService.hidePageLoader()),
    );
  }

  logout(): void {
    this.loaderService.showPageLoader();
    this.authController
      .LogOut()
      .toPromise()
      .then((_) => {
        this.currentUserSource.set(null);
        this.hasLoadedCurrentUser.set(true);

        this.router.navigateByUrl(`/${RouteConstants.ROUTE_AUTH}/${RouteConstants.ROUTE_LOG_IN}`);
      })
      .catch((ex) => {
        this.toastService.danger("Logout failed");
        console.error("Logout failed", ex);
      })
      .finally(() => this.loaderService.hidePageLoader());
  }
}
