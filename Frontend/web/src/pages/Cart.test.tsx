import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import Cart from './Cart';
import * as cartUtils from '../utils/cart';
import type { CartItem } from '../types/cart';

vi.mock('../utils/cart', () => ({
	getCart: vi.fn(),
	updateQuantity: vi.fn(),
	removeFromCart: vi.fn(),
	getSubtotal: vi.fn(),
}));

const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
	const actual = await vi.importActual('react-router-dom');
	return {
		...actual,
		useNavigate: () => mockNavigate,
	};
});

describe('Cart', () => {
	const mockCartItems: CartItem[] = [
		{
			productId: 1,
			name: 'Product 1',
			price: 100,
			quantity: 2,
		},
		{
			productId: 2,
			name: 'Product 2',
			price: 200,
			quantity: 1,
		},
	];

	const renderWithRouter = () => {
		return render(
			<BrowserRouter>
				<Cart />
			</BrowserRouter>
		);
	};

	beforeEach(() => {
		vi.clearAllMocks();
	});

	// Empty Cart Tests
	it('should display empty cart message when cart is empty', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue([]);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(0);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('Your cart is empty.')).toBeInTheDocument();
		expect(screen.getByRole('link', { name: /go shopping/i })).toBeInTheDocument();
	});

	it('should have link to home page when cart is empty', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue([]);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(0);

		// Act
		renderWithRouter();

		// Assert
		const link = screen.getByRole('link', { name: /go shopping/i }) as HTMLAnchorElement;
		expect(link.href).toContain('/');
	});

	// Rendering Tests
	it('should display all cart items when cart has items', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('Product 1')).toBeInTheDocument();
		expect(screen.getByText('Product 2')).toBeInTheDocument();
	});

	it('should display product prices with correct formatting', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('100.00 kr')).toBeInTheDocument();
		expect(screen.getByText('200.00 kr')).toBeInTheDocument();
	});

	it('should display quantity inputs for each item', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		const inputs = screen.getAllByRole('spinbutton');
		expect(inputs).toHaveLength(2);
		expect(inputs[0]).toHaveValue(2);
		expect(inputs[1]).toHaveValue(1);
	});

	it('should display remove button for each item', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		const removeButtons = screen.getAllByRole('button', { name: /remove/i });
		expect(removeButtons).toHaveLength(2);
	});

	it('should display subtotal with correct formatting', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400.5);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('400.50 kr')).toBeInTheDocument();
	});

	it('should display checkout button', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByRole('button', { name: /checkout/i })).toBeInTheDocument();
	});

	// Interaction Tests
	it('should call updateQuantity when quantity input changes', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);
		renderWithRouter();

		// Act
		const inputs = screen.getAllByRole('spinbutton');
		fireEvent.change(inputs[0], { target: { value: '3' } });

		// Assert
		expect(cartUtils.updateQuantity).toHaveBeenCalledWith(1, 3);
	});

	it('should call removeFromCart when Remove button is clicked', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);
		renderWithRouter();

		// Act
		const removeButtons = screen.getAllByRole('button', { name: /remove/i });
		fireEvent.click(removeButtons[0]);

		// Assert
		expect(cartUtils.removeFromCart).toHaveBeenCalledWith(1);
	});

	it('should navigate to checkout when Checkout button is clicked', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);
		renderWithRouter();

		// Act
		const checkoutButton = screen.getByRole('button', { name: /checkout/i });
		fireEvent.click(checkoutButton);

		// Assert
		expect(mockNavigate).toHaveBeenCalledWith('/checkout');
	});

	// Edge Cases
	it('should handle single item in cart', () => {
		// Arrange
		const singleItem: CartItem[] = [mockCartItems[0]];
		vi.mocked(cartUtils.getCart).mockReturnValue(singleItem);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(200);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('Product 1')).toBeInTheDocument();
		expect(screen.queryByText('Product 2')).not.toBeInTheDocument();
		expect(screen.getAllByRole('button', { name: /remove/i })).toHaveLength(1);
	});

	it('should handle large quantities', () => {
		// Arrange
		const largeQuantityItem: CartItem[] = [
			{
				productId: 1,
				name: 'Product 1',
				price: 100,
				quantity: 999,
			},
		];
		vi.mocked(cartUtils.getCart).mockReturnValue(largeQuantityItem);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(99900);

		// Act
		renderWithRouter();

		// Assert
		const input = screen.getByRole('spinbutton');
		expect(input).toHaveValue(999);
		expect(screen.getByText('99900.00 kr')).toBeInTheDocument();
	});

	it('should set minimum quantity to 1 on input', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);
		renderWithRouter();

		// Act
		const input = screen.getAllByRole('spinbutton')[0] as HTMLInputElement;

		// Assert
		expect(input.min).toBe('1');
	});

	it('should call getSubtotal to calculate total', () => {
		// Arrange
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);

		// Act
		renderWithRouter();

		// Assert
		expect(cartUtils.getSubtotal).toHaveBeenCalledWith(mockCartItems);
	});
});
