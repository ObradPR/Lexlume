import { CommonModule, NgClass } from "@angular/common";
import { Component, effect, OnInit, Provider } from "@angular/core";
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from "@angular/forms";
import { Paginator, PaginatorState } from "primeng/paginator";
import {
  IGermanVocabularyDto,
  IPagingResult,
  IVocabularySearchOptions,
} from "../../../../_generated/interfaces";
import { LoaderService } from "../../../../services/loader.service";
import { ToastService } from "../../../../services/toast.service";
import { debounceTime, distinctUntilChanged } from "rxjs";
import { EnumNamePipe } from "../../../../pipes/enum-name.pipe";
import { Providers } from "../../../../_generated/providers";
import { GermanVocabularyController } from "../../../../_generated/services";

@Component({
  selector: "app-admin-vocabulary-german",
  imports: [CommonModule, NgClass, FormsModule, ReactiveFormsModule, Paginator, EnumNamePipe],
  templateUrl: "./admin-vocabulary-german.html",
  styleUrl: "./admin-vocabulary-german.css",
})
export class AdminVocabularyGerman implements OnInit {
  form: FormGroup<any>;
  vocabulary: IPagingResult<IGermanVocabularyDto> = {
    data: [],
    total: 0,
  };

  first = 0;
  rows = 13;

  constructor(
    private fb: FormBuilder,

    private loaderService: LoaderService,
    private toastService: ToastService,
    protected providers: Providers,
    // protected modalService: ModalService,

    private vocabularyController: GermanVocabularyController,
  ) {
    effect(
      () => {
        // this.modalService.reloadSignal();
        this.getVocabulary(this.first, this.rows);
      },
      { allowSignalWrites: true },
    );
  }

  ngOnInit(): void {
    this.formInit();
    this.setupFilterListener();
  }

  private formInit() {
    this.form = this.fb.group({
      id: [],
      filter: [],
      partOfSpeechId: [],
      wordTypeId: [],
      levelId: [],
    });
  }

  // events

  onPageChange(event: PaginatorState) {
    this.first = event.first ?? this.first;
    this.rows = event.rows ?? this.rows;
    this.getVocabulary(this.first, this.rows);
  }

  // methods

  private getVocabulary(skip: number, take: number) {
    this.loaderService.showPageLoader();

    const options = {
      ...this.form.value,
      take,
      skip,
      sortingOptions: [{ field: "Word", dir: "asc" }],
    } as IVocabularySearchOptions;

    this.vocabularyController
      .AdminSearch(options)
      .toPromise()
      .then((_) => {
        if (_?.isSuccess) {
          this.vocabulary = _.data;
        }
      })
      .catch((ex) => {
        this.toastService.danger();
        throw ex;
      })
      .finally(() => this.loaderService.hidePageLoader());
  }

  setupFilterListener() {
    this.form.valueChanges.pipe(debounceTime(300), distinctUntilChanged()).subscribe((value) => {
      this.first = 0;
      this.getVocabulary(this.first, this.rows);
    });
  }

  onEditVocabulary(word: IGermanVocabularyDto) {
    // const ok = window.confirm(`Are you sure you want to edit existing word?`);

    // if (!ok) return;

    // this.modalService.showAdminVocabularyEditModal(word);
  }
}
