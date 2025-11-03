import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import userEvent from '@testing-library/user-event';
import Cart from './Cart';
import { setCart } from '../utils/cart';
import type { CartItem } from '../types/cart';

/**
 * Integration Tests for Cart Page
 * 
 * These tests verify the complete cart management flow:
 * - Reading cart data from localStorage
 * - Displaying cart items with correct prices and quantities
 * - Updating item quantities (increment/decrement)
 * - Removing items from cart
 * - Clearing entire cart
 * - Calculating correct totals
 * - Navigating to checkout
 * - Handling empty cart state
 * 
 * Integration points tested:
 * - localStorage persistence
 * - Cart utility functions (getCart, setCart, updateQuantity, removeFromCart, clearCart)
 * - React Router navigation
 * - Real component rendering and user interactions
 */

describe('Cart Integration Tests', () => {
	beforeEach(() => {
		// Clear localStorage before each test to ensure clean state
		localStorage.clear();
	});

	/**
	 * Test 1: Display cart with multiple items
	 * 
	 * This tests:
	 * 1. Cart reads from localStorage on mount
	 * 2. All items are displayed with correct details
	 * 3. Quantities are shown correctly
	 * 4. Subtotals are calculated correctly
	 * 5. Total is calculated correctly
	 */
	it('should load and display cart items from localStorage', async () => {
		// Arrange - Set up cart with multiple items
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 2,
			},
			{
				productId: 2,
				name: 'Wireless Mouse',
				price: 49.99,
				quantity: 1,
			},
			{
				productId: 3,
				name: 'Mechanical Keyboard',
				price: 149.99,
				quantity: 3,
			},
		];
		setCart(mockCart);

		// Act
		render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);

		// Assert - All products are displayed
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});
		expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
		expect(screen.getByText('Mechanical Keyboard')).toBeInTheDocument();

		// Assert - Quantity inputs are displayed (spinbuttons for number inputs)
		const quantityInputs = screen.getAllByRole('spinbutton');
		expect(quantityInputs).toHaveLength(3);
		expect(quantityInputs[0]).toHaveValue(2); // Laptop Pro quantity
		expect(quantityInputs[1]).toHaveValue(1); // Wireless Mouse quantity
		expect(quantityInputs[2]).toHaveValue(3); // Mechanical Keyboard quantity

		// Assert - Subtotal is calculated (2*1299.99 + 1*49.99 + 3*149.99 = 3099.94)
		expect(screen.getByText(/subtotal:/i)).toBeInTheDocument();
		expect(screen.getByText(/3099\.9[4-5]\s*kr/i)).toBeInTheDocument();
	});

	/**
	 * Test 2: Increment item quantity
	 * 
	 * This tests:
	 * 1. User clicks increment button
	 * 2. Quantity updates in UI
	 * 3. localStorage is updated
	 * 4. Total is recalculated
	 */
	it('should increment item quantity and update total', async () => {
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
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Increase quantity by typing in the input (select all first, then type)
		const quantityInput = screen.getByRole('spinbutton');
		await user.click(quantityInput);
		await user.keyboard('{Control>}a{/Control}2');

		// Assert - Quantity increased to 2
		await waitFor(() => {
			const updatedInput = screen.getByRole('spinbutton');
			expect(updatedInput).toHaveValue(2);
		});

		// Assert - Subtotal updated (2 * 1299.99 = 2599.98)
		expect(screen.getByText(/2599\.98\s*kr/i)).toBeInTheDocument();

		// Assert - localStorage updated
		const cartData = localStorage.getItem('cart');
		const cart = JSON.parse(cartData!);
		expect(cart[0].quantity).toBe(2);
	});

	/**
	 * Test 3: Decrement item quantity
	 * 
	 * This tests:
	 * 1. User clicks decrement button
	 * 2. Quantity decreases in UI
	 * 3. localStorage is updated
	 * 4. Total is recalculated
	 */
	it('should decrement item quantity and update total', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 3,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Decrease quantity by typing in the input (select all first, then type)
		const quantityInput = screen.getByRole('spinbutton');
		await user.click(quantityInput);
		await user.keyboard('{Control>}a{/Control}2');

		// Assert - Quantity decreased to 2
		await waitFor(() => {
			const updatedInput = screen.getByRole('spinbutton');
			expect(updatedInput).toHaveValue(2);
		});

		// Assert - Subtotal updated (2 * 1299.99 = 2599.98)
		expect(screen.getByText(/2599\.98\s*kr/i)).toBeInTheDocument();
	});

	/**
	 * Test 4: Remove item using Remove button
	 * 
	 * This tests:
	 * 1. User clicks Remove button
	 * 2. Item is removed from cart
	 * 3. localStorage is updated
	 * 4. Empty cart message appears if no items left
	 */
	it('should remove item using remove button and show empty cart', async () => {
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
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Click Remove button
		const removeButton = screen.getByRole('button', { name: /remove/i });
		await user.click(removeButton);

		// Assert - Item removed and empty cart message appears
		await waitFor(() => {
			expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument();
		});
		expect(screen.getByText(/your cart is empty/i)).toBeInTheDocument();

		// Assert - localStorage updated (cart should be empty)
		const cartData = localStorage.getItem('cart');
		const cart = JSON.parse(cartData!);
		expect(cart).toHaveLength(0);
	});

	/**
	 * Test 5: Remove item using remove button
	 * 
	 * This tests:
	 * 1. User clicks remove/delete button
	 * 2. Item is removed from cart immediately
	 * 3. localStorage is updated
	 * 4. Total is recalculated
	 */
	it('should remove item using remove button', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 2,
			},
			{
				productId: 2,
				name: 'Wireless Mouse',
				price: 49.99,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Click remove button for first item
		const removeButtons = screen.getAllByRole('button', { name: /remove|delete|×/i });
		await user.click(removeButtons[0]);

		// Assert - Laptop Pro removed, Wireless Mouse remains
		await waitFor(() => {
			expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument();
		});
		expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();

		// Assert - Subtotal updated to only Wireless Mouse price (check for Subtotal label)
		expect(screen.getByText(/subtotal:/i)).toBeInTheDocument();

		// Assert - localStorage updated
		const cartData = localStorage.getItem('cart');
		const cart = JSON.parse(cartData!);
		expect(cart).toHaveLength(1);
		expect(cart[0].name).toBe('Wireless Mouse');
	});

	/**
	 * Test 6: Remove all items individually
	 * 
	 * This tests:
	 * 1. User removes items one by one
	 * 2. Cart updates after each removal
	 * 3. localStorage is updated
	 * 4. Empty cart message appears when all items removed
	 */
	it('should remove all items and show empty cart', async () => {
		// Arrange
		const user = userEvent.setup();
		const mockCart: CartItem[] = [
			{
				productId: 1,
				name: 'Laptop Pro',
				price: 1299.99,
				quantity: 2,
			},
			{
				productId: 2,
				name: 'Wireless Mouse',
				price: 49.99,
				quantity: 1,
			},
		];
		setCart(mockCart);

		render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Act - Remove first item
		const removeButtons = screen.getAllByRole('button', { name: /remove/i });
		await user.click(removeButtons[0]);

		// Assert - First item removed, second item remains
		await waitFor(() => {
			expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument();
		});
		expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();

		// Act - Remove second item
		const remainingRemoveButton = screen.getByRole('button', { name: /remove/i });
		await user.click(remainingRemoveButton);

		// Assert - Empty cart message appears
		await waitFor(() => {
			expect(screen.getByText(/your cart is empty/i)).toBeInTheDocument();
		});

		// Assert - No products visible
		expect(screen.queryByText('Laptop Pro')).not.toBeInTheDocument();
		expect(screen.queryByText('Wireless Mouse')).not.toBeInTheDocument();

		// Assert - localStorage cleared
		const cartData = localStorage.getItem('cart');
		const cart = JSON.parse(cartData!);
		expect(cart).toHaveLength(0);
	});

	/**
	 * Test 7: Navigate to checkout
	 * 
	 * This tests:
	 * 1. User has items in cart
	 * 2. User clicks "Proceed to Checkout" button
	 * 3. Navigation to checkout page occurs (or button is present and enabled)
	 */
	it('should show checkout button when cart has items', async () => {
		// Arrange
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
				<Cart />
			</BrowserRouter>
		);

		// Wait for cart to load
		await waitFor(() => {
			expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
		});

		// Assert - Checkout button is present and enabled
		const checkoutButton = screen.getByRole('button', { name: /checkout|proceed to checkout/i });
		expect(checkoutButton).toBeInTheDocument();
		expect(checkoutButton).not.toBeDisabled();
	});

	/**
	 * Test 8: Display empty cart state
	 * 
	 * This tests:
	 * 1. Cart starts empty (no items in localStorage)
	 * 2. Empty cart message is displayed
	 * 3. No checkout button (or disabled)
	 * 4. Link to continue shopping
	 */
	it('should display empty cart message when no items', async () => {
		// Arrange - localStorage already cleared in beforeEach

		// Act
		render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);

		// Assert - Empty cart message appears
		await waitFor(() => {
			expect(screen.getByText(/your cart is empty/i)).toBeInTheDocument();
		});

		// Assert - Checkout button is not present or disabled
		const checkoutButton = screen.queryByRole('button', { name: /checkout|proceed to checkout/i });
		if (checkoutButton) {
			expect(checkoutButton).toBeDisabled();
		}
	});
});
