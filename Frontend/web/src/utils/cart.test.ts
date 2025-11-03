import { describe, it, expect, beforeEach, vi } from 'vitest';
import {
  getCart,
  setCart,
  addToCart,
  updateQuantity,
  removeFromCart,
  clearCart,
  getSubtotal,
} from './cart';
import type { Cart, CartItem } from '../types/cart';

describe('cart utilities', () => {
  // Mock localStorage
  const localStorageMock = (() => {
    let store: Record<string, string> = {};

    return {
      getItem: (key: string) => store[key] || null,
      setItem: (key: string, value: string) => {
        store[key] = value;
      },
      removeItem: (key: string) => {
        delete store[key];
      },
      clear: () => {
        store = {};
      },
    };
  })();

  beforeEach(() => {
    // Reset localStorage before each test
    localStorageMock.clear();
    Object.defineProperty(globalThis, 'localStorage', {
      value: localStorageMock,
      writable: true,
    });

    // Mock window.dispatchEvent to prevent errors
    Object.defineProperty(globalThis, 'window', {
      value: {
        dispatchEvent: vi.fn(),
      },
      writable: true,
    });
  });

  describe('getCart', () => {
    it('should return empty array when cart is empty', () => {
      // Arrange
      // (localStorage is empty)

      // Act
      const result = getCart();

      // Assert
      expect(result).toEqual([]);
    });

    it('should return cart items when cart exists', () => {
      // Arrange
      const mockCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
      ];
      localStorage.setItem('cart', JSON.stringify(mockCart));

      // Act
      const result = getCart();

      // Assert
      expect(result).toEqual(mockCart);
      expect(result).toHaveLength(2);
    });

    it('should return empty array when localStorage has invalid JSON', () => {
      // Arrange
      localStorage.setItem('cart', 'invalid-json-{]');

      // Act
      const result = getCart();

      // Assert
      expect(result).toEqual([]);
    });
  });

  describe('setCart', () => {
    it('should save cart to localStorage', () => {
      // Arrange
      const mockCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 1 },
      ];

      // Act
      setCart(mockCart);

      // Assert
      const stored = JSON.parse(localStorage.getItem('cart')!);
      expect(stored).toEqual(mockCart);
    });

    it('should overwrite existing cart', () => {
      // Arrange
      const oldCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 1 },
      ];
      const newCart: Cart = [
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 3 },
      ];
      setCart(oldCart);

      // Act
      setCart(newCart);

      // Assert
      const stored = JSON.parse(localStorage.getItem('cart')!);
      expect(stored).toEqual(newCart);
      expect(stored).toHaveLength(1);
      expect(stored[0].productId).toBe(2);
    });

    it('should dispatch cart event when cart is updated', () => {
      // Arrange
      const mockCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 1 },
      ];

      // Act
      setCart(mockCart);

      // Assert
      expect(window.dispatchEvent).toHaveBeenCalledWith(expect.any(Event));
    });
  });

  describe('addToCart', () => {
    it('should add new item when cart is empty', () => {
      // Arrange
      const item: CartItem = {
        productId: 1,
        name: 'Test Product',
        price: 99.99,
        quantity: 2,
      };

      // Act
      addToCart(item);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0]).toEqual(item);
    });

    it('should add new item when cart has other items', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 1 },
      ];
      setCart(existingCart);
      const newItem: CartItem = {
        productId: 2,
        name: 'Product 2',
        price: 49.99,
        quantity: 3,
      };

      // Act
      addToCart(newItem);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(2);
      expect(cart[1]).toEqual(newItem);
    });

    it('should increment quantity when item already exists', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
      ];
      setCart(existingCart);
      const additionalItem: CartItem = {
        productId: 1,
        name: 'Product 1',
        price: 99.99,
        quantity: 3,
      };

      // Act
      addToCart(additionalItem);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].quantity).toBe(5); // 2 + 3
      expect(cart[0].productId).toBe(1);
    });

    it('should preserve other items when adding duplicate', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 1 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 2 },
      ];
      setCart(existingCart);
      const additionalItem: CartItem = {
        productId: 1,
        name: 'Product 1',
        price: 99.99,
        quantity: 1,
      };

      // Act
      addToCart(additionalItem);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(2);
      expect(cart[0].quantity).toBe(2); // 1 + 1
      expect(cart[1].quantity).toBe(2); // Unchanged
    });
  });

  describe('updateQuantity', () => {
    it('should update quantity when item exists', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
      ];
      setCart(existingCart);

      // Act
      updateQuantity(1, 5);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].quantity).toBe(5);
    });

    it('should remove item when quantity is zero', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
      ];
      setCart(existingCart);

      // Act
      updateQuantity(1, 0);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].productId).toBe(2);
    });

    it('should remove item when quantity is negative', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
      ];
      setCart(existingCart);

      // Act
      updateQuantity(1, -5);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].productId).toBe(2);
    });

    it('should do nothing when item does not exist', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
      ];
      setCart(existingCart);

      // Act
      updateQuantity(999, 5);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].quantity).toBe(2); // Unchanged
    });

    it('should preserve other items when updating quantity', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 3 },
        { productId: 3, name: 'Product 3', price: 29.99, quantity: 1 },
      ];
      setCart(existingCart);

      // Act
      updateQuantity(2, 10);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(3);
      expect(cart[0].quantity).toBe(2); // Unchanged
      expect(cart[1].quantity).toBe(10); // Updated
      expect(cart[2].quantity).toBe(1); // Unchanged
    });
  });

  describe('removeFromCart', () => {
    it('should remove item when it exists', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
      ];
      setCart(existingCart);

      // Act
      removeFromCart(1);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].productId).toBe(2);
    });

    it('should do nothing when item does not exist', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
      ];
      setCart(existingCart);

      // Act
      removeFromCart(999);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(1);
      expect(cart[0].productId).toBe(1);
    });

    it('should handle removing from empty cart', () => {
      // Arrange
      // (cart is empty)

      // Act
      removeFromCart(1);

      // Assert
      const cart = getCart();
      expect(cart).toEqual([]);
    });

    it('should preserve other items when removing item', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
        { productId: 3, name: 'Product 3', price: 29.99, quantity: 5 },
      ];
      setCart(existingCart);

      // Act
      removeFromCart(2);

      // Assert
      const cart = getCart();
      expect(cart).toHaveLength(2);
      expect(cart[0].productId).toBe(1);
      expect(cart[1].productId).toBe(3);
    });
  });

  describe('clearCart', () => {
    it('should clear all items from cart', () => {
      // Arrange
      const existingCart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 49.99, quantity: 1 },
      ];
      setCart(existingCart);

      // Act
      clearCart();

      // Assert
      const cart = getCart();
      expect(cart).toEqual([]);
    });

    it('should handle clearing already empty cart', () => {
      // Arrange
      // (cart is already empty)

      // Act
      clearCart();

      // Assert
      const cart = getCart();
      expect(cart).toEqual([]);
    });
  });

  describe('getSubtotal', () => {
    it('should return zero when cart is empty', () => {
      // Arrange
      // (cart is empty)

      // Act
      const result = getSubtotal();

      // Assert
      expect(result).toBe(0);
    });

    it('should calculate correct subtotal for single item', () => {
      // Arrange
      const cart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 2 },
      ];
      setCart(cart);

      // Act
      const result = getSubtotal();

      // Assert
      expect(result).toBe(199.98); // 99.99 * 2
    });

    it('should calculate correct subtotal for multiple items', () => {
      // Arrange
      const cart: Cart = [
        { productId: 1, name: 'Product 1', price: 100, quantity: 2 },
        { productId: 2, name: 'Product 2', price: 50, quantity: 3 },
        { productId: 3, name: 'Product 3', price: 25, quantity: 1 },
      ];
      setCart(cart);

      // Act
      const result = getSubtotal();

      // Assert
      expect(result).toBe(375); // (100*2) + (50*3) + (25*1) = 200 + 150 + 25
    });

    it('should accept cart parameter instead of reading from localStorage', () => {
      // Arrange
      const storedCart: Cart = [
        { productId: 1, name: 'Product 1', price: 100, quantity: 1 },
      ];
      const paramCart: Cart = [
        { productId: 2, name: 'Product 2', price: 50, quantity: 2 },
      ];
      setCart(storedCart);

      // Act
      const result = getSubtotal(paramCart);

      // Assert
      expect(result).toBe(100); // 50 * 2, not from localStorage
    });

    it('should handle decimal prices correctly', () => {
      // Arrange
      const cart: Cart = [
        { productId: 1, name: 'Product 1', price: 99.99, quantity: 3 },
        { productId: 2, name: 'Product 2', price: 49.95, quantity: 2 },
      ];
      setCart(cart);

      // Act
      const result = getSubtotal();

      // Assert
      expect(result).toBeCloseTo(399.87, 2); // (99.99*3) + (49.95*2) = 299.97 + 99.90
    });

    it('should return zero when cart parameter is empty array', () => {
      // Arrange
      const emptyCart: Cart = [];

      // Act
      const result = getSubtotal(emptyCart);

      // Assert
      expect(result).toBe(0);
    });
  });
});
