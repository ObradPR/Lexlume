import { Injectable, signal } from "@angular/core";
import { Constants } from "../constants";

export enum ToastType {
  Success = "success",
  Warning = "warning",
  Danger = "danger",
  Info = "info",
}

export interface ToastMessage {
  id: string;
  message: string;
  type: ToastType;
  isLeaving?: boolean;
}

@Injectable({
  providedIn: "root",
})
export class ToastService {
  private readonly _toasts = signal<ToastMessage[]>([]);
  readonly toasts = this._toasts.asReadonly();

  private readonly _queue: ToastMessage[] = [];

  private readonly MAX_VISIBLE_TOASTS = 3;
  private readonly TOAST_DURATION = 2000;

  // methods

  private show(message: string, type: ToastType): void {
    const toast: ToastMessage = {
      id: crypto.randomUUID(),
      message,
      type,
    };

    if (this._toasts().length < this.MAX_VISIBLE_TOASTS) {
      this.addToast(toast);
    } else {
      this._queue.push(toast);
    }
  }

  private addToast(toast: ToastMessage): void {
    this._toasts.update((toasts) => [...toasts, toast]);

    setTimeout(() => {
      this.removeToast(toast.id);
    }, this.TOAST_DURATION);
  }

  private removeToast(id: string): void {
    this._toasts.update((toasts) =>
      toasts.map((toast) => (toast.id === id ? { ...toast, isLeaving: true } : toast)),
    );

    setTimeout(() => {
      this._toasts.update((toasts) => toasts.filter((toast) => toast.id !== id));

      const nextToast = this._queue.shift();

      if (nextToast) {
        this.addToast(nextToast);
      }
    }, 200);
  }

  // methods - general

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
