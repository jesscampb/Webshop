import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import Navbar from './Navbar';
import * as cartUtils from '../utils/cart';
import type { Cart } from '../types/cart';

// Mock the cart utilities
vi.mock('../utils/cart', () => ({
  getCart: vi.fn(),
}));

describe('Navbar', () => {
  // Helper function to render component with router
  const renderWithRouter = () => {
    return render(
      <BrowserRouter>
        <Navbar />
      </BrowserRouter>
    );
  };

  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('rendering', () => {
    it('should display Home link', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      const homeLink = screen.getByRole('link', { name: /home/i });
      expect(homeLink).toBeInTheDocument();
      expect(homeLink).toHaveAttribute('href', '/');
    });

    it('should display Cart link', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      const cartLink = screen.getByRole('link', { name: /cart/i });
      expect(cartLink).toBeInTheDocument();
      expect(cartLink).toHaveAttribute('href', '/cart');
    });

    it('should display cart with zero items when cart is empty', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(0\)/i)).toBeInTheDocument();
    });

    it('should display correct item count when cart has single item', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 3,
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(3\)/i)).toBeInTheDocument();
    });

    it('should display correct total item count when cart has multiple items', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 2,
        },
        {
          productId: 2,
          name: 'Product 2',
          price: 49.99,
          quantity: 3,
        },
        {
          productId: 3,
          name: 'Product 3',
          price: 29.99,
          quantity: 1,
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      // 2 + 3 + 1 = 6
      expect(screen.getByText(/cart \(6\)/i)).toBeInTheDocument();
    });
  });

  describe('cart count calculation', () => {
    it('should sum quantities from all cart items', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 5,
        },
        {
          productId: 2,
          name: 'Product 2',
          price: 49.99,
          quantity: 10,
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(15\)/i)).toBeInTheDocument();
    });

    it('should handle single item with quantity 1', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 1,
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(1\)/i)).toBeInTheDocument();
    });

    it('should handle large quantity numbers', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 99,
        },
        {
          productId: 2,
          name: 'Product 2',
          price: 49.99,
          quantity: 1,
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(100\)/i)).toBeInTheDocument();
    });
  });

  describe('navigation links', () => {
    it('should have correct href for Home link', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      const homeLink = screen.getByRole('link', { name: /home/i });
      expect(homeLink).toHaveAttribute('href', '/');
    });

    it('should have correct href for Cart link', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      const cartLink = screen.getByRole('link', { name: /cart \(0\)/i });
      expect(cartLink).toHaveAttribute('href', '/cart');
    });
  });

  describe('edge cases', () => {
    it('should handle cart items without imageUrl', () => {
      // Arrange
      const mockCart: Cart = [
        {
          productId: 1,
          name: 'Product 1',
          price: 99.99,
          quantity: 2,
          // imageUrl is optional
        },
      ];
      vi.mocked(cartUtils.getCart).mockReturnValue(mockCart);

      // Act
      renderWithRouter();

      // Assert
      expect(screen.getByText(/cart \(2\)/i)).toBeInTheDocument();
    });

    it('should call getCart to retrieve cart data', () => {
      // Arrange
      vi.mocked(cartUtils.getCart).mockReturnValue([]);

      // Act
      renderWithRouter();

      // Assert
      expect(cartUtils.getCart).toHaveBeenCalled();
    });
  });
});
