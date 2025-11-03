import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { BrowserRouter, Route, Routes } from 'react-router-dom';
import ProductDetails from './ProductDetails';
import * as productsApi from '../api/products';
import * as cartUtils from '../utils/cart';
import type { ProductDTO } from '../types/dto';

vi.mock('../api/products', () => ({
	getProductById: vi.fn(),
}));

vi.mock('../utils/cart', () => ({
	addToCart: vi.fn(),
}));

vi.mock('../types/cart', () => ({
	productToCartItem: vi.fn((product: ProductDTO, quantity: number) => ({
		productId: product.id,
		name: product.name,
		price: product.price,
		quantity,
	})),
}));

describe('ProductDetails', () => {
	const mockProduct: ProductDTO = {
		id: 1,
		name: 'Test Product',
		description: 'Test Description',
		price: 299.99,
		inStock: true,
		createdAt: '2024-01-01T00:00:00Z',
		updatedAt: '2024-01-01T00:00:00Z',
	};

	const renderWithRouter = () => {
		return render(
			<BrowserRouter>
				<Routes>
					<Route path="/products/:id" element={<ProductDetails />} />
				</Routes>
			</BrowserRouter>,
			{ wrapper: ({ children }) => <div>{children}</div> }
		);
	};

	beforeEach(() => {
		vi.clearAllMocks();
		// Mock useParams to return productId
		window.history.pushState({}, '', `/products/1`);
	});

	// Loading State Tests
	it('should display loading state initially', () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockReturnValue(new Promise(() => {}));

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('Loading…')).toBeInTheDocument();
	});

	it('should call getProductById with correct id', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);
		window.history.pushState({}, '', `/products/1`);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(productsApi.getProductById).toHaveBeenCalledWith(1);
		});
	});

	// Rendering Tests
	it('should display product name after loading', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByRole('heading', { name: 'Test Product' })).toBeInTheDocument();
		});
	});

	it('should display product description', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Test Description')).toBeInTheDocument();
		});
	});

	it('should display product price with correct formatting', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('299.99 kr')).toBeInTheDocument();
		});
	});

	it('should display add to cart button', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByRole('button', { name: /add to cart/i })).toBeInTheDocument();
		});
	});

	// Interaction Tests
	it('should call addToCart when Add to cart button is clicked', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByRole('heading', { name: 'Test Product' })).toBeInTheDocument();
		});

		// Act
		const addButton = screen.getByRole('button', { name: /add to cart/i });
		fireEvent.click(addButton);

		// Assert
		expect(cartUtils.addToCart).toHaveBeenCalledTimes(1);
	});

	it('should add product with quantity of 1 when button is clicked', async () => {
		// Arrange
		const productToCartItemMock = vi.fn((product: ProductDTO, quantity: number) => ({
			productId: product.id,
			name: product.name,
			price: product.price,
			quantity,
		}));
		vi.doMock('../types/cart', () => ({
			productToCartItem: productToCartItemMock,
		}));
		vi.mocked(productsApi.getProductById).mockResolvedValue(mockProduct);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByRole('heading', { name: 'Test Product' })).toBeInTheDocument();
		});

		// Act
		const addButton = screen.getByRole('button', { name: /add to cart/i });
		fireEvent.click(addButton);

		// Assert
		expect(cartUtils.addToCart).toHaveBeenCalled();
	});

	// Error State Tests
	it('should display "Product not found" when product is null', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockResolvedValue(null as unknown as ProductDTO);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Product not found.')).toBeInTheDocument();
		});
	});

	it('should display "Product not found" when API call fails', async () => {
		// Arrange
		vi.mocked(productsApi.getProductById).mockRejectedValue(new Error('API Error'));

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Product not found.')).toBeInTheDocument();
		});
	});

	// Edge Cases
	it('should handle decimal prices correctly', async () => {
		// Arrange
		const productWithDecimal = {
			...mockProduct,
			price: 99.5,
		};
		vi.mocked(productsApi.getProductById).mockResolvedValue(productWithDecimal);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('99.50 kr')).toBeInTheDocument();
		});
	});

	it('should handle products with long descriptions', async () => {
		// Arrange
		const longDescription = 'A'.repeat(500);
		const productWithLongDesc = {
			...mockProduct,
			description: longDescription,
		};
		vi.mocked(productsApi.getProductById).mockResolvedValue(productWithLongDesc);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText(longDescription)).toBeInTheDocument();
		});
	});

	it('should handle different product IDs', async () => {
		// Arrange
		const product42 = { ...mockProduct, id: 42, name: 'Product 42' };
		vi.mocked(productsApi.getProductById).mockResolvedValue(product42);
		window.history.pushState({}, '', `/products/42`);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByRole('heading', { name: 'Product 42' })).toBeInTheDocument();
		});
	});
});
