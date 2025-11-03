import { describe, it, expect, beforeEach, vi } from 'vitest';
import { createOrder, getOrderById, listOrders } from './orders';
import httpClient from './http';
import type { CreateOrderDTO, OrderDTO, PaginatedResponse } from '../types/dto';
import type { OrderConfirmationDTO } from './orders';

// Mock the httpClient
vi.mock('./http', () => ({
  default: {
    get: vi.fn(),
    post: vi.fn(),
  },
}));

describe('orders API', () => {
  beforeEach(() => {
    // Clear all mocks before each test
    vi.clearAllMocks();
  });

  describe('createOrder', () => {
    it('should create order and return confirmation when successful', async () => {
      // Arrange
      const orderPayload: CreateOrderDTO = {
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        items: [
          { productId: 1, quantity: 2 },
          { productId: 2, quantity: 1 },
        ],
      };
      const mockConfirmation: OrderConfirmationDTO = {
        orderId: 123,
        subtotal: 249.97,
        discountAmount: 0,
        total: 249.97,
        paymentStatus: 'paid',
        paymentTransactionId: 'txn_123456',
        createdAt: '2024-01-01T10:00:00Z',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockConfirmation });

      // Act
      const result = await createOrder(orderPayload);

      // Assert
      expect(result).toEqual(mockConfirmation);
      expect(httpClient.post).toHaveBeenCalledWith('/api/Orders', orderPayload);
    });

    it('should create order with discount code', async () => {
      // Arrange
      const orderPayload: CreateOrderDTO = {
        customerName: 'Jane Smith',
        customerEmail: 'jane@example.com',
        items: [{ productId: 1, quantity: 1 }],
        discountCode: 'SAVE20',
      };
      const mockConfirmation: OrderConfirmationDTO = {
        orderId: 124,
        subtotal: 100.0,
        discountAmount: 20.0,
        total: 80.0,
        paymentStatus: 'paid',
        createdAt: '2024-01-01T10:00:00Z',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockConfirmation });

      // Act
      const result = await createOrder(orderPayload);

      // Assert
      expect(result).toEqual(mockConfirmation);
      expect(result.discountAmount).toBe(20.0);
      expect(result.total).toBe(80.0);
    });

    it('should throw error when validation fails', async () => {
      // Arrange
      const invalidPayload: CreateOrderDTO = {
        customerName: '',
        customerEmail: 'invalid-email',
        items: [],
      };
      vi.mocked(httpClient.post).mockRejectedValue(new Error('Validation failed'));

      // Act & Assert
      await expect(createOrder(invalidPayload)).rejects.toThrow('Validation failed');
    });

    it('should throw error when payment fails', async () => {
      // Arrange
      const orderPayload: CreateOrderDTO = {
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        items: [{ productId: 1, quantity: 1 }],
      };
      vi.mocked(httpClient.post).mockRejectedValue(new Error('Payment processing failed'));

      // Act & Assert
      await expect(createOrder(orderPayload)).rejects.toThrow('Payment processing failed');
    });

    it('should throw error when product is out of stock', async () => {
      // Arrange
      const orderPayload: CreateOrderDTO = {
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        items: [{ productId: 1, quantity: 100 }],
      };
      vi.mocked(httpClient.post).mockRejectedValue(new Error('Insufficient stock'));

      // Act & Assert
      await expect(createOrder(orderPayload)).rejects.toThrow('Insufficient stock');
    });

    it('should handle order without payment transaction ID', async () => {
      // Arrange
      const orderPayload: CreateOrderDTO = {
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        items: [{ productId: 1, quantity: 1 }],
      };
      const mockConfirmation: OrderConfirmationDTO = {
        orderId: 125,
        subtotal: 99.99,
        discountAmount: 0,
        total: 99.99,
        paymentStatus: 'pending',
        createdAt: '2024-01-01T10:00:00Z',
        // paymentTransactionId is optional
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockConfirmation });

      // Act
      const result = await createOrder(orderPayload);

      // Assert
      expect(result).toEqual(mockConfirmation);
      expect(result.paymentTransactionId).toBeUndefined();
    });
  });

  describe('getOrderById', () => {
    it('should return order when ID exists', async () => {
      // Arrange
      const mockOrder: OrderDTO = {
        id: 123,
        status: 'paid',
        total: 249.97,
        items: [
          {
            productId: 1,
            quantity: 2,
            unitPrice: 99.99,
          },
        ],
        createdAt: '2024-01-01T10:00:00Z',
        updatedAt: '2024-01-01T10:00:00Z',
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockOrder });

      // Act
      const result = await getOrderById(123);

      // Assert
      expect(result).toEqual(mockOrder);
      expect(httpClient.get).toHaveBeenCalledWith('/api/Orders/123');
    });

    it('should call correct endpoint with order ID', async () => {
      // Arrange
      const mockOrder: OrderDTO = {
        id: 456,
        status: 'shipped',
        total: 150.0,
        items: [],
        createdAt: '2024-01-01T10:00:00Z',
        updatedAt: '2024-01-01T10:00:00Z',
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockOrder });

      // Act
      await getOrderById(456);

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Orders/456');
    });

    it('should throw error when order not found (404)', async () => {
      // Arrange
      vi.mocked(httpClient.get).mockRejectedValue(new Error('Order not found'));

      // Act & Assert
      await expect(getOrderById(999)).rejects.toThrow('Order not found');
    });

    it('should throw error when API call fails', async () => {
      // Arrange
      vi.mocked(httpClient.get).mockRejectedValue(new Error('Server error'));

      // Act & Assert
      await expect(getOrderById(123)).rejects.toThrow('Server error');
    });
  });

  describe('listOrders', () => {
    it('should return paginated orders when API call succeeds', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<OrderDTO> = {
        items: [
          {
            id: 1,
            status: 'paid',
            total: 99.99,
            items: [],
            createdAt: '2024-01-01T10:00:00Z',
            updatedAt: '2024-01-01T10:00:00Z',
          },
          {
            id: 2,
            status: 'shipped',
            total: 149.99,
            items: [],
            createdAt: '2024-01-02T10:00:00Z',
            updatedAt: '2024-01-02T10:00:00Z',
          },
        ],
        total: 2,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await listOrders();

      // Assert
      expect(result).toEqual(mockResponse);
      expect(httpClient.get).toHaveBeenCalledWith('/api/Orders', { params: {} });
    });

    it('should send query parameters when provided', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<OrderDTO> = {
        items: [],
        total: 0,
        page: 2,
        pageSize: 20,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });
      const params = { page: 2, pageSize: 20, status: 'paid' };

      // Act
      await listOrders(params);

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Orders', { params });
    });

    it('should use empty params when no arguments provided', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<OrderDTO> = {
        items: [],
        total: 0,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      await listOrders();

      // Assert
      expect(httpClient.get).toHaveBeenCalledWith('/api/Orders', { params: {} });
    });

    it('should throw error when API call fails', async () => {
      // Arrange
      vi.mocked(httpClient.get).mockRejectedValue(new Error('Network error'));

      // Act & Assert
      await expect(listOrders()).rejects.toThrow('Network error');
    });

    it('should return empty items array when no orders found', async () => {
      // Arrange
      const mockResponse: PaginatedResponse<OrderDTO> = {
        items: [],
        total: 0,
        page: 1,
        pageSize: 10,
      };
      vi.mocked(httpClient.get).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await listOrders({ status: 'cancelled' });

      // Assert
      expect(result.items).toEqual([]);
      expect(result.total).toBe(0);
    });
  });
});
