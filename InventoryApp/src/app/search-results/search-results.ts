import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Observable, of, switchMap } from 'rxjs';
import { DataAccessService, SearchResultItem } from '../services/data-access.service';
import { HttpRequestState } from '../shared/http/http-request-state';

@Component({
  selector: 'app-search-results',
  imports: [CommonModule],
  templateUrl: './search-results.html',
  styleUrl: './search-results.css',
})
export class SearchResults {
  private readonly _route = inject(ActivatedRoute);
  private readonly _dataAccess = inject(DataAccessService);

  query$: Observable<string> = this._route.queryParamMap.pipe(
    switchMap((params) => of(params.get('q') ?? ''))
  );

  type$: Observable<string> = this._route.queryParamMap.pipe(
    switchMap((params) => of(params.get('type') ?? 'all'))
  );

  results$: Observable<HttpRequestState<SearchResultItem[]>> =
    this._route.queryParamMap.pipe(
      switchMap((params) => {
        const q = params.get('q') ?? '';
        const type = params.get('type') ?? 'all';
        return this._dataAccess.searchItems(q, type);
      })
    );

  readonly typeLabels: Record<string, string> = {
    all: 'All Fields',
    name: 'Name',
    lot: 'Lot Number',
    id: 'Item ID',
  };
}
