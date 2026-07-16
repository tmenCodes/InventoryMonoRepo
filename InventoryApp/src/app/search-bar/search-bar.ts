import { Component, ElementRef, HostListener } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NAV_ITEMS, NAV_LOGIN_ITEM } from '../shared/nav-items';

// Loaded globally via the "scripts" entry in angular.json
// (node_modules/bootstrap/dist/js/bootstrap.bundle.min.js), not imported as
// an ES module — declared here only so TS knows the global exists.
declare const bootstrap: any;

@Component({
  selector: 'app-search-bar',
  imports: [RouterLink, RouterLinkActive, FormsModule, CommonModule],
  templateUrl: './search-bar.html',
  styleUrl: './search-bar.css',
})
export class SearchBar {
  readonly navItems = NAV_ITEMS;
  readonly loginItem = NAV_LOGIN_ITEM;

  searchQuery: string = '';
  searchType: string = 'all';
  isFocused = false;

  constructor(
    private readonly _router: Router,
    private readonly _elementRef: ElementRef<HTMLElement>
  ) {}

  // Bootstrap's collapse-based mobile menu has no built-in backdrop, so a
  // click outside it doesn't close it. Close it manually, but ignore clicks
  // on the toggler button itself — it already opens/closes the collapse.
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const host = this._elementRef.nativeElement;
    const mobileMenu = host.querySelector<HTMLElement>('#navbarMobile');
    if (!mobileMenu || !mobileMenu.classList.contains('show')) {
      return;
    }

    const target = event.target as Node;
    const toggler = host.querySelector('.navbar-expand-lg .navbar-toggler');
    if (mobileMenu.contains(target) || toggler?.contains(target)) {
      return;
    }

    this.closeMobileMenu();
  }

  // Bound to (click) on the mobile nav-link list so picking a destination
  // also collapses the menu, instead of leaving it open over the new page.
  closeMobileMenu(): void {
    const mobileMenu = this._elementRef.nativeElement.querySelector<HTMLElement>('#navbarMobile');
    if (mobileMenu && typeof bootstrap !== 'undefined') {
      bootstrap.Collapse.getOrCreateInstance(mobileMenu, { toggle: false }).hide();
    }
  }

  get isSearchActive(): boolean {
    return this.isFocused || this.searchQuery.trim().length > 0;
  }

  onSearchFocus(): void {
    this.isFocused = true;
  }

  onSearchBlur(): void {
    this.isFocused = false;
  }

  onSearchQueryChange(value: string): void {
    this.searchQuery = value.replace(/^\s+/, '');
  }

  get searchPlaceholder(): string {
    const map: Record<string, string> = {
      all: 'Search by Name, Lot #, or ID',
      name: 'Search by Display Name',
      lot: 'Search by Lot Number',
      id: 'Search by Item ID',
    };
    return map[this.searchType] ?? 'Search items…';
  }

  onSearch(): void {
    const query = this.searchQuery.trim();
    if (!query) return;
    this._router.navigate(['/search'], {
      queryParams: { q: query, type: this.searchType },
    });
    this.searchQuery = '';
  }
}
