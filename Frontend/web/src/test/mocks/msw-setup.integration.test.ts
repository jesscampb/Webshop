import { describe, it, expect } from 'vitest';
import { http, HttpResponse } from 'msw';
import { server } from '../mocks/server';

describe('MSW Setup Verification', () => {
	it('should intercept HTTP requests with default handlers', async () => {
		// Arrange - MSW is already set up in setup.ts

		// Act - Make a real fetch request
		const response = await fetch('http://localhost:5000/api/Products');
		const data = await response.json();

		// Assert - MSW should have intercepted and returned mock data
		expect(response.ok).toBe(true);
		expect(data).toHaveProperty('items');
		expect(Array.isArray(data.items)).toBe(true);
		expect(data.items.length).toBeGreaterThan(0);
	});

	it('should allow handler overrides for specific tests', async () => {
		// Arrange - Override handler for this test only
		server.use(
			http.get('http://localhost:5000/api/Products', () => {
				return HttpResponse.json({
					items: [{ id: 999, name: 'Test Product', price: 99.99 }],
					total: 1,
					page: 1,
					pageSize: 100,
				});
			})
		);

		// Act
		const response = await fetch('http://localhost:5000/api/Products');
		const data = await response.json();

		// Assert - Should use overridden handler
		expect(data.items).toHaveLength(1);
		expect(data.items[0].id).toBe(999);
		expect(data.items[0].name).toBe('Test Product');
	});

	it('should handle 404 responses', async () => {
		// Arrange & Act - Request non-existent product
		const response = await fetch('http://localhost:5000/api/Products/99999');
		const data = await response.json();

		// Assert
		expect(response.status).toBe(404);
		expect(data).toHaveProperty('error');
		expect(data.error).toBe('Product not found');
	});

	it('should handle POST requests', async () => {
		// Arrange
		const orderData = {
			customerName: 'John Doe',
			customerEmail: 'john@example.com',
			items: [{ productId: 1, quantity: 2 }],
		};

		// Act
		const response = await fetch('http://localhost:5000/api/Orders', {
			method: 'POST',
			headers: { 'Content-Type': 'application/json' },
			body: JSON.stringify(orderData),
		});
		const data = await response.json();

		// Assert
		expect(response.ok).toBe(true);
		expect(data).toHaveProperty('orderId');
		expect(data).toHaveProperty('subtotal');
		expect(data).toHaveProperty('discountAmount');
		expect(data).toHaveProperty('total');
		expect(data).toHaveProperty('paymentStatus');
		expect(data).toHaveProperty('createdAt');
	});

	it('should validate discount codes', async () => {
		// Arrange
		const discountRequest = {
			code: 'SAVE10',
			subtotal: 100,
		};

		// Act
		const response = await fetch('http://localhost:5000/api/Discounts/validate', {
			method: 'POST',
			headers: { 'Content-Type': 'application/json' },
			body: JSON.stringify(discountRequest),
		});
		const data = await response.json();

		// Assert
		expect(response.ok).toBe(true);
		expect(data.valid).toBe(true);
		expect(data.code).toBe('SAVE10');
		expect(data.discountAmount).toBe(10);
	});

	it('should handle invalid discount codes', async () => {
		// Arrange
		const discountRequest = {
			code: 'INVALID',
			subtotal: 100,
		};

		// Act
		const response = await fetch('http://localhost:5000/api/Discounts/validate', {
			method: 'POST',
			headers: { 'Content-Type': 'application/json' },
			body: JSON.stringify(discountRequest),
		});
		const data = await response.json();

		// Assert
		expect(response.ok).toBe(true);
		expect(data.valid).toBe(false);
		expect(data.error).toBe('Invalid discount code');
	});

	it('should apply search filter to products', async () => {
		// Arrange & Act
		const response = await fetch('http://localhost:5000/api/Products?search=laptop');
		const data = await response.json();

		// Assert
		expect(data.items.length).toBeGreaterThan(0);
		expect(data.items[0].name.toLowerCase()).toContain('laptop');
	});

	it('should apply price filters to products', async () => {
		// Arrange & Act
		const response = await fetch('http://localhost:5000/api/Products?minPrice=100&maxPrice=200');
		const data = await response.json();

		// Assert
		expect(data.items.length).toBeGreaterThan(0);
		data.items.forEach((product: { price: number }) => {
			expect(product.price).toBeGreaterThanOrEqual(100);
			expect(product.price).toBeLessThanOrEqual(200);
		});
	});
});
