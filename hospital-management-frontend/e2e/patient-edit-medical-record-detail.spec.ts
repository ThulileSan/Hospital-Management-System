import { test, expect } from '@playwright/test';

test.describe('Patient Edit', () => {
  test('should display edit button on patient detail page', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await expect(page.getByRole('link', { name: /Edit/i })).toBeVisible();
  });

  test('should navigate to edit page from patient detail', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    const editLink = page.getByRole('link', { name: /Edit/i });
    const href = await editLink.getAttribute('href');
    await editLink.click();
    await expect(page).toHaveURL(href!);
  });

  test('should display edit form with pre-filled data', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await page.getByRole('link', { name: /Edit/i }).click();
    await expect(page.getByRole('heading', { name: 'Edit Patient' })).toBeVisible();
    await expect(page.getByText('Update patient information')).toBeVisible();
    await expect(page.locator('input[name="firstName"]')).not.toBeEmpty();
    await expect(page.locator('input[name="lastName"]')).not.toBeEmpty();
  });

  test('should show form sections: Personal Details, Contact Information, Emergency Contact', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await page.getByRole('link', { name: /Edit/i }).click();
    await expect(page.getByText('Personal Details')).toBeVisible();
    await expect(page.getByText('Contact Information')).toBeVisible();
    await expect(page.getByText('Emergency Contact')).toBeVisible();
    await expect(page.getByText('Patient Status')).toBeVisible();
  });

  test('should show back link to patient detail', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await page.getByRole('link', { name: /Edit/i }).click();
    await expect(page.getByRole('link', { name: /Back to Patient/i })).toBeVisible();
  });

  test('should cancel edit and return to patient detail', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await page.getByRole('link', { name: /Edit/i }).click();
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/patients\/\d+$/);
  });

  test('should save changes and show toast notification', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await page.getByRole('link', { name: /Edit/i }).click();
    await page.locator('input[name="firstName"]').fill('UpdatedName');
    await page.getByRole('button', { name: /Save Changes/i }).click();
    await expect(page).toHaveURL(/\/patients\/\d+$/);
    await expect(page.getByText('Patient updated successfully')).toBeVisible({ timeout: 5000 });
  });
});

test.describe('Medical Record Detail', () => {
  test('should display medical record detail page with clinical info', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    const recordLink = page.locator('main').locator('a[href^="/medical-records/"]').first();
    const hasRecords = await recordLink.count();
    if (hasRecords > 0) {
      await recordLink.click();
      await expect(page.getByText(/Medical Record #/)).toBeVisible();
      await expect(page.getByText('Clinical Information')).toBeVisible();
      await expect(page.getByText('Diagnosis')).toBeVisible();
      await expect(page.getByText('Treatment')).toBeVisible();
      await expect(page.getByText('Patient Vitals')).toBeVisible();
    }
  });

  test('should show patient and doctor links on record detail', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    const recordLink = page.locator('main').locator('a[href^="/medical-records/"]').first();
    const hasRecords = await recordLink.count();
    if (hasRecords > 0) {
      await recordLink.click();
      await expect(page.locator('main').getByText('Patient')).toBeVisible();
      await expect(page.locator('main').getByText('Doctor')).toBeVisible();
    }
  });

  test('should show back link to medical records', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    const recordLink = page.locator('main').locator('a[href^="/medical-records/"]').first();
    const hasRecords = await recordLink.count();
    if (hasRecords > 0) {
      await recordLink.click();
      await expect(page.getByRole('link', { name: /Back to Medical Records/i })).toBeVisible();
    }
  });

  test('should navigate to record detail from patient timeline', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    const recordLink = page.locator('main').locator('a[href^="/medical-records/"]').first();
    const hasRecords = await recordLink.count();
    if (hasRecords > 0) {
      const href = await recordLink.getAttribute('href');
      await recordLink.click();
      await expect(page).toHaveURL(href!);
    }
  });
});

test.describe('Toast Notifications', () => {
  test('should show success toast on patient registration', async ({ page }) => {
    const suffix = String(Date.now()).slice(-6);
    await page.goto('/patients/new');
    await page.locator('input[name="firstName"]').fill(`Toast${suffix}`);
    await page.locator('input[name="lastName"]').fill('Patient');
    await page.locator('input[name="dateOfBirth"]').fill('1990-06-15');
    await page.locator('select[name="gender"]').selectOption('Male');
    await page.locator('select[name="bloodType"]').selectOption('O+');
    await page.getByRole('button', { name: /Register Patient/i }).click();
    await expect(page).toHaveURL(/\/patients$/);
    await expect(page.getByText('Patient registered successfully')).toBeVisible({ timeout: 5000 });
  });

  test('should show success toast on department creation', async ({ page }) => {
    const suffix = String(Date.now()).slice(-6);
    await page.goto('/departments/new');
    await page.locator('input[name="name"]').fill(`ToastDept${suffix}`);
    await page.locator('input[name="location"]').fill('Building Z');
    await page.locator('textarea[name="description"]').fill('Test department for toast');
    await page.getByRole('button', { name: /Add Department/i }).click();
    await expect(page).toHaveURL(/\/departments$/, { timeout: 10000 });
    await expect(page.getByText('Department created successfully')).toBeVisible({ timeout: 5000 });
  });
});
