import { Component } from "@angular/core";
import { RouterOutlet } from "@angular/router";
import { PageLoader } from "./components/page-loader/page-loader";
import { Toast } from "./components/toast/toast";

@Component({
  selector: "app-root",
  imports: [RouterOutlet, PageLoader, Toast],
  templateUrl: "./app.html",
  styleUrl: "./app.css",
})
export class App {}
