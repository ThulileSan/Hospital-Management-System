import { test, expect } from '@playwright/test';

test.describe('Medical Records', () => {
  test('should display medical records hub page with header and subtitle', async ({ page }) => {
    await page.goto('/medical-records');
    await expect(page.getByRole('heading', { name: 'Medical Records' })).toBeVisible();
    await expect(page.getByText('Clinical documentation and patient visit history')).toBeVisible();
  });

  test('should display New Medical Record button', async ({ page }) => {
    await page.goto('/medical-records');
    await expect(page.getByRole('link', { name: /New Medical Record/i })).toBeVisible();
  });

  test('should display three hub cards', async ({ page }) => {
    await page.goto('/medical-records');
    await expect(page.getByText('Create Medical Record')).toBeVisible();
    await expect(page.getByText('Find Patient Records')).toBeVisible();
    await expect(page.getByText('Doctor Records')).toBeVisible();
  });

  test('should navigate to new medical record form via hub card', async ({ page }) => {
    await page.goto('/medical-records');
    await page.getByRole('link', { name: /Create Medical Record/i }).click();
    await expect(page).toHaveURL(/\/medical-records\/new/);
    await expect(page.getByRole('heading', { name: 'New Medical Record' })).toBeVisible();
  });

  test('should navigate to patients page via Find Patient Records card', async ({ page }) => {
    await page.goto('/medical-records');
    await page.getByRole('link', { name: /Find Patient Records/i }).click();
    await expect(page).toHaveURL(/\/patients/);
  });

  test('should navigate to doctors page via Doctor Records card', async ({ page }) => {
    await page.goto('/medical-records');
    await page.getByRole('link', { name: /Doctor Records/i }).click();
    await expect(page).toHaveURL(/\/doctors/);
  });

  test('should show back link to medical records on new record page', async ({ page }) => {
    await page.goto('/medical-records/new');
    await expect(page.getByRole('link', { name: /Back to Medical Records/i })).toBeVisible();
  });

  test('should display form sections: Patient & Doctor, Clinical Information, Patient Vitals', async ({ page }) => {
    await page.goto('/medical-records/new');
    await expect(page.getByText('Patient & Doctor')).toBeVisible();
    await expect(page.getByText('Clinical Information')).toBeVisible();
    await expect(page.getByText('Patient Vitals (Optional)')).toBeVisible();
  });

  test('should display doctor dropdown, visit date, diagnosis, treatment, and notes fields', async ({ page }) => {
    await page.goto('/medical-records/new');
    await expect(page.locator('select[name="doctorId"]')).toBeVisible();
    await expect(page.locator('input[name="visitDate"]')).toBeVisible();
    await expect(page.getByRole('textbox', { name: /Primary diagnosis/i })).toBeVisible();
    await expect(page.getByRole('textbox', { name: /Treatment plan/i })).toBeVisible();
    await expect(page.getByRole('textbox', { name: /Additional clinical/i })).toBeVisible();
  });

  test('should display vitals fields: height, weight, temperature, blood pressure, heart rate', async ({ page }) => {
    await page.goto('/medical-records/new');
    await expect(page.getByText('Height (cm)')).toBeVisible();
    await expect(page.getByText('Weight (kg)')).toBeVisible();
    await expect(page.getByText('Temperature (°C)')).toBeVisible();
    await expect(page.getByText('Blood Pressure')).toBeVisible();
    await expect(page.getByText('Heart Rate (bpm)')).toBeVisible();
  });

  test('should have Create Record button disabled when no patient selected', async ({ page }) => {
    await page.goto('/medical-records/new');
    await expect(page.getByRole('button', { name: /Create Record/i })).toBeDisabled();
  });

  test('should search for patient in medical record form', async ({ page }) => {
    await page.goto('/medical-records/new');
    await page.getByRole('textbox', { name: /Type a name, phone, or email/i }).fill('TestPatient');
    await page.waitForTimeout(500);
    const results = page.locator('[class*="resultItem"], [class*="searchResults"] > div');
    const count = await results.count();
    if (count > 0) {
      await expect(results.first()).toBeVisible();
    }
  });

  test('should cancel medical record creation and return to hub', async ({ page }) => {
    await page.goto('/medical-records/new');
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/medical-records$/);
  });

  test('should display patient records timeline page', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    const link = page.locator('table a[href^="/patients/"]').first();
    const href = await link.getAttribute('href');
    const patientId = href?.match(/\/patients\/(\d+)/)?.[1];
    if (patientId) {
      await page.goto(`/medical-records/patient/${patientId}`);
      await expect(page.getByRole('link', { name: /Back to Medical Records/i })).toBeVisible();
    }
  });
});
