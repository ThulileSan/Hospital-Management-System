import { test, expect } from '@playwright/test';

test.describe('Sidebar Navigation', () => {
  test('should display the MediCore brand', async ({ page }) => {
    await page.goto('/');
    const sidebar = page.locator('aside');
    await expect(sidebar.getByText('MediCore')).toBeVisible();
    await expect(sidebar.getByText('Hospital Management')).toBeVisible();
  });

  test('should display all 6 navigation items', async ({ page }) => {
    await page.goto('/');
    const sidebar = page.locator('aside');
    await expect(sidebar.getByRole('link', { name: 'Dashboard' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Patients' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Doctors' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Appointments' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Medical Records' })).toBeVisible();
    await expect(sidebar.getByRole('link', { name: 'Departments' })).toBeVisible();
  });

  test('should navigate to Patients via sidebar', async ({ page }) => {
    await page.goto('/');
    await page.locator('aside').getByRole('link', { name: 'Patients' }).click();
    await expect(page).toHaveURL(/\/patients/);
    await expect(page.getByRole('heading', { name: 'Patients' })).toBeVisible();
  });

  test('should navigate to Doctors via sidebar', async ({ page }) => {
    await page.goto('/');
    await page.locator('aside').getByRole('link', { name: 'Doctors' }).click();
    await expect(page).toHaveURL(/\/doctors/);
    await expect(page.getByRole('heading', { name: 'Doctors' })).toBeVisible();
  });

  test('should navigate to Appointments via sidebar', async ({ page }) => {
    await page.goto('/');
    await page.locator('aside').getByRole('link', { name: 'Appointments' }).click();
    await expect(page).toHaveURL(/\/appointments/);
    await expect(page.getByRole('heading', { name: 'Appointments' })).toBeVisible();
  });

  test('should navigate to Medical Records via sidebar', async ({ page }) => {
    await page.goto('/');
    await page.locator('aside').getByRole('link', { name: 'Medical Records' }).click();
    await expect(page).toHaveURL(/\/medical-records/);
    await expect(page.getByRole('heading', { name: 'Medical Records' })).toBeVisible();
  });

  test('should navigate to Departments via sidebar', async ({ page }) => {
    await page.goto('/');
    await page.locator('aside').getByRole('link', { name: 'Departments' }).click();
    await expect(page).toHaveURL(/\/departments/);
    await expect(page.getByRole('heading', { name: 'Departments' })).toBeVisible();
  });

  test('should highlight active nav item on dashboard', async ({ page }) => {
    await page.goto('/');
    const dashboardLink = page.locator('aside').getByRole('link', { name: 'Dashboard' });
    await expect(dashboardLink).toHaveClass(/active/);
  });

  test('should highlight active nav item on patients page', async ({ page }) => {
    await page.goto('/patients');
    const patientsLink = page.locator('aside').getByRole('link', { name: 'Patients' });
    await expect(patientsLink).toHaveClass(/active/);
  });

  test('should display version in footer', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('aside').getByText(/v1\.0\.0/)).toBeVisible();
  });
});
