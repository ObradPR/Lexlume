import { Injectable, signal } from "@angular/core";
import { Constants } from "../constants";

export enum ToastType {
  Success = "success",
  Warning = "warning",
  Danger = "danger",
  Info = "info",
}

export interface ToastMessage {
  message: string;
  type: ToastType;
}

@Injectable({
  providedIn: "root",
})
export class ToastService {
  private readonly _toast = signal<ToastMessage | null>(null);

  readonly toast = this._toast.asReadonly();

  private show(message: string, type: ToastType = ToastType.Info): void {
    this._toast.set({ message, type });

    setTimeout(() => {
      this._toast.set(null);
    }, 2000);
  }

  success(message?: string): void {
    this.show(message || Constants.SUCCESS_MESSAGE, ToastType.Success);
  }

  warning(message?: string): void {
    this.show(message || Constants.WARNING_MESSAGE, ToastType.Warning);
  }

  danger(message?: string): void {
    this.show(message || Constants.DANGER_MESSAGE, ToastType.Danger);
  }

  info(message?: string): void {
    this.show(message || Constants.INFO_MESSAGE, ToastType.Info);
  }
}
