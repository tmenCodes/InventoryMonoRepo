import type { Page } from '@playwright/test';

const API_BASE = 'https://inventorymanagement.tonymdesigns.com/backend/api';

const CHEM_ID = 'e2e-chem-dept';
const HEME_ID = 'e2e-heme-dept';

function itemsLink(deptId: string) {
  return `${API_BASE}/Departments/${deptId}/Items`;
}

const departments = [
  {
    id: CHEM_ID,
    technicalName: 'Chemistry',
    displayName: 'Chemistry',
    links: [
      { rel: 'self', href: `${API_BASE}/Departments/${CHEM_ID}`, method: 'GET' },
      { rel: 'items', href: itemsLink(CHEM_ID), method: 'GET' },
      { rel: 'itemquantities', href: `${API_BASE}/Departments/${CHEM_ID}/ItemQuantities`, method: 'GET' },
      { rel: 'itemnotifications', href: `${API_BASE}/Departments/${CHEM_ID}/ItemNotifications`, method: 'GET' },
    ],
  },
  {
    id: HEME_ID,
    technicalName: 'Hematology',
    displayName: 'Hematology',
    links: [
      { rel: 'self', href: `${API_BASE}/Departments/${HEME_ID}`, method: 'GET' },
      { rel: 'items', href: itemsLink(HEME_ID), method: 'GET' },
      { rel: 'itemquantities', href: `${API_BASE}/Departments/${HEME_ID}/ItemQuantities`, method: 'GET' },
      { rel: 'itemnotifications', href: `${API_BASE}/Departments/${HEME_ID}/ItemNotifications`, method: 'GET' },
    ],
  },
];

function item(overrides: Record<string, unknown>) {
  return {
    technicalName: 'Item',
    displayName: 'Item',
    description: 'Item',
    lotNumber: 'LOT-0000',
    isCurrent: true,
    isNew: false,
    warning: 10,
    critical: 5,
    countPerShippingBox: 1,
    expirationDate: '2027-01-01T00:00:00',
    id: 'e2e-item-0000',
    links: [],
    ...overrides,
  };
}

const itemsByDept: Record<string, unknown[]> = {
  [CHEM_ID]: [
    item({
      id: 'e2e-item-glucose',
      technicalName: 'Glucose',
      displayName: 'Glucose',
      description: 'Glucose reagent',
      lotNumber: 'GLU-1001',
    }),
    item({
      id: 'e2e-item-calcium',
      technicalName: 'Calcium',
      displayName: 'Calcium',
      description: 'Calcium reagent',
      lotNumber: 'CAL-2002',
    }),
  ],
  [HEME_ID]: [
    item({
      id: 'e2e-item-coverslips',
      technicalName: 'Coverslips',
      displayName: 'Coverslips',
      description: 'Microscope coverslips',
      lotNumber: 'CVR-3003',
    }),
  ],
};

const itemQuantitiesByDept: Record<string, unknown[]> = {
  [CHEM_ID]: [],
  [HEME_ID]: [],
};

export async function mockBackend(page: Page): Promise<void> {
  await page.route(`${API_BASE}/Departments`, (route) => {
    if (route.request().method() !== 'GET') return route.continue();
    return route.fulfill({ json: { departments } });
  });

  for (const dept of departments) {
    await page.route(itemsLink(dept.id), (route) => {
      return route.fulfill({ json: { items: itemsByDept[dept.id] } });
    });

    await page.route(`${API_BASE}/Departments/${dept.id}/ItemQuantities`, (route) => {
      return route.fulfill({ json: { items: itemQuantitiesByDept[dept.id] } });
    });

    await page.route(`${API_BASE}/Departments/${dept.id}/ItemNotifications`, (route) => {
      return route.fulfill({ json: { itemNotificationProjections: [] } });
    });
  }
}
