import { NgClass } from "@angular/common";
import { Component } from "@angular/core";
import { AdminVocabulary } from "./admin-vocabulary/admin-vocabulary";

@Component({
  selector: "app-admin",
  imports: [NgClass, AdminVocabulary],
  templateUrl: "./admin.html",
  styleUrl: "./admin.css",
})
export class Admin {
  selectedTab: number = 1;
  tabs = [
    {
      label: "Users",
      iconClass: "fa-solid fa-users",
    },
    {
      label: "Vocabulary",
      iconClass: "fa-solid fa-book-open",
    },
  ];

  // events

  onSelectTab = (idx: number) => (this.selectedTab = idx);
}
