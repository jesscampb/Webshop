import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import ProductList from './ProductList';
import * as productsApi from '../api/products';
import type { ProductDTO } from '../types/dto';

vi.mock('../api/products', () => ({
	listProducts: vi.fn(),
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

describe('ProductList', () => {
	const mockProducts: ProductDTO[] = [
		{
			id: 1,
			name: 'Product 1',
			description: 'Description 1',
			price: 100,
			inStock: true,
			createdAt: '2024-01-01T00:00:00Z',
			updatedAt: '2024-01-01T00:00:00Z',
		},
		{
			id: 2,
			name: 'Product 2',
			description: 'Description 2',
			price: 200,
			inStock: true,
			createdAt: '2024-01-01T00:00:00Z',
			updatedAt: '2024-01-01T00:00:00Z',
		},
	];

	const renderWithRouter = () => {
		return render(
			<BrowserRouter>
				<ProductList />
			</BrowserRouter>
		);
	};

	beforeEach(() => {
		vi.clearAllMocks();
	});

	// Rendering Tests
	it('should display loading state initially', () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockReturnValue(new Promise(() => {}));

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByText('Loading…')).toBeInTheDocument();
	});

	it('should display products after loading', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});
		expect(screen.getByText('Product 2')).toBeInTheDocument();
	});

	it('should display "No products found" when API returns empty array', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue([] as any);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('No products found.')).toBeInTheDocument();
		});
	});

	it('should render search and filter controls', () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);

		// Act
		renderWithRouter();

		// Assert
		expect(screen.getByPlaceholderText('Search products...')).toBeInTheDocument();
		expect(screen.getByPlaceholderText('0')).toBeInTheDocument();
		expect(screen.getByPlaceholderText('999')).toBeInTheDocument();
		expect(screen.getByRole('button', { name: /clear/i })).toBeInTheDocument();
	});

	// Search and Filter Tests
	it('should call listProducts with search parameter when search input changes', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const searchInput = screen.getByPlaceholderText('Search products...');
		fireEvent.change(searchInput, { target: { value: 'test search' } });

		// Assert
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					search: 'test search',
				})
			);
		});
	});

	it('should call listProducts with minPrice parameter when minPrice input changes', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const minPriceInput = screen.getByPlaceholderText('0');
		fireEvent.change(minPriceInput, { target: { value: '50' } });

		// Assert
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					minPrice: 50,
				})
			);
		});
	});

	it('should call listProducts with maxPrice parameter when maxPrice input changes', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const maxPriceInput = screen.getByPlaceholderText('999');
		fireEvent.change(maxPriceInput, { target: { value: '150' } });

		// Assert
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					maxPrice: 150,
				})
			);
		});
	});

	it('should call listProducts with multiple parameters when multiple filters are applied', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const searchInput = screen.getByPlaceholderText('Search products...');
		const minPriceInput = screen.getByPlaceholderText('0');
		const maxPriceInput = screen.getByPlaceholderText('999');
		fireEvent.change(searchInput, { target: { value: 'laptop' } });
		fireEvent.change(minPriceInput, { target: { value: '100' } });
		fireEvent.change(maxPriceInput, { target: { value: '500' } });

		// Assert
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					search: 'laptop',
					minPrice: 100,
					maxPrice: 500,
				})
			);
		});
	});

	it('should clear all filters when Clear button is clicked', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		const searchInput = screen.getByPlaceholderText('Search products...') as HTMLInputElement;
		const minPriceInput = screen.getByPlaceholderText('0') as HTMLInputElement;
		const maxPriceInput = screen.getByPlaceholderText('999') as HTMLInputElement;
		fireEvent.change(searchInput, { target: { value: 'laptop' } });
		fireEvent.change(minPriceInput, { target: { value: '100' } });
		fireEvent.change(maxPriceInput, { target: { value: '500' } });

		// Act
		const clearButton = screen.getByRole('button', { name: /clear/i });
		fireEvent.click(clearButton);

		// Assert
		expect(searchInput.value).toBe('');
		expect(minPriceInput.value).toBe('');
		expect(maxPriceInput.value).toBe('');
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					page: 1,
					pageSize: 100,
				})
			);
		});
	});

	// Edge Cases
	it('should trim whitespace from search input', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const searchInput = screen.getByPlaceholderText('Search products...');
		fireEvent.change(searchInput, { target: { value: '  test  ' } });

		// Assert
		await waitFor(() => {
			expect(productsApi.listProducts).toHaveBeenCalledWith(
				expect.objectContaining({
					search: 'test',
				})
			);
		});
	});

	it('should not include search parameter when search is only whitespace', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);
		renderWithRouter();
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});

		// Act
		const searchInput = screen.getByPlaceholderText('Search products...');
		fireEvent.change(searchInput, { target: { value: '   ' } });

		// Assert
		await waitFor(() => {
			const lastCall = vi.mocked(productsApi.listProducts).mock.calls.slice(-1)[0][0];
			expect(lastCall).not.toHaveProperty('search');
		});
	});

	it('should handle API response as plain array', async () => {
		// Arrange
		vi.mocked(productsApi.listProducts).mockResolvedValue(mockProducts as any);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});
		expect(screen.getByText('Product 2')).toBeInTheDocument();
	});

	it('should handle API response as paginated object with items property', async () => {
		// Arrange
		const paginatedResponse = {
			items: mockProducts,
			totalCount: 2,
			page: 1,
			pageSize: 100,
		};
		vi.mocked(productsApi.listProducts).mockResolvedValue(paginatedResponse as any);

		// Act
		renderWithRouter();

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Product 1')).toBeInTheDocument();
		});
		expect(screen.getByText('Product 2')).toBeInTheDocument();
	});
});
