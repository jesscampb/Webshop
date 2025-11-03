import { http, HttpResponse } from 'msw';
import type { ProductDTO, DiscountValidationResponse, PaginatedResponse } from '../../types/dto';
import type { OrderConfirmationDTO } from '../../api/orders';

// Base URL must match the axios baseURL (from .env: VITE_API_BASE_URL)
const BASE_URL = 'http://localhost:5275';

// Mock data
const mockProducts: ProductDTO[] = [
	{
		id: 1,
		name: 'Laptop Pro',
		description: 'High-performance laptop for professionals',
		price: 1299.99,
		imageUrl: 'https://example.com/laptop.jpg',
		inStock: true,
		createdAt: '2024-01-01T00:00:00Z',
		updatedAt: '2024-01-01T00:00:00Z',
	},
	{
		id: 2,
		name: 'Wireless Mouse',
		description: 'Ergonomic wireless mouse',
		price: 49.99,
		imageUrl: 'https://example.com/mouse.jpg',
		inStock: true,
		createdAt: '2024-01-01T00:00:00Z',
		updatedAt: '2024-01-01T00:00:00Z',
	},
	{
		id: 3,
		name: 'Mechanical Keyboard',
		description: 'RGB mechanical keyboard',
		price: 149.99,
		imageUrl: 'https://example.com/keyboard.jpg',
		inStock: true,
		createdAt: '2024-01-01T00:00:00Z',
		updatedAt: '2024-01-01T00:00:00Z',
	},
];

export const handlers = [
	// GET /api/Products - List products with optional search and filters
	http.get(`${BASE_URL}/api/Products`, ({ request }) => {
		const url = new URL(request.url);
		const search = url.searchParams.get('search');
		const minPrice = url.searchParams.get('minPrice');
		const maxPrice = url.searchParams.get('maxPrice');

		let filteredProducts = [...mockProducts];

		// Apply search filter
		if (search) {
			filteredProducts = filteredProducts.filter((p) =>
				p.name.toLowerCase().includes(search.toLowerCase()) ||
				p.description.toLowerCase().includes(search.toLowerCase())
			);
		}

		// Apply price filters
		if (minPrice) {
			const min = parseFloat(minPrice);
			filteredProducts = filteredProducts.filter((p) => p.price >= min);
		}

		if (maxPrice) {
			const max = parseFloat(maxPrice);
			filteredProducts = filteredProducts.filter((p) => p.price <= max);
		}

		// Return as paginated response (backend returns this format)
		const response: PaginatedResponse<ProductDTO> = {
			items: filteredProducts,
			total: filteredProducts.length,
			page: 1,
			pageSize: 100,
		};

		return HttpResponse.json(response);
	}),

	// GET /api/Products/:id - Get single product
	http.get(`${BASE_URL}/api/Products/:id`, ({ params }) => {
		const { id } = params;
		const productId = Number(id);
		const product = mockProducts.find((p) => p.id === productId);

		if (!product) {
			return HttpResponse.json(
				{ error: 'Product not found' },
				{ status: 404 }
			);
		}

		return HttpResponse.json(product);
	}),

	// POST /api/Orders - Create order
	http.post(`${BASE_URL}/api/Orders`, async ({ request }) => {
		const body = await request.json() as {
			customerName: string;
			customerEmail: string;
			items: { productId: number; quantity: number }[];
			discountCode?: string;
		};

		// Validate required fields
		if (!body.customerName || !body.customerEmail || !body.items || body.items.length === 0) {
			return HttpResponse.json(
				{ error: 'Invalid order data' },
				{ status: 400 }
			);
		}

		// Mock order creation success
		const orderConfirmation: OrderConfirmationDTO = {
			orderId: Math.floor(Math.random() * 10000) + 1,
			subtotal: 299.99,
			discountAmount: body.discountCode ? 29.99 : 0,
			total: 299.99 - (body.discountCode ? 29.99 : 0),
			paymentStatus: 'pending',
			createdAt: new Date().toISOString(),
		};

		return HttpResponse.json(orderConfirmation);
	}),

	// POST /api/Discounts/validate - Validate discount code
	http.post(`${BASE_URL}/api/Discounts/validate`, async ({ request }) => {
		// Discount code is sent as query parameters, not JSON body
		const url = new URL(request.url);
		const code = url.searchParams.get('code')?.toUpperCase() || '';
		const subtotal = parseFloat(url.searchParams.get('subtotal') || '0');

		// Mock valid discount codes
		const validCodes: Record<string, { discountAmount: number }> = {
			'SAVE10': { discountAmount: 10 },
			'WELCOME20': { discountAmount: 20 },
			'SUMMER20': { discountAmount: subtotal * 0.2 }, // 20% off
		};

		if (validCodes[code]) {
			const response: DiscountValidationResponse = {
				valid: true,
				code: code,
				discountAmount: validCodes[code].discountAmount,
			};
			return HttpResponse.json(response);
		}

		// Invalid code
		const response: DiscountValidationResponse = {
			valid: false,
			code: code,
			discountAmount: 0,
			error: 'Invalid discount code',
		};
		return HttpResponse.json(response);
	}),
];
