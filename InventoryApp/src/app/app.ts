import { Component, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SideBar } from "./side-bar/side-bar";
import { SearchBar } from "./search-bar/search-bar";
import { InventoryService } from './services/inventory.service';
import { ToastContainer } from './shared/toast/toast-container';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, SideBar, SearchBar, ToastContainer],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = signal('InventoryApp');

  constructor(private readonly inventoryService: InventoryService) {}

  ngOnInit(): void {
    // Warm the department/items cache at boot so the Inventory route
    // doesn't pay the full load waterfall on first navigation.
    this.inventoryService.initialize();
  }
}
