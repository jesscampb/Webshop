import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import Checkout from './Checkout';
import * as cartUtils from '../utils/cart';
import * as ordersApi from '../api/orders';
import * as discountsApi from '../api/discounts';
import type { CartItem } from '../types/cart';

vi.mock('../utils/cart', () => ({
	getCart: vi.fn(),
	getSubtotal: vi.fn(),
	clearCart: vi.fn(),
}));

vi.mock('../api/orders', () => ({
	createOrder: vi.fn(),
}));

vi.mock('../api/discounts', () => ({
	validateDiscountCode: vi.fn(),
}));

const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
	const actual = await vi.importActual('react-router-dom');
	return {
		...actual,
		useNavigate: () => mockNavigate,
	};
});

describe('Checkout', () => {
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
				<Checkout />
			</BrowserRouter>
		);
	};

	beforeEach(() => {
		vi.clearAllMocks();
		vi.mocked(cartUtils.getCart).mockReturnValue(mockCartItems);
		vi.mocked(cartUtils.getSubtotal).mockReturnValue(400);
	});

	// Rendering Tests
	it('should display checkout heading', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByRole('heading', { name: /checkout/i })).toBeInTheDocument();
	});

	it('should display name input field', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByLabelText(/name/i)).toBeInTheDocument();
	});

	it('should display email input field', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
	});

	it('should display discount code input field', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByPlaceholderText('WELCOME10')).toBeInTheDocument();
	});

	it('should display Apply button for discount code', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByRole('button', { name: /apply/i })).toBeInTheDocument();
	});

	it('should display subtotal', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByText(/subtotal:/i)).toBeInTheDocument();
	});

	it('should display total', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		const totalElements = screen.getAllByText(/400\.00 kr/);
		expect(totalElements.length).toBeGreaterThanOrEqual(2); // Subtotal and Total
	});

	it('should display Place order button', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		expect(screen.getByRole('button', { name: /place order/i })).toBeInTheDocument();
	});

	// Form Input Tests
	it('should update name input when user types', () => {
		// Arrange
		renderWithRouter();

		// Act
		const nameInput = screen.getByLabelText(/name/i) as HTMLInputElement;
		fireEvent.change(nameInput, { target: { value: 'John Doe' } });

		// Assert
		expect(nameInput.value).toBe('John Doe');
	});

	it('should update email input when user types', () => {
		// Arrange
		renderWithRouter();

		// Act
		const emailInput = screen.getByLabelText(/email/i) as HTMLInputElement;
		fireEvent.change(emailInput, { target: { value: 'john@example.com' } });

		// Assert
		expect(emailInput.value).toBe('john@example.com');
	});

	it('should convert discount code to uppercase', () => {
		// Arrange
		renderWithRouter();

		// Act
		const discountInput = screen.getByPlaceholderText('WELCOME10') as HTMLInputElement;
		fireEvent.change(discountInput, { target: { value: 'summer20' } });

		// Assert
		expect(discountInput.value).toBe('SUMMER20');
	});

	// Discount Code Tests
	it('should disable Apply button when discount code is empty', () => {
		// Arrange
		renderWithRouter();

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });

		// Assert
		expect(applyButton).toBeDisabled();
	});

	it('should enable Apply button when discount code is entered', () => {
		// Arrange
		renderWithRouter();

		// Act
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });
		const applyButton = screen.getByRole('button', { name: /apply/i });

		// Assert
		expect(applyButton).not.toBeDisabled();
	});

	it('should call validateDiscountCode when Apply button is clicked', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: true,
			code: 'SUMMER20',
			discountAmount: 40,
		});
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(discountsApi.validateDiscountCode).toHaveBeenCalledWith('SUMMER20', 400);
		});
	});

	it('should display discount amount when discount is valid', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: true,
			code: 'SUMMER20',
			discountAmount: 40,
		});
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(screen.getByText(/discount applied: -40.00 kr/i)).toBeInTheDocument();
		});
	});

	it('should update total when discount is applied', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: true,
			code: 'SUMMER20',
			discountAmount: 40,
		});
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(screen.getByText('360.00 kr')).toBeInTheDocument();
		});
	});

	it('should display error message when discount code is invalid', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: false,
			code: 'INVALID',
			discountAmount: 0,
			error: 'Invalid discount code',
		});
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'INVALID' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Invalid discount code')).toBeInTheDocument();
		});
	});

	it('should display generic error message when no error message is provided', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: false,
			code: 'INVALID',
			discountAmount: 0,
		});
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'INVALID' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Invalid code')).toBeInTheDocument();
		});
	});

	it('should display error message when discount validation fails', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockRejectedValue(new Error('Network error'));
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Failed to validate code')).toBeInTheDocument();
		});
	});

	it('should disable Apply button while validating discount', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockImplementation(
			() => new Promise((resolve) => setTimeout(() => resolve({ valid: true, code: 'SUMMER20', discountAmount: 40 }), 100))
		);
		renderWithRouter();
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });

		// Act
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);

		// Assert
		expect(applyButton).toBeDisabled();
		await waitFor(() => {
			expect(applyButton).not.toBeDisabled();
		});
	});

	// Form Submission Tests
	it('should call createOrder when form is submitted', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ orderId: 123 } as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(ordersApi.createOrder).toHaveBeenCalledWith({
				customerName: 'John Doe',
				customerEmail: 'john@example.com',
				items: [
					{ productId: 1, quantity: 2 },
					{ productId: 2, quantity: 1 },
				],
				discountCode: undefined,
			});
		});
	});

	it('should include discount code in order when discount is applied', async () => {
		// Arrange
		vi.mocked(discountsApi.validateDiscountCode).mockResolvedValue({
			valid: true,
			code: 'SUMMER20',
			discountAmount: 40,
		});
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ orderId: 123 } as unknown as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });
		const discountInput = screen.getByPlaceholderText('WELCOME10');
		fireEvent.change(discountInput, { target: { value: 'SUMMER20' } });
		const applyButton = screen.getByRole('button', { name: /apply/i });
		fireEvent.click(applyButton);
		await waitFor(() => {
			expect(screen.getByText(/discount applied/i)).toBeInTheDocument();
		});

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(ordersApi.createOrder).toHaveBeenCalledWith(
				expect.objectContaining({
					discountCode: 'SUMMER20',
				})
			);
		});
	});

	it('should clear cart after successful order', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ orderId: 123 } as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(cartUtils.clearCart).toHaveBeenCalled();
		});
	});

	it('should navigate to order confirmation after successful order', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ orderId: 123 } as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(mockNavigate).toHaveBeenCalledWith('/order/123/confirmation', { replace: true });
		});
	});

	it('should handle different orderId property names from backend', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ OrderId: 456 } as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(mockNavigate).toHaveBeenCalledWith('/order/456/confirmation', { replace: true });
		});
	});

	it('should handle id property from backend', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({ id: 789 } as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(mockNavigate).toHaveBeenCalledWith('/order/789/confirmation', { replace: true });
		});
	});

	it('should navigate to home if order response has no valid id', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockResolvedValue({} as any);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const form = screen.getByRole('button', { name: /place order/i }).closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(mockNavigate).toHaveBeenCalledWith('/', { replace: true });
		});
	});

	it('should disable Place order button while submitting', async () => {
		// Arrange
		vi.mocked(ordersApi.createOrder).mockImplementation(
			() => new Promise((resolve) => setTimeout(() => resolve({ orderId: 123 } as any), 100))
		);
		renderWithRouter();
		fireEvent.change(screen.getByLabelText(/name/i), { target: { value: 'John Doe' } });
		fireEvent.change(screen.getByLabelText(/email/i), { target: { value: 'john@example.com' } });

		// Act
		const placeOrderButton = screen.getByRole('button', { name: /place order/i });
		const form = placeOrderButton.closest('form')!;
		fireEvent.submit(form);

		// Assert
		await waitFor(() => {
			expect(placeOrderButton).toHaveTextContent('Processing...');
		});
		await waitFor(() => {
			expect(placeOrderButton).toHaveTextContent('Place order');
		});
	});

	// Required Fields Tests
	it('should have name input as required', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		const nameInput = screen.getByLabelText(/name/i) as HTMLInputElement;
		expect(nameInput.required).toBe(true);
	});

	it('should have email input as required', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		const emailInput = screen.getByLabelText(/email/i) as HTMLInputElement;
		expect(emailInput.required).toBe(true);
	});

	it('should have email input with type email', () => {
		// Arrange & Act
		renderWithRouter();

		// Assert
		const emailInput = screen.getByLabelText(/email/i) as HTMLInputElement;
		expect(emailInput.type).toBe('email');
	});
});
