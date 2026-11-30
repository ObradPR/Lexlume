import { Component } from "@angular/core";
import { Providers } from "../../../_generated/providers";
import { eLanguage } from "../../../_generated/enums";
import { AdminVocabularyGerman } from "./admin-vocabulary-german/admin-vocabulary-german";

@Component({
  selector: "app-admin-vocabulary",
  imports: [AdminVocabularyGerman],
  templateUrl: "./admin-vocabulary.html",
  styleUrl: "./admin-vocabulary.css",
})
export class AdminVocabulary {
  selectedLanguageId: number | null = null;
  languages = eLanguage;

  constructor(protected providers: Providers) {}

  onLanguageChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.selectedLanguageId = Number(value);
  }
}
