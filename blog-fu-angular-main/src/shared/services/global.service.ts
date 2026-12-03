import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class GlobalService {
  /**
   * Global Loading
   */
  public isLoading: boolean = false;

  constructor() {}
}
