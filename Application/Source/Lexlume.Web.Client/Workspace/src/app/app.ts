import { Component } from "@angular/core";
import { RouterOutlet } from "@angular/router";
import { PageLoader } from "./components/page-loader/page-loader";

@Component({
  selector: "app-root",
  imports: [RouterOutlet, PageLoader],
  templateUrl: "./app.html",
  styleUrl: "./app.css",
})
export class App {}
