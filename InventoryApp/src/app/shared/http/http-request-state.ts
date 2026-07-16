import { HttpErrorResponse } from '@angular/common/http';

export interface HttpRequestState<T> {
  isLoading: boolean;
  error?: HttpErrorResponse | Error;
  value?: T;
}
