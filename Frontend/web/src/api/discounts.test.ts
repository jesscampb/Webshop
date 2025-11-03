import { describe, it, expect, beforeEach, vi } from 'vitest';
import { validateDiscountCode } from './discounts';
import httpClient from './http';
import type { DiscountValidationResponse } from '../types/dto';

// Mock the httpClient
vi.mock('./http', () => ({
  default: {
    post: vi.fn(),
  },
}));

describe('discounts API', () => {
  beforeEach(() => {
    // Clear all mocks before each test
    vi.clearAllMocks();
  });

  describe('validateDiscountCode', () => {
    it('should return valid response when discount code is valid', async () => {
      // Arrange
      const mockResponse: DiscountValidationResponse = {
        valid: true,
        discountAmount: 20.0,
        code: 'SAVE20',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await validateDiscountCode('SAVE20', 100.0);

      // Assert
      expect(result).toEqual(mockResponse);
      expect(result.valid).toBe(true);
      expect(result.discountAmount).toBe(20.0);
    });

    it('should call correct endpoint with encoded parameters', async () => {
      // Arrange
      const mockResponse: DiscountValidationResponse = {
        valid: true,
        discountAmount: 10.0,
        code: 'TEST10',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockResponse });

      // Act
      await validateDiscountCode('TEST10', 150.0);

      // Assert
      expect(httpClient.post).toHaveBeenCalledWith(
        '/api/Discounts/validate?code=TEST10&subtotal=150'
      );
    });

    it('should encode special characters in discount code', async () => {
      // Arrange
      const mockResponse: DiscountValidationResponse = {
        valid: true,
        discountAmount: 5.0,
        code: 'SAVE&WIN',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockResponse });

      // Act
      await validateDiscountCode('SAVE&WIN', 100.0);

      // Assert
      expect(httpClient.post).toHaveBeenCalledWith(
        '/api/Discounts/validate?code=SAVE%26WIN&subtotal=100'
      );
    });

    it('should return invalid response with error when code does not exist', async () => {
      // Arrange
      const axiosError = {
        response: {
          data: {
            error: 'Invalid discount code',
          },
        },
      };
      vi.mocked(httpClient.post).mockRejectedValue(axiosError);

      // Act
      const result = await validateDiscountCode('INVALID', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.discountAmount).toBe(0);
      expect(result.code).toBe('');
      expect(result.error).toBe('Invalid discount code');
    });

    it('should return invalid response when code is expired', async () => {
      // Arrange
      const axiosError = {
        response: {
          data: {
            error: 'Discount code has expired',
          },
        },
      };
      vi.mocked(httpClient.post).mockRejectedValue(axiosError);

      // Act
      const result = await validateDiscountCode('EXPIRED', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.error).toBe('Discount code has expired');
    });

    it('should return invalid response when code usage limit reached', async () => {
      // Arrange
      const axiosError = {
        response: {
          data: {
            error: 'Discount code usage limit reached',
          },
        },
      };
      vi.mocked(httpClient.post).mockRejectedValue(axiosError);

      // Act
      const result = await validateDiscountCode('MAXED', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.error).toBe('Discount code usage limit reached');
    });

    it('should return generic error message when API error has no specific message', async () => {
      // Arrange
      const axiosError = {
        response: {
          data: {},
        },
      };
      vi.mocked(httpClient.post).mockRejectedValue(axiosError);

      // Act
      const result = await validateDiscountCode('TEST', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.error).toBe('Invalid discount code');
    });

    it('should return generic error message when network error occurs', async () => {
      // Arrange
      vi.mocked(httpClient.post).mockRejectedValue(new Error('Network error'));

      // Act
      const result = await validateDiscountCode('TEST', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.discountAmount).toBe(0);
      expect(result.code).toBe('');
      expect(result.error).toBe('Failed to validate discount code');
    });

    it('should handle empty discount code', async () => {
      // Arrange
      const axiosError = {
        response: {
          data: {
            error: 'Code is required',
          },
        },
      };
      vi.mocked(httpClient.post).mockRejectedValue(axiosError);

      // Act
      const result = await validateDiscountCode('', 100.0);

      // Assert
      expect(result.valid).toBe(false);
      expect(result.error).toBe('Code is required');
    });

    it('should handle zero subtotal', async () => {
      // Arrange
      const mockResponse: DiscountValidationResponse = {
        valid: true,
        discountAmount: 0,
        code: 'SAVE20',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await validateDiscountCode('SAVE20', 0);

      // Assert
      expect(result.valid).toBe(true);
      expect(result.discountAmount).toBe(0);
      expect(httpClient.post).toHaveBeenCalledWith(
        '/api/Discounts/validate?code=SAVE20&subtotal=0'
      );
    });

    it('should handle decimal subtotal values', async () => {
      // Arrange
      const mockResponse: DiscountValidationResponse = {
        valid: true,
        discountAmount: 24.99,
        code: 'SAVE20',
      };
      vi.mocked(httpClient.post).mockResolvedValue({ data: mockResponse });

      // Act
      const result = await validateDiscountCode('SAVE20', 124.95);

      // Assert
      expect(result.valid).toBe(true);
      expect(result.discountAmount).toBe(24.99);
      expect(httpClient.post).toHaveBeenCalledWith(
        '/api/Discounts/validate?code=SAVE20&subtotal=124.95'
      );
    });
  });
});
