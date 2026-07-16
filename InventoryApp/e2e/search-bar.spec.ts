import { test, expect } from '@playwright/test';
import { mockBackend } from './fixtures/mock-backend';

test.describe('SearchBar', () => {
  test.beforeEach(async ({ page }) => {
    await mockBackend(page);
  });

  test('submitting a query from the home route navigates to /search and returns results', async ({
    page,
  }) => {
    await page.goto('/');

    await page.locator('select[name="searchType"]').selectOption('all');
    await page.locator('input[name="searchQuery"]').fill('glucose');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/search\?q=glucose&type=all/);
    await expect(page.locator('.search-query')).toHaveText('"glucose"');
    await expect(page.locator('.result-count')).toContainText('1 result found');
    await expect(page.locator('.result-card')).toHaveCount(1);
    await expect(page.locator('.result-card__name')).toHaveText('Glucose');
  });

  test('submitting a query from a non-home route still routes to /search with matches', async ({
    page,
  }) => {
    await page.goto('/inventory');

    await page.locator('input[name="searchQuery"]').fill('calcium');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/search\?q=calcium&type=all/);
    await expect(page.locator('.result-card')).toHaveCount(1);
    await expect(page.locator('.result-card__name')).toHaveText('Calcium');
  });

  test('search spans all departments, not just the current one', async ({ page }) => {
    await page.goto('/');

    await page.locator('input[name="searchQuery"]').fill('coverslips');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/search\?q=coverslips&type=all/);
    await expect(page.locator('.result-card')).toHaveCount(1);
    await expect(page.locator('.meta-badge--dept')).toContainText('Hematology');
  });

  test('selecting a search type filter is reflected in the query params and results label', async ({
    page,
  }) => {
    await page.goto('/');

    await page.locator('select[name="searchType"]').selectOption('lot');
    await page.locator('input[name="searchQuery"]').fill('GLU-1001');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/search\?q=GLU-1001&type=lot/);
    await expect(page.locator('.search-filter-label')).toContainText('Lot Number');
    await expect(page.locator('.result-card__name')).toHaveText('Glucose');
  });

  test('a query with no matches shows the empty state instead of results', async ({ page }) => {
    await page.goto('/');

    await page.locator('input[name="searchQuery"]').fill('zzznotarealitem');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/search\?q=zzznotarealitem&type=all/);
    await expect(page.locator('.search-empty')).toBeVisible();
    await expect(page.locator('.result-card')).toHaveCount(0);
  });

  test('submitting an empty query does not navigate away from the current route', async ({
    page,
  }) => {
    await page.goto('/inventory');

    await page.locator('input[name="searchQuery"]').fill('   ');
    await page.locator('.desktop button.search-btn').click();

    await expect(page).toHaveURL(/\/inventory$/);
  });
});
