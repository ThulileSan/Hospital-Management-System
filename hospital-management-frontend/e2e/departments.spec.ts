import { test, expect } from '@playwright/test';

test.describe('Departments', () => {
  test('should display departments page with header and subtitle', async ({ page }) => {
    await page.goto('/departments');
    await expect(page.getByRole('heading', { name: 'Departments' })).toBeVisible();
    await expect(page.getByText('Hospital organizational units and staffing')).toBeVisible();
  });

  test('should display Add Department button', async ({ page }) => {
    await page.goto('/departments');
    await expect(page.getByRole('link', { name: /Add Department/i })).toBeVisible();
  });

  test('should navigate to add department form', async ({ page }) => {
    await page.goto('/departments');
    await page.getByRole('link', { name: /Add Department/i }).click();
    await expect(page).toHaveURL(/\/departments\/new/);
    await expect(page.getByRole('heading', { name: 'Add Department' })).toBeVisible();
    await expect(page.getByText('Create a new hospital department unit')).toBeVisible();
  });

  test('should show back link to departments on add page', async ({ page }) => {
    await page.goto('/departments/new');
    await expect(page.getByRole('link', { name: /Back to Departments/i })).toBeVisible();
  });

  test('should display Department Information section with form fields', async ({ page }) => {
    await page.goto('/departments/new');
    await expect(page.getByText('Department Information')).toBeVisible();
    await expect(page.getByText('Department Name')).toBeVisible();
    await expect(page.getByText('Location')).toBeVisible();
    await expect(page.getByText('Description')).toBeVisible();
  });

  test('should show validation errors for empty form submission', async ({ page }) => {
    await page.goto('/departments/new');
    await page.getByRole('button', { name: /Add Department/i }).click();
    await expect(page.getByText('Department name is required')).toBeVisible();
    await expect(page.getByText('Description is required')).toBeVisible();
    await expect(page.getByText('Location is required')).toBeVisible();
  });

  test('should create a new department successfully', async ({ page }) => {
    const deptName = `E2E Dept ${Date.now()}`;
    await page.goto('/departments/new');
    await page.getByRole('textbox', { name: 'e.g. Cardiology, Emergency' }).fill(deptName);
    await page.getByRole('textbox', { name: 'e.g. Building A, Floor 3, Room' }).fill('Building Z, Floor 1');
    await page.getByRole('textbox', { name: 'Brief description of the' }).fill('Department created by Playwright E2E test');
    await page.getByRole('button', { name: /Add Department/i }).click();
    await expect(page).toHaveURL(/\/departments$/);
    await expect(page.getByText(deptName)).toBeVisible();
  });

  test('should display department cards on list page', async ({ page }) => {
    await page.goto('/departments');
    const cards = page.locator('a[href^="/departments/"]').filter({ hasNotText: /Add Department/i });
    const count = await cards.count();
    expect(count).toBeGreaterThan(0);
    await expect(cards.first()).toBeVisible();
  });

  test('should navigate to department detail from list', async ({ page }) => {
    await page.goto('/departments');
    const cards = page.locator('a[href^="/departments/"]').filter({ hasNotText: /Add Department/i });
    const firstCard = cards.first();
    const href = await firstCard.getAttribute('href');
    await firstCard.click();
    await expect(page).toHaveURL(href!);
  });

  test('should show Department Details and Assigned Doctors sections on detail page', async ({ page }) => {
    await page.goto('/departments');
    const cards = page.locator('a[href^="/departments/"]').filter({ hasNotText: /Add Department/i });
    await cards.first().click();
    await expect(page.getByText('Department Details')).toBeVisible();
    await expect(page.getByText(/Assigned Doctors/)).toBeVisible();
  });

  test('should show back link on detail page', async ({ page }) => {
    await page.goto('/departments');
    const cards = page.locator('a[href^="/departments/"]').filter({ hasNotText: /Add Department/i });
    await cards.first().click();
    await expect(page.getByRole('link', { name: /Back to Departments/i })).toBeVisible();
  });

  test('should cancel department creation and return to list', async ({ page }) => {
    await page.goto('/departments/new');
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/departments$/);
  });

  test('should navigate back to departments via back link', async ({ page }) => {
    await page.goto('/departments');
    const cards = page.locator('a[href^="/departments/"]').filter({ hasNotText: /Add Department/i });
    await cards.first().click();
    await page.getByRole('link', { name: /Back to Departments/i }).click();
    await expect(page).toHaveURL(/\/departments$/);
  });
});
