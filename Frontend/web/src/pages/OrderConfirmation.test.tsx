import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { BrowserRouter, Route, Routes } from 'react-router-dom';
import OrderConfirmation from './OrderConfirmation';

describe('OrderConfirmation', () => {
	const renderWithRouter = (orderId: string) => {
		window.history.pushState({}, '', `/order/${orderId}/confirmation`);
		return render(
			<BrowserRouter>
				<Routes>
					<Route path="/order/:id/confirmation" element={<OrderConfirmation />} />
				</Routes>
			</BrowserRouter>
		);
	};

	beforeEach(() => {
		window.history.pushState({}, '', '/');
	});

	// Rendering Tests
	it('should display thank you message', () => {
		// Arrange & Act
		renderWithRouter('123');

		// Assert
		expect(screen.getByRole('heading', { name: /thank you for your order/i })).toBeInTheDocument();
	});

	it('should display order ID from URL parameter', () => {
		// Arrange & Act
		renderWithRouter('123');

		// Assert
		expect(screen.getByText(/#123/)).toBeInTheDocument();
	});

	it('should display link to home page', () => {
		// Arrange & Act
		renderWithRouter('123');

		// Assert
		const link = screen.getByRole('link', { name: /back to home/i }) as HTMLAnchorElement;
		expect(link).toBeInTheDocument();
		expect(link.href).toContain('/');
	});

	// Edge Cases
	it('should display different order IDs correctly', () => {
		// Arrange & Act
		renderWithRouter('456');

		// Assert
		expect(screen.getByText(/#456/)).toBeInTheDocument();
	});

	it('should handle large order IDs', () => {
		// Arrange & Act
		renderWithRouter('999999');

		// Assert
		expect(screen.getByText(/#999999/)).toBeInTheDocument();
	});

	it('should display order ID with hash symbol', () => {
		// Arrange & Act
		renderWithRouter('789');

		// Assert
		const orderIdText = screen.getByText(/#789/);
		expect(orderIdText.textContent).toContain('#');
	});
});
