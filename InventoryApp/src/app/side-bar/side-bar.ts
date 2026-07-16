import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NAV_ITEMS, NAV_LOGIN_ITEM } from '../shared/nav-items';

@Component({
  selector: 'app-side-bar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './side-bar.html',
  styleUrl: './side-bar.css',
})
export class SideBar {
  readonly mainItems = NAV_ITEMS.filter((item) => item.section === 'main');
  readonly systemItems = NAV_ITEMS.filter((item) => item.section === 'system');
  readonly loginItem = NAV_LOGIN_ITEM;
}
