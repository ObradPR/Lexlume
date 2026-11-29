import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from "@angular/forms";
import { RouterLink } from "@angular/router";
import { ILoginDto } from "../../../_generated/interfaces";
import { AuthController } from "../../../_generated/services";
import { BaseValidation } from "../../../components/_base/base-validation";
import { ValidationDirective } from "../../../directives/validation.directive";
import { AuthService } from "../../../services/auth.service";
import { LoaderService } from "../../../services/loader.service";
import { ToastService } from "../../../services/toast.service";

@Component({
  selector: "app-log-in",
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterLink, ValidationDirective],
  templateUrl: "./log-in.html",
})
export class LogIn extends BaseValidation implements OnInit {
  form: FormGroup;

  showPassword = false;

  constructor(
    private fb: FormBuilder,

    private loaderService: LoaderService,
    private authService: AuthService,
    private toastService: ToastService,

    private authController: AuthController,
  ) {
    super();
  }

  ngOnInit(): void {
    this.formInit();
  }

  private formInit() {
    this.form = this.fb.group({
      username: [""],
      password: [""],
    });
  }

  onLogin() {
    this.loaderService.showPageLoader();

    const data: ILoginDto = this.form.value;

    this.authController
      .LogIn(data)
      .toPromise()
      .then((_) => {
        if (_?.isSuccess) this.authService.onSuccessfullAuthentication();
      })
      .catch((ex) => {
        this.toastService.warning();
        this.setErrors(ex);
      })
      .finally(() => this.loaderService.hidePageLoader());
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
}
