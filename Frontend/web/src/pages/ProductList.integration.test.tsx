import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import userEvent from '@testing-library/user-event';
import ProductList from './ProductList';

/**
 * Integration Tests for ProductList
 * 
 * These tests verify that ProductList works correctly with:
 * - Real API client (products.ts) making HTTP requests
 * - MSW intercepting and mocking the backend API
 * - Real component rendering and user interactions
 * 
 * Unlike unit tests, these test the full integration of multiple parts.
 */

describe('ProductList Integration Tests', () => {
	beforeEach(() => {
		// Clear localStorage before each test
		localStorage.clear();
	});

	/**
	 * Test 1: Load products from API and display them
	 * 
	 * This tests the full flow:
	 * 1. Component mounts
	 * 2. Real API client makes GET /api/Products request
	 * 3. MSW intercepts and returns mock products
	 * 4. Component receives data and renders products
	 */
	it('should load and display products from API', async () => {
		// Arrange & Act
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Assert - Loading state appears first
		expect(screen.getByText(/loading/i)).toBeInTheDocument();

		// Assert - Products appear after API call (MSW returns 3 mock products)
	await waitFor(() => {
		expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
	});

	expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
	expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument();
	
	// Verify all prices are displayed (use getAllByText since prices may have overlapping digits)
	const priceElements = screen.getAllByText(/\d+\.\d+\s*kr/i);
	expect(priceElements.length).toBeGreaterThanOrEqual(3);
	});

	/**
	 * Test 2: Search products using real API call
	 * 
	 * This tests:
	 * 1. User types in search input
	 * 2. Component makes API call with search query parameter
	 * 3. MSW handler filters products based on search
	 * 4. Only matching products are displayed
	 */
	it('should search products by name', async () => {
		// Arrange
		const user = userEvent.setup();
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Wait for initial load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Type in search input
		const searchInput = screen.getByPlaceholderText(/search products/i);
		await user.clear(searchInput);
		await user.type(searchInput, 'laptop');

		// Assert - Only Laptop Pro should be visible (MSW filters by search term)
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Other products should not be visible
		expect(screen.queryByText('Wireless Mouse')).not.toBeInTheDocument();
		expect(screen.queryByText('Mechanical Keyboard')).not.toBeInTheDocument();
	});

	/**
	 * Test 3: Filter products by minimum price
	 * 
	 * This tests:
	 * 1. User enters minimum price filter
	 * 2. Component makes API call with minPrice query parameter
	 * 3. MSW handler filters products by price
	 * 4. Only products above minimum price are displayed
	 */
	it('should filter products by minimum price', async () => {
		// Arrange
		const user = userEvent.setup();
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Wait for initial load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Set minimum price to $100
		const minPriceInput = screen.getByLabelText(/min price/i);
		await user.clear(minPriceInput);
		await user.type(minPriceInput, '100');

		// Assert - Only products >= $100 should be visible
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument(); // $1299.99
			expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument(); // $149.99
		});

		// Wireless Mouse ($49.99) should not be visible
		expect(screen.queryByText('Wireless Mouse')).not.toBeInTheDocument();
	});

	/**
	 * Test 4: Filter products by maximum price
	 * 
	 * This tests:
	 * 1. User enters maximum price filter
	 * 2. Component makes API call with maxPrice query parameter
	 * 3. MSW handler filters products by price
	 * 4. Only products below maximum price are displayed
	 */
	it('should filter products by maximum price', async () => {
		// Arrange
		const user = userEvent.setup();
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Wait for initial load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Set maximum price to $200
		const maxPriceInput = screen.getByLabelText(/max price/i);
		await user.clear(maxPriceInput);
		await user.type(maxPriceInput, '200');

		// Assert - Only products <= $200 should be visible
		await waitFor(() => {
			expect(screen.getByText('Wireless Mouse')).toBeInTheDocument(); // $49.99
			expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument(); // $149.99
		});

		// Laptop Pro ($1299.99) should not be visible
		expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument();
	});

	/**
	 * Test 5: Filter products by price range (min and max)
	 * 
	 * This tests:
	 * 1. User enters both min and max price filters
	 * 2. Component makes API call with both query parameters
	 * 3. MSW handler filters products by price range
	 * 4. Only products within range are displayed
	 */
	it('should filter products by price range', async () => {
		// Arrange
		const user = userEvent.setup();
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Wait for initial load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Set price range $100 - $200
		const minPriceInput = screen.getByLabelText(/min price/i);
		const maxPriceInput = screen.getByLabelText(/max price/i);
		await user.clear(minPriceInput);
		await user.type(minPriceInput, '100');
		await user.clear(maxPriceInput);
		await user.type(maxPriceInput, '200');

		// Assert - Only Mechanical Keyboard should be visible ($149.99)
		await waitFor(() => {
			expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument();
		});

		// Other products should not be visible
		expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument(); // Too expensive
		expect(screen.queryByText('Wireless Mouse')).not.toBeInTheDocument(); // Too cheap
	});

	/**
	 * Test 6: Clear filters restores all products
	 * 
	 * This tests:
	 * 1. User applies filters
	 * 2. User clicks "Clear Filters" button
	 * 3. Component makes API call without filters
	 * 4. All products are displayed again
	 */
	it('should clear filters and show all products', async () => {
		// Arrange
		const user = userEvent.setup();
		render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);

		// Wait for initial load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Apply filter
		const minPriceInput = screen.getByLabelText(/min price/i);
		await user.clear(minPriceInput);
		await user.type(minPriceInput, '100');

		// Verify filter is applied
		await waitFor(() => {
			expect(screen.queryByText('Wireless Mouse')).not.toBeInTheDocument();
		});

	// Act - Clear filters
	const clearButton = screen.getByRole('button', { name: /clear/i });
	await user.click(clearButton);		// Assert - All products should be visible again
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
			expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
			expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument();
		});
	});
});
