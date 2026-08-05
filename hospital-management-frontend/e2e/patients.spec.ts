import { test, expect } from '@playwright/test';

test.describe('Patients', () => {
  test('should display patients page with header and subtitle', async ({ page }) => {
    await page.goto('/patients');
    await expect(page.getByRole('heading', { name: 'Patients' })).toBeVisible();
    await expect(page.getByText('Search and manage patient records')).toBeVisible();
  });

  test('should display Register Patient button', async ({ page }) => {
    await page.goto('/patients');
    await expect(page.getByRole('link', { name: /Register Patient/i })).toBeVisible();
  });

  test('should display search input and Search button', async ({ page }) => {
    await page.goto('/patients');
    await expect(page.getByRole('textbox', { name: /Search by name, phone, email/i })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Search' })).toBeVisible();
  });

  test('should show initial prompt to search for patients', async ({ page }) => {
    await page.goto('/patients');
    await expect(page.getByText('Enter a name, phone, or email above to find patients.')).toBeVisible();
  });

  test('should show no results message for non-matching search', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('nonexistentpatientxyz');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.getByText('No patients found matching your search.')).toBeVisible();
  });

  test('should navigate to patient registration form', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('link', { name: /Register Patient/i }).click();
    await expect(page).toHaveURL(/\/patients\/new/);
    await expect(page.getByRole('heading', { name: 'Register Patient' })).toBeVisible();
    await expect(page.getByText('Enroll a new patient into the system')).toBeVisible();
  });

  test('should show back link to patients on registration page', async ({ page }) => {
    await page.goto('/patients/new');
    await expect(page.getByRole('link', { name: /Back to Patients/i })).toBeVisible();
  });

  test('should display form sections: Personal Details, Contact, Emergency Contact', async ({ page }) => {
    await page.goto('/patients/new');
    await expect(page.getByText('Personal Details')).toBeVisible();
    await expect(page.getByText('Contact Information')).toBeVisible();
    await expect(page.getByText('Emergency Contact')).toBeVisible();
  });

  test('should show validation errors for empty form submission', async ({ page }) => {
    await page.goto('/patients/new');
    await page.getByRole('button', { name: /Register Patient/i }).click();
    await expect(page.getByText('First name is required')).toBeVisible();
    await expect(page.getByText('Last name is required')).toBeVisible();
    await expect(page.getByText('Date of birth is required')).toBeVisible();
    await expect(page.getByText('Gender is required')).toBeVisible();
  });

  test('should register a new patient successfully', async ({ page }) => {
    const suffix = String(Date.now()).slice(-6);
    await page.goto('/patients/new');
    await page.getByRole('textbox', { name: 'John', exact: true }).fill(`E2E${suffix}`);
    await page.getByRole('textbox', { name: 'Doe', exact: true }).fill('TestPatient');
    await page.locator('input[name="dateOfBirth"]').fill('1990-05-15');
    await page.locator('select[name="gender"]').selectOption('Male');
    await page.locator('select[name="bloodType"]').selectOption('O+');
    await page.getByRole('textbox', { name: 'e.g. Penicillin, Peanuts' }).fill('None');
    await page.getByRole('textbox', { name: '+1 555 000 0000' }).fill('+27 11 555 0199');
    await page.getByRole('textbox', { name: 'john.doe@email.com' }).fill(`e2e${suffix}@example.test`);
    await page.getByRole('textbox', { name: 'Main St, City, State' }).fill('456 Test Ave, Johannesburg');
    await page.getByRole('textbox', { name: 'Jane Doe' }).fill('Alex TestPatient');
    await page.getByRole('textbox', { name: '+1 555 000 0001' }).fill('+27 11 555 0200');
    await page.getByRole('textbox', { name: 'Spouse, Parent' }).fill('Spouse');
    await page.getByRole('button', { name: /Register Patient/i }).click();
    await expect(page).toHaveURL(/\/patients$/);
  });

  test('should search and find a registered patient', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await expect(page.getByRole('link', { name: /TestPatient/i }).first()).toBeVisible();
  });

  test('should navigate to patient detail from search results', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    const link = page.locator('table a[href^="/patients/"]').first();
    const href = await link.getAttribute('href');
    await link.click();
    await expect(page).toHaveURL(href!);
  });

  test('should show Personal Details, Contact Information and Medical Records on detail page', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await expect(page.getByText('Personal Details')).toBeVisible();
    await expect(page.getByText('Contact Information')).toBeVisible();
    await expect(page.locator('main').getByText(/Medical Records/)).toBeVisible();
  });

  test('should show back link on patient detail page', async ({ page }) => {
    await page.goto('/patients');
    await page.getByRole('textbox', { name: /Search by name, phone, email/i }).fill('TestPatient');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(page.locator('table')).toBeVisible();
    await page.locator('table a[href^="/patients/"]').first().click();
    await expect(page.getByRole('link', { name: /Back to Patients/i })).toBeVisible();
  });

  test('should cancel patient registration and return to list', async ({ page }) => {
    await page.goto('/patients/new');
    await page.getByRole('link', { name: /Cancel/i }).click();
    await expect(page).toHaveURL(/\/patients$/);
  });
});
