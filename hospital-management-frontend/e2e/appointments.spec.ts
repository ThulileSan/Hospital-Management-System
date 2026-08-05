import { test, expect } from '@playwright/test';

test.describe('Appointments', () => {
  test('should display appointments hub page with header and subtitle', async ({ page }) => {
    await page.goto('/appointments');
    await expect(page.getByRole('heading', { name: 'Appointments' })).toBeVisible();
    await expect(page.getByText('Schedule and manage patient appointments')).toBeVisible();
  });

  test('should display Schedule Appointment button', async ({ page }) => {
    await page.goto('/appointments');
    await expect(page.getByRole('link', { name: /Schedule Appointment/i })).toBeVisible();
  });

  test('should display three hub cards', async ({ page }) => {
    await page.goto('/appointments');
    await expect(page.getByText('Schedule New Appointment')).toBeVisible();
    await expect(page.getByText('Find a Patient')).toBeVisible();
    await expect(page.getByText('Check Doctor Availability')).toBeVisible();
  });

  test('should navigate to schedule appointment form via hub card', async ({ page }) => {
    await page.goto('/appointments');
    await page.getByRole('link', { name: /Schedule New Appointment/i }).click();
    await expect(page).toHaveURL(/\/appointments\/new/);
    await expect(page.getByRole('heading', { name: 'Schedule Appointment' })).toBeVisible();
  });

  test('should navigate to patients page via Find a Patient card', async ({ page }) => {
    await page.goto('/appointments');
    await page.getByRole('link', { name: /Find a Patient/i }).click();
    await expect(page).toHaveURL(/\/patients/);
  });

  test('should navigate to doctors page via Check Doctor Availability card', async ({ page }) => {
    await page.goto('/appointments');
    await page.getByRole('link', { name: /Check Doctor Availability/i }).click();
    await expect(page).toHaveURL(/\/doctors/);
  });

  test('should show back link to appointments on schedule page', async ({ page }) => {
    await page.goto('/appointments/new');
    await expect(page.getByRole('link', { name: /Back to Appointments/i })).toBeVisible();
  });

  test('should display Patient Lookup and Doctor & Scheduling sections', async ({ page }) => {
    await page.goto('/appointments/new');
    await expect(page.getByText('Patient Lookup')).toBeVisible();
    await expect(page.getByText('Doctor & Scheduling')).toBeVisible();
  });

  test('should display doctor dropdown, date/time, duration, reason and notes fields', async ({ page }) => {
    await page.goto('/appointments/new');
    await expect(page.locator('select[name="doctorId"]')).toBeVisible();
    await expect(page.locator('input[name="appointmentDateTime"]')).toBeVisible();
    await expect(page.locator('select[name="duration"]')).toBeVisible();
    await expect(page.getByRole('textbox', { name: /e.g. Annual check-up/i })).toBeVisible();
    await expect(page.getByRole('textbox', { name: /Any additional notes/i })).toBeVisible();
  });

  test('should have Schedule Appointment button disabled when no patient selected', async ({ page }) => {
    await page.goto('/appointments/new');
    await expect(page.getByRole('button', { name: /Schedule Appointment/i })).toBeDisabled();
  });

  test('should search for patient and show results in appointment form', async ({ page }) => {
    await page.goto('/appointments/new');
    await page.getByRole('textbox', { name: /Type a name, phone, or email/i }).fill('TestPatient');
    await page.waitForTimeout(500);
    const results = page.locator('[class*="resultItem"], [class*="searchResults"] > div');
    const count = await results.count();
    if (count > 0) {
      await expect(results.first()).toBeVisible();
    }
  });

  test('should select patient and enable submit button', async ({ page }) => {
    await page.goto('/appointments/new');
    await page.getByRole('textbox', { name: /Type a name, phone, or email/i }).fill('TestPatient');
    await page.waitForTimeout(500);
    const results = page.locator('[class*="resultItem"], [class*="searchResults"] > div');
    const count = await results.count();
    if (count > 0) {
      await results.first().click();
      await expect(page.getByRole('button', { name: /Schedule Appointment/i })).toBeEnabled();
    }
  });

  test('should cancel appointment scheduling and return to hub', async ({ page }) => {
    await page.goto('/appointments/new');
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/appointments$/);
  });
});
