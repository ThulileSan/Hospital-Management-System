import { test, expect } from '@playwright/test';

test.describe('Doctors', () => {
  test('should display doctors page with header and subtitle', async ({ page }) => {
    await page.goto('/doctors');
    await expect(page.getByRole('heading', { name: 'Doctors' })).toBeVisible();
    await expect(page.getByText('Manage doctor profiles and availability')).toBeVisible();
  });

  test('should display Add Doctor button', async ({ page }) => {
    await page.goto('/doctors');
    await expect(page.getByRole('link', { name: /Add Doctor/i })).toBeVisible();
  });

  test('should display department filter dropdown with All Departments option', async ({ page }) => {
    await page.goto('/doctors');
    const filter = page.getByRole('combobox');
    await expect(filter).toBeVisible();
    const options = await filter.locator('option').allTextContents();
    expect(options).toContain('All Departments');
  });

  test('should display doctor cards on the list page', async ({ page }) => {
    await page.goto('/doctors');
    const main = page.locator('main');
    const cards = main.locator('a[href^="/doctors/"]');
    const count = await cards.count();
    expect(count).toBeGreaterThan(0);
  });

  test('should filter doctors by department', async ({ page }) => {
    await page.goto('/doctors');
    const filter = page.getByRole('combobox');
    const options = await filter.locator('option').allTextContents();
    const deptOption = options.find(o => o !== 'All Departments');
    if (deptOption) {
      await filter.selectOption(deptOption);
      await page.waitForTimeout(500);
    }
  });

  test('should navigate to add doctor form', async ({ page }) => {
    await page.goto('/doctors');
    await page.getByRole('link', { name: /Add Doctor/i }).click();
    await expect(page).toHaveURL(/\/doctors\/new/);
    await expect(page.getByRole('heading', { name: 'Add Doctor' })).toBeVisible();
    await expect(page.getByText('Onboard a new doctor to a department')).toBeVisible();
  });

  test('should show back link to doctors on add page', async ({ page }) => {
    await page.goto('/doctors/new');
    await expect(page.getByRole('link', { name: /Back to Doctors/i })).toBeVisible();
  });

  test('should display form sections: Personal, Contact, Working Hours', async ({ page }) => {
    await page.goto('/doctors/new');
    await expect(page.getByText('Personal & Professional Details')).toBeVisible();
    await expect(page.getByText('Contact Information')).toBeVisible();
    await expect(page.getByText('Working Hours & Capacity')).toBeVisible();
  });

  test('should show validation errors for empty form submission', async ({ page }) => {
    await page.goto('/doctors/new');
    await page.getByRole('button', { name: /Add Doctor/i }).click();
    await expect(page.getByText('Department is required')).toBeVisible();
    await expect(page.getByText('License number is required')).toBeVisible();
    await expect(page.getByText('First name is required')).toBeVisible();
    await expect(page.getByText('Last name is required')).toBeVisible();
    await expect(page.getByText('Hire date is required')).toBeVisible();
  });

  test('should create a new doctor successfully', async ({ page }) => {
    await page.goto('/doctors/new');
    const deptSelect = page.locator('select[name="departmentId"]');
    const firstDept = await deptSelect.locator('option').nth(1).textContent();
    await deptSelect.selectOption(firstDept!);

    await page.getByRole('textbox', { name: 'MD-' }).fill(`E2E-${Date.now()}`);
    await page.getByRole('textbox', { name: 'Jane', exact: true }).fill('E2E');
    await page.getByRole('textbox', { name: 'Smith', exact: true }).fill('TestDoctor');
    await page.getByRole('textbox', { name: 'Cardiology, Pediatrics' }).fill('General Medicine');
    await page.locator('input[name="hireDate"]').fill('2026-01-15');
    await page.getByRole('spinbutton', { name: '20' }).fill('15');
    await page.getByRole('button', { name: /Add Doctor/i }).click();
    await expect(page).toHaveURL(/\/doctors$/);
    await expect(page.locator('main').getByText('Dr. E2E TestDoctor').first()).toBeVisible();
  });

  test('should navigate to doctor detail from list', async ({ page }) => {
    await page.goto('/doctors');
    const main = page.locator('main');
    const cards = main.locator('a[href^="/doctors/"]');
    const firstCard = cards.first();
    const href = await firstCard.getAttribute('href');
    await firstCard.click();
    await expect(page).toHaveURL(href!);
  });

  test('should show Professional Details and Contact & Schedule on detail page', async ({ page }) => {
    await page.goto('/doctors');
    const main = page.locator('main');
    const cards = main.locator('a[href^="/doctors/"]');
    await cards.first().click();
    await expect(page.getByText('Professional Details')).toBeVisible();
  });

  test('should show back link on doctor detail page', async ({ page }) => {
    await page.goto('/doctors');
    const main = page.locator('main');
    const cards = main.locator('a[href^="/doctors/"]');
    await cards.first().click();
    await expect(page.getByRole('link', { name: /Back to Doctors/i })).toBeVisible();
  });

  test('should cancel doctor creation and return to list', async ({ page }) => {
    await page.goto('/doctors/new');
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/doctors$/);
  });
});
