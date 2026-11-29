import { ChangeDetectorRef, Component, inject, signal } from "@angular/core";

@Component({
  selector: "app-base-validation",
  imports: [],
  template: "",
})
export abstract class BaseValidation {
  errors = signal<Record<string, string>>({});

  protected setErrors(ex: any): void {
    const validationErrors = ex?.error?.errors;

    if (!validationErrors?.length) return;

    const errors: Record<string, string> = {};

    for (const err of validationErrors) {
      errors[err.key] = err.value;
    }

    this.errors.set(errors);
  }

  protected cleanErrors(): void {
    this.errors.set({});
  }
}
