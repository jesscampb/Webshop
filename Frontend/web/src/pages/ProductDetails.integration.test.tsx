import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import { BrowserRouter, Route, Routes } from 'react-router-dom';
import userEvent from '@testing-library/user-event';
import ProductDetails from './ProductDetails';
import ProductList from './ProductList';
import { server } from '../test/mocks/server';
import { http, HttpResponse } from 'msw';

/**
 * Integration Tests for ProductDetails
 * 
 * These tests verify that ProductDetails works correctly with:
 * - Real API client making HTTP requests to get product by ID
 * - MSW intercepting and mocking the backend API
 * - Real routing between ProductList and ProductDetails
 * - Real cart utilities for adding products to cart
 * - Real localStorage for cart persistence
 * 
 * Unlike unit tests, these test the full integration of multiple parts.
 */

describe('ProductDetails Integration Tests', () => {
	beforeEach(() => {
		// Clear localStorage before each test
		localStorage.clear();
	});

	/**
	 * Test 1: Load product details from API by ID
	 * 
	 * This tests the full flow:
	 * 1. Component mounts with product ID from route params
	 * 2. Real API client makes GET /api/Products/:id request
	 * 3. MSW intercepts and returns mock product
	 * 4. Component receives data and renders product details
	 */
	it('should load and display product details from API', async () => {
		// Arrange & Act
		window.history.pushState({}, '', '/products/1');

		render(
			<BrowserRouter>
				<Routes>
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>
		);

		// Assert - Product details appear after API call
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		expect(screen.getByText(/high-performance laptop for professionals/i)).toBeInTheDocument();
		expect(screen.getByText(/1299\.99\s*kr/i)).toBeInTheDocument();
	});

	/**
	 * Test 2: Navigate from ProductList to ProductDetails
	 * 
	 * This tests:
	 * 1. User sees product list
	 * 2. User clicks on a product
	 * 3. Real React Router navigation occurs
	 * 4. ProductDetails page loads with correct product
	 */
	it('should navigate from product list to product details', async () => {
		// Arrange
		const user = userEvent.setup();
		window.history.pushState({}, '', '/'); // Ensure we start at root
		
		render(
			<BrowserRouter>
				<Routes>
					<Route path="/" element={<ProductList />} />
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>
		);

	// Wait for product list to load
	await waitFor(() => {
		expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
	});

	// Act - Click on product name link (which navigates to details page)
	const productLink = screen.getByRole('link', { name: /laptop pro/i });
	await user.click(productLink);

	// Assert - Should navigate to product details page
	await waitFor(() => {
		expect(screen.getByText(/high-performance laptop for professionals/i)).toBeInTheDocument();
	});

	expect(screen.getByRole('button', { name: /add to cart/i })).toBeInTheDocument();
	});

	/**
	 * Test 3: Add product to cart using real cart utilities
	 * 
	 * This tests:
	 * 1. User views product details
	 * 2. User clicks "Add to Cart"
	 * 3. Real cart utility functions execute
	 * 4. Cart is saved to real localStorage
	 * 5. Success message appears
	 */
	it('should add product to cart and save to localStorage', async () => {
		// Arrange
		const user = userEvent.setup();
		window.history.pushState({}, '', '/products/1');
		
		render(
			<BrowserRouter>
				<Routes>
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>
		);

		// Wait for product to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

	// Act - Add to cart
	const addToCartButton = screen.getByRole('button', { name: /add to cart/i });
	await user.click(addToCartButton);

	// Assert - Cart is saved to localStorage
		const cartData = localStorage.getItem('cart');
		expect(cartData).toBeTruthy();
		
		const cart = JSON.parse(cartData!);
		expect(cart).toHaveLength(1);
		expect(cart[0].productId).toBe(1);
		expect(cart[0].name).toBe('Laptop Pro');
		expect(cart[0].quantity).toBe(1);
	});

	/**
	 * Test 4: Handle product not found (404)
	 * 
	 * This tests:
	 * 1. User navigates to non-existent product ID
	 * 2. API call returns 404
	 * 3. Component displays error message
	 */
	it('should display error message when product is not found', async () => {
		// Arrange - Override MSW handler to return 404 for product ID 999
		server.use(
			http.get('http://localhost:5275/api/Products/:id', ({ params }) => {
				const { id } = params;
				if (id === '999') {
					return HttpResponse.json(
						{ error: 'Product not found' },
						{ status: 404 }
					);
				}
			})
		);

		window.history.pushState({}, '', '/products/999');

		// Act
		render(
			<BrowserRouter>
				<Routes>
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>
		);

		// Assert - Error message appears
		await waitFor(() => {
			expect(screen.getByText(/product not found/i)).toBeInTheDocument();
		});
	});

	/**
	 * Test 5: Add product to cart with default quantity
	 * 
	 * This tests:
	 * 1. User views product details
	 * 2. User clicks "Add to Cart" (default quantity)
	 * 3. Cart contains product with quantity=1
	 */
	it('should add product with default quantity to cart', async () => {
		// Arrange
		const user = userEvent.setup();
		window.history.pushState({}, '', '/products/2');
		
		render(
			<BrowserRouter>
				<Routes>
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>
		);

		// Wait for product to load (Wireless Mouse)
		await waitFor(() => {
			expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
		});

		// Act - Add to cart
		const addToCartButton = screen.getByRole('button', { name: /add to cart/i });
		await user.click(addToCartButton);

		// Assert - Cart contains item with default quantity=1
		await waitFor(() => {
			const cartData = localStorage.getItem('cart');
			const cart = JSON.parse(cartData!);
			expect(cart[0].quantity).toBe(1);
			expect(cart[0].name).toBe('Wireless Mouse');
		});
	});
});
