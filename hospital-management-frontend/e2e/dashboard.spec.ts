import { test, expect } from '@playwright/test';

test.describe('Dashboard Page', () => {
  test('should display dashboard with title and subtitle', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByRole('heading', { name: 'Dashboard' })).toBeVisible();
    await expect(page.getByText('Hospital Management System overview')).toBeVisible();
  });

  test('should display all four overview stat cards', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByText('Total Doctors')).toBeVisible();
    await expect(page.getByText('Total Departments')).toBeVisible();
    await expect(page.getByText('Available Doctors')).toBeVisible();
    await expect(page.getByText('Active Departments')).toBeVisible();
  });

  test('should display Quick Actions section', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByText('Quick Actions')).toBeVisible();
  });

  test('should display all four quick action links', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByRole('link', { name: /Register Patient/i })).toBeVisible();
    await expect(page.getByRole('link', { name: /Schedule Appointment/i })).toBeVisible();
    await expect(page.getByRole('link', { name: /Add Doctor/i })).toBeVisible();
    await expect(page.getByRole('link', { name: /Add Department/i })).toBeVisible();
  });

  test('should navigate to patient registration via quick action', async ({ page }) => {
    await page.goto('/');
    await page.getByRole('link', { name: /Register Patient/i }).click();
    await expect(page).toHaveURL(/\/patients\/new/);
    await expect(page.getByRole('heading', { name: 'Register Patient' })).toBeVisible();
  });

  test('should navigate to schedule appointment via quick action', async ({ page }) => {
    await page.goto('/');
    await page.getByRole('link', { name: /Schedule Appointment/i }).click();
    await expect(page).toHaveURL(/\/appointments\/new/);
    await expect(page.getByRole('heading', { name: 'Schedule Appointment' })).toBeVisible();
  });

  test('should navigate to add doctor via quick action', async ({ page }) => {
    await page.goto('/');
    await page.getByRole('link', { name: /Add Doctor/i }).click();
    await expect(page).toHaveURL(/\/doctors\/new/);
    await expect(page.getByRole('heading', { name: 'Add Doctor' })).toBeVisible();
  });

  test('should navigate to add department via quick action', async ({ page }) => {
    await page.goto('/');
    await page.getByRole('link', { name: /Add Department/i }).click();
    await expect(page).toHaveURL(/\/departments\/new/);
    await expect(page.getByRole('heading', { name: 'Add Department' })).toBeVisible();
  });
});
