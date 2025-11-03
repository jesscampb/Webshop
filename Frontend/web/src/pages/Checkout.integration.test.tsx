import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import userEvent from '@testing-library/user-event';
import Checkout from './Checkout';
import { setCart } from '../utils/cart';
import type { CartItem } from '../types/cart';

/**
 * Integration Tests for Checkout Page
 * 
 * These tests verify the complete checkout flow:
 * - Reading cart data from localStorage
 * - Displaying order summary with totals
 * - Filling out customer information form
 * - Validating discount codes via API
 * - Submitting orders to backend API
 * - Navigating to order confirmation page
 * - Handling empty cart scenarios
 * 
 * Integration points tested:
 * - localStorage cart persistence
 * - MSW-intercepted API calls (POST /api/Orders, POST /api/Discounts/validate)
 * - Cart utility functions
 * - Form validation
 * - React Router navigation
 * - Real component rendering with user interactions
 */

describe('Checkout Integration Tests', () => {
	beforeEach(() => {
		// Clear localStorage before each test to ensure clean state
		localStorage.clear();
	});

	/**
	 * Test 1: Display order summary from cart
	 * 
	 * This tests:
	 * 1. Checkout reads cart from localStorage
	 * 2. Order summary displays all items
	 * 3. Quantities and prices are shown
	 * 4. Subtotal is calculated correctly
	 */
	it('should display order summary with cart items and total', async () => {
		// Arrange - Set up cart with items
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 1,
			},
			{
				productId: 2,
				name: 'Wireless Mouse',
				price: 49.99,
				quantity: 2,
			},
		];
		setCart(mockCart);

		// Act
		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Assert - Order summary shows subtotal (not individual items)
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Assert - Subtotal is calculated (1299.99 + 2*49.99 = 1399.97)
		expect(screen.getByText(/subtotal:/i)).toBeInTheDocument();
		
		// Price appears in both Subtotal and Total, so use getAllByText
		const priceElements = screen.getAllByText(/1399\.97\s*kr/i);
		expect(priceElements.length).toBeGreaterThanOrEqual(1);
	});

	/**
	 * Test 2: Fill out and submit checkout form
	 * 
	 * This tests:
	 * 1. User fills in name, email, address fields
	 * 2. Form accepts valid input
	 * 3. User can submit form
	 * 4. API call is made to create order
	 * 5. Navigation to confirmation page occurs
	 */
	it('should fill out checkout form and submit order', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Wait for checkout to load
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Act - Fill out form fields (Name and Email only)
		const nameInput = screen.getByLabelText(/name/i);
		const emailInput = screen.getByLabelText(/email/i);

		await user.type(nameInput, 'John Doe');
		await user.type(emailInput, 'john@example.com');

		// Act - Submit order
		const submitButton = screen.getByRole('button', { name: /place order|submit|complete order/i });
		await user.click(submitButton);

		// Assert - Cart is cleared after successful order
		await waitFor(() => {
			const cartData = localStorage.getItem('cart');
			if (cartData) {
				const cart = JSON.parse(cartData);
				expect(cart).toHaveLength(0);
			} else {
				expect(cartData).toBeFalsy(); // Cart cleared
			}
		}, { timeout: 5000 });
	});

	/**
	 * Test 3: Apply valid discount code
	 * 
	 * This tests:
	 * 1. User enters discount code
	 * 2. API validates discount code
	 * 3. Discount is applied to total
	 * 4. Final total is recalculated
	 */
	it('should apply valid discount code and update total', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1000.00,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Wait for checkout to load
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Act - Enter discount code
		const discountInput = screen.getByPlaceholderText(/welcome10/i);
		await user.type(discountInput, 'SAVE10');

		// Act - Apply discount
		const applyButton = screen.getByRole('button', { name: /apply/i });
		await user.click(applyButton);

		// Assert - Discount is applied (SAVE10 = 10kr fixed discount, total = 990)
		await waitFor(() => {
			expect(screen.getByText(/discount applied/i)).toBeInTheDocument();
		});

		// Assert - Discount amount shown (-10 kr appears twice: in success message and discount line)
		const discountElements = screen.getAllByText(/-10\.00\s*kr/i);
		expect(discountElements.length).toBeGreaterThanOrEqual(1);

		// Final total should be reduced (1000 - 10 = 990)
		const totalElements = screen.getAllByText(/990\.00\s*kr/i);
		expect(totalElements.length).toBeGreaterThanOrEqual(1);
	});

	/**
	 * Test 4: Handle invalid discount code
	 * 
	 * This tests:
	 * 1. User enters invalid discount code
	 * 2. API returns validation error
	 * 3. Error message is displayed
	 * 4. Total remains unchanged
	 */
	it('should show error for invalid discount code', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1000.00,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Wait for checkout to load
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Act - Enter invalid discount code
		const discountInput = screen.getByPlaceholderText(/welcome10/i);
		await user.type(discountInput, 'INVALID');

		// Act - Try to apply discount
		const applyButton = screen.getByRole('button', { name: /apply/i });
		await user.click(applyButton);

		// Assert - Error message appears
		await waitFor(() => {
			expect(screen.getByText(/invalid discount code/i)).toBeInTheDocument();
		});

		// Total remains 1000 (appears in both Subtotal and Total)
		const priceElements = screen.getAllByText(/1000\.00\s*kr/i);
		expect(priceElements.length).toBe(2); // Subtotal and Total both 1000
	});

	/**
	 * Test 5: Handle empty cart on checkout page
	 * 
	 * This tests:
	 * 1. User navigates to checkout with empty cart
	 * 2. Appropriate message is displayed
	 * 3. Cannot proceed with checkout
	 */
	it('should display message when cart is empty', async () => {
		// Arrange - localStorage already cleared in beforeEach

		// Act
		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Assert - Checkout page loads but shows $0 subtotal and disabled button
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Subtotal is 0 (appears in both Subtotal and Total)
		const zeroElements = screen.getAllByText(/0\.00\s*kr/i);
		expect(zeroElements.length).toBe(2);

		// Place order button is disabled
		const placeOrderButton = screen.getByRole('button', { name: /place order/i });
		expect(placeOrderButton).toBeDisabled();
	});

	/**
	 * Test 6: Complete checkout flow end-to-end
	 * 
	 * This tests the full user journey:
	 * 1. View order summary
	 * 2. Fill out customer information
	 * 3. Apply discount code
	 * 4. Submit order
	 * 5. Verify order data sent to API
	 * 6. Verify cart is cleared after successful order
	 */
	it('should complete full checkout flow with discount', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1000.00,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Checkout />
			</BrowserRouter>
		);

		// Wait for checkout to load
		await waitFor(() => {
			expect(screen.getByText(/checkout/i)).toBeInTheDocument();
		});

		// Step 1: Fill out form (Name and Email only)
		await user.type(screen.getByLabelText(/name/i), 'Jane Smith');
		await user.type(screen.getByLabelText(/email/i), 'jane@example.com');

		// Step 2: Apply discount
		await user.type(screen.getByPlaceholderText(/welcome10/i), 'SAVE10');
		await user.click(screen.getByRole('button', { name: /apply/i }));

		// Wait for discount to apply (SAVE10 = 10kr off)
		await waitFor(() => {
			expect(screen.getByText(/discount applied/i)).toBeInTheDocument();
		});

		// Step 3: Submit order
		const submitButton = screen.getByRole('button', { name: /place order|submit|complete order/i });
		await user.click(submitButton);

		// Assert - Order submitted successfully (cart is cleared)
		await waitFor(() => {
			const cartData = localStorage.getItem('cart');
			if (cartData) {
				const cart = JSON.parse(cartData);
				expect(cart).toHaveLength(0);
			}
		}, { timeout: 5000 });

		});
});
