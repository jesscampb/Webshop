import { describe, it, expect, beforeEach, vi } from 'vitest';
import { listProducts, getProductById } from './products';
import httpClient from './http';
import type { PaginatedResponse, ProductDTO } from '../types/dto';

// Mock the httpClient
vi.mock('./http', () => ({
  default: {
    get: vi.fn(),
  },
}));

describe('products API', () => {
  beforeEach(() => {
    // Clear all mocks before each test
    vi.clearAllMocks();
  });

  describe('listProducts', () => {
    it('should return paginated products when API call succeeds', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<ProductDTO> = {
        items: [
          {
            id: 1,
            name: 'Product 1',
            description: 'Description 1',
            price: 99.99,
            imageUrl: '/images/product1.jpg',
            inStock: true,
            createdAt: '2024-01-01T00:00:00Z',
            updatedAt: '2024-01-01T00:00:00Z',
          },
          {
            id: 2,
            name: 'Product 2',
            description: 'Description 2',
            price: 49.99,
            inStock: false,
            createdAt: '2024-01-02T00:00:00Z',
            updatedAt: '2024-01-02T00:00:00Z',
          },
        ],
        total: 2,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await listProducts();

      // Assert
      expect(result).toEqual(mockResponse);
      expect(httpClient.get).toHaveBeenCalledWith('/api/Products', { params: {} });
    });

    it('should send query parameters when provided', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<ProductDTO> = {
        items: [],
        total: 0,
        page: 2,
        pageSize: 20,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });
      const params = { page: 2, pageSize: 20, search: 'laptop' };

      // Act
      await listProducts(params);

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Products', { params });
    });

    it('should use empty params when no arguments provided', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<ProductDTO> = {
        items: [],
        total: 0,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      await listProducts();

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Products', { params: {} });
    });

    it('should throw error when API call fails', async () => {
      // Arrange
      const errorMessage = 'Network error';
      vi.mocked(httpClient.get).mockRejectedValue(new Error(errorMessage));

      // Act & Assert
      await expect(listProducts()).rejects.toThrow(errorMessage);
    });

    it('should return empty items array when no products found', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<ProductDTO> = {
        items: [],
        total: 0,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await listProducts({ search: 'nonexistent' });

      // Assert
      expect(result.items).toEqual([]);
      expect(result.total).toBe(0);
    });
  });

  describe('getProductById', () => {
    it('should return product when ID exists', async () => {
      // Arrange
      const mockProduct: ProductDTO = {
        id: 1,
        name: 'Test Product',
        description: 'Test Description',
        price: 99.99,
        imageUrl: '/images/test.jpg',
        inStock: true,
        createdAt: '2024-01-01T00:00:00Z',
        updatedAt: '2024-01-01T00:00:00Z',
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockProduct });

      // Act
      const result = await getProductById(1);

      // Assert
      expect(result).toEqual(mockProduct);
      expect(httpClient.get).toHaveBeenCalledWith('/api/Products/1');
    });

    it('should call correct endpoint with product ID', async () => {
      // Arrange
      const mockProduct: ProductDTO = {
        id: 42,
        name: 'Product 42',
        description: 'Description',
        price: 199.99,
        inStock: true,
        createdAt: '2024-01-01T00:00:00Z',
        updatedAt: '2024-01-01T00:00:00Z',
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockProduct });

      // Act
      await getProductById(42);

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Products/42');
    });

    it('should throw error when product not found (404)', async () => {
      // Arrange
      const error = new Error('Product not found');
      vi.mocked(httpClient.get).mockRejectedValue(error);

      // Act & Assert
      await expect(getProductById(999)).rejects.toThrow('Product not found');
    });

    it('should throw error when API call fails', async () => {
      // Arrange
      vi.mocked(httpClient.get).mockRejectedValue(new Error('Server error'));

      // Act & Assert
      await expect(getProductById(1)).rejects.toThrow('Server error');
    });

    it('should handle product without optional fields', async () => {
      // Arrange
      const mockProduct: ProductDTO = {
        id: 1,
        name: 'Product',
        description: 'Description',
        price: 50.0,
        inStock: true,
        createdAt: '2024-01-01T00:00:00Z',
        updatedAt: '2024-01-01T00:00:00Z',
        // imageUrl is optional and not provided
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockProduct });

      // Act
      const result = await getProductById(1);

      // Assert
      expect(result).toEqual(mockProduct);
      expect(result.imageUrl).toBeUndefined();
    });
  });
});
