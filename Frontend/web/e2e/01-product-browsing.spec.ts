import { test, expect } from '@playwright/test';

/**
 * Product Browsing E2E Tests
 * Tests user flows for viewing and filtering products
 */

test.describe('Product Browsing', () => {
	test('should load homepage and display products', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Verify products are loaded and visible (ProductCard uses h3 for product names)
		await expect(page.locator('h3').first()).toBeVisible();

		// Verify at least one product price is displayed
		await expect(page.getByText(/kr/i).first()).toBeVisible();

		// Verify search functionality is available
		await expect(page.getByPlaceholder(/search/i)).toBeVisible();
	});

	test('should navigate to product details page', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load (h3 for product names)
		await page.waitForSelector('h3');

		// Click on the first product link (Link wraps h3)
		const firstProductLink = page.locator('a').filter({ has: page.locator('h3') }).first();
		await firstProductLink.click();

		// Verify we're on the product details page
		await expect(page.url()).toMatch(/\/products\/\d+/);

		// Verify product details are displayed (ProductDetails uses h2)
		await expect(page.locator('h2')).toBeVisible();
		await expect(page.getByText(/kr/i)).toBeVisible();
		await expect(page.getByRole('button', { name: /add to cart/i })).toBeVisible();
	});

	test('should search for products', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load
		await page.waitForSelector('h3');

		// Get the first product name to search for
		const firstProductName = await page.locator('h3').first().textContent();
		const searchTerm = firstProductName?.substring(0, 3) || 'pro'; // Use first 3 chars or 'pro'

		// Search for the product
		const searchInput = page.getByPlaceholder(/search/i);
		await searchInput.fill(searchTerm);

		// Wait for search results (useEffect triggers on input change)
		await page.waitForTimeout(500); // Small wait for API call

		// Verify search results are displayed
		const searchResults = await page.locator('h3').count();

		// We should have at least one result
		expect(searchResults).toBeGreaterThan(0);
	});

	test('should filter products by price', async ({ page }) => {
		// Navigate to homepage
		await page.goto('/');

		// Wait for products to load
		await page.waitForSelector('h3');

		// Find min/max price inputs by placeholder
		const minPriceInput = page.locator('input[type="number"]').first();
		const maxPriceInput = page.locator('input[type="number"]').nth(1);

		// Set price filter
		await minPriceInput.fill('100');
		await maxPriceInput.fill('1000');

		// Wait for filter to apply
		await page.waitForTimeout(500);

		// Verify products are displayed
		const productsAfterFilter = await page.locator('h3').count();
		expect(productsAfterFilter).toBeGreaterThan(0);
	});
});
