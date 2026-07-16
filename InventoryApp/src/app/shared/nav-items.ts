export interface NavItem {
  path: string;
  label: string;
  icon: string;
  section: 'main' | 'system';
  exact?: boolean;
}

// Single source of truth for routed navigation — both the desktop sidebar
// and the mobile navbar menu render from this list, so adding a route only
// requires one edit instead of keeping two hand-written menus in sync.
export const NAV_ITEMS: NavItem[] = [
  { path: '/', label: 'Dashboard', icon: 'bi-grid-fill', section: 'main', exact: true },
  { path: '/inventory', label: 'Inventory', icon: 'bi-box-seam-fill', section: 'main' },
  { path: '/orders', label: 'Orders', icon: 'bi-cart-fill', section: 'main' },
  { path: '/create', label: 'Create Item', icon: 'bi-plus-circle-fill', section: 'main' },
  { path: '/recent', label: 'Recent', icon: 'bi-clock-history', section: 'main' },
  { path: '/modify', label: 'Modify', icon: 'bi-sliders', section: 'system' },
  { path: '/archive', label: 'Archive', icon: 'bi-archive-fill', section: 'system' },
];

export const NAV_LOGIN_ITEM: NavItem = {
  path: '/login',
  label: 'Log In',
  icon: 'bi-box-arrow-right',
  section: 'system',
};
