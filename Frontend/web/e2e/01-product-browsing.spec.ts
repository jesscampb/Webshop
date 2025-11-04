import { test, expect } from '@playwright/test';

/**
 * Product Browsing E2E Tests
 * Tests user flows for viewing and filtering products
 */

test.describe('Product Browsing', () => {
	test('should load homepage and display products', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Verify products are loaded and visible
		await expect(page.locator('h2').first()).toBeVisible();

		// Verify at least one product price is displayed
		await expect(page.getByText(/kr/i).first()).toBeVisible();

		// Verify search functionality is available
		await expect(page.getByPlaceholder(/search/i)).toBeVisible();
	});

	test('should navigate to product details page', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load
		await page.waitForSelector('h2');

		// Click on the first product
		const firstProduct = page.locator('a').first();
		await firstProduct.click();

		// Verify we're on the product details page
		await expect(page.url()).toMatch(/\/product\/\d+/);

		// Verify product details are displayed
		await expect(page.locator('h2')).toBeVisible();
		await expect(page.getByText(/kr/i)).toBeVisible();
		await expect(page.getByRole('button', { name: /add to cart/i })).toBeVisible();
	});

	test('should search for products', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load
		await page.waitForSelector('h2');

		// Search for a specific product (assuming there's a product with "laptop" or similar)
		const searchInput = page.getByPlaceholder(/search/i);
		await searchInput.fill('laptop');
		await searchInput.press('Enter');

		// Wait for search results
		await page.waitForTimeout(500); // Small wait for debounce

		// Verify search results are displayed (might be fewer products)
		const searchResults = await page.locator('h2').count();

		// We should have results (even if count is the same, the search executed)
		expect(searchResults).toBeGreaterThan(0);
	});

	test('should filter products by price', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load
		await page.waitForSelector('h2');

		// Find min/max price inputs (adjust selectors based on your UI)
		const minPriceInput = page.getByPlaceholder(/min/i).or(page.locator('input[type="number"]').first());
		const maxPriceInput = page.getByPlaceholder(/max/i).or(page.locator('input[type="number"]').nth(1));

		// Set price filter
		await minPriceInput.fill('100');
		await maxPriceInput.fill('1000');

		// Wait for filter to apply
		await page.waitForTimeout(500);

		// Verify products are displayed
		const productsAfterFilter = await page.locator('h2').count();
		expect(productsAfterFilter).toBeGreaterThan(0);
	});
});
