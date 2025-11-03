import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import ProductCard from './ProductCard';
import * as cartUtils from '../utils/cart';
import * as cartTypes from '../types/cart';
import type { ProductDTO } from '../types/dto';

// Mock the cart utilities
vi.mock('../utils/cart', () => ({
  addToCart: vi.fn(),
}));

vi.mock('../types/cart', () => ({
  productToCartItem: vi.fn((product, quantity) => ({
    productId: product.id,
    name: product.name,
    price: product.price,
    imageUrl: product.imageUrl,
    quantity,
  })),
}));

describe('ProductCard', () => {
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

  // Helper function to render component with router
  const renderWithRouter = (product: ProductDTO) => {
    return render(
      <BrowserRouter>
        <ProductCard product={product} />
      </BrowserRouter>
    );
  };

  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('rendering', () => {
    it('should display product name', () => {
      // Arrange & Act
      renderWithRouter(mockProduct);

      // Assert
      expect(screen.getByText('Test Product')).toBeInTheDocument();
    });

    it('should display product description', () => {
      // Arrange & Act
      renderWithRouter(mockProduct);

      // Assert
      expect(screen.getByText('Test Description')).toBeInTheDocument();
    });

    it('should display product price with currency', () => {
      // Arrange & Act
      renderWithRouter(mockProduct);

      // Assert
      expect(screen.getByText('99.99 kr')).toBeInTheDocument();
    });

    it('should format price to two decimal places', () => {
      // Arrange
      const productWithWholePrice: ProductDTO = {
        ...mockProduct,
        price: 50,
      };

      // Act
      renderWithRouter(productWithWholePrice);

      // Assert
      expect(screen.getByText('50.00 kr')).toBeInTheDocument();
    });

    it('should display add to cart button', () => {
      // Arrange & Act
      renderWithRouter(mockProduct);

      // Assert
      const button = screen.getByRole('button', { name: /add to cart/i });
      expect(button).toBeInTheDocument();
    });

    it('should render product name as link to product detail page', () => {
      // Arrange & Act
      renderWithRouter(mockProduct);

      // Assert
      const link = screen.getByRole('link', { name: 'Test Product' });
      expect(link).toHaveAttribute('href', '/products/1');
    });
  });

  describe('interactions', () => {
    it('should call addToCart when button is clicked', () => {
      // Arrange
      renderWithRouter(mockProduct);
      const button = screen.getByRole('button', { name: /add to cart/i });

      // Act
      fireEvent.click(button);

      // Assert
      expect(cartTypes.productToCartItem).toHaveBeenCalledWith(mockProduct, 1);
      expect(cartUtils.addToCart).toHaveBeenCalledWith({
        productId: 1,
        name: 'Test Product',
        price: 99.99,
        imageUrl: '/images/test.jpg',
        quantity: 1,
      });
    });

    it('should add product with quantity of 1', () => {
      // Arrange
      renderWithRouter(mockProduct);
      const button = screen.getByRole('button', { name: /add to cart/i });

      // Act
      fireEvent.click(button);

      // Assert
      expect(cartTypes.productToCartItem).toHaveBeenCalledWith(mockProduct, 1);
    });

    it('should call addToCart only once per click', () => {
      // Arrange
      renderWithRouter(mockProduct);
      const button = screen.getByRole('button', { name: /add to cart/i });

      // Act
      fireEvent.click(button);

      // Assert
      expect(cartUtils.addToCart).toHaveBeenCalledTimes(1);
    });

    it('should call addToCart multiple times when button clicked multiple times', () => {
      // Arrange
      renderWithRouter(mockProduct);
      const button = screen.getByRole('button', { name: /add to cart/i });

      // Act
      fireEvent.click(button);
      fireEvent.click(button);
      fireEvent.click(button);

      // Assert
      expect(cartUtils.addToCart).toHaveBeenCalledTimes(3);
    });
  });

  describe('edge cases', () => {
    it('should handle product without imageUrl', () => {
      // Arrange
      const productWithoutImage: ProductDTO = {
        ...mockProduct,
        imageUrl: undefined,
      };

      // Act
      renderWithRouter(productWithoutImage);

      // Assert
      expect(screen.getByText('Test Product')).toBeInTheDocument();
      expect(screen.getByText('99.99 kr')).toBeInTheDocument();
    });

    it('should handle very long product name', () => {
      // Arrange
      const productWithLongName: ProductDTO = {
        ...mockProduct,
        name: 'This is a very long product name that might wrap to multiple lines in the UI',
      };

      // Act
      renderWithRouter(productWithLongName);

      // Assert
      expect(screen.getByText('This is a very long product name that might wrap to multiple lines in the UI')).toBeInTheDocument();
    });

    it('should handle very long description', () => {
      // Arrange
      const productWithLongDesc: ProductDTO = {
        ...mockProduct,
        description: 'This is a very long description that contains a lot of text and might need to be truncated or wrapped in the actual UI implementation.',
      };

      // Act
      renderWithRouter(productWithLongDesc);

      // Assert
      expect(screen.getByText(/This is a very long description/)).toBeInTheDocument();
    });

    it('should handle decimal price with many decimal places', () => {
      // Arrange
      const productWithPrecisePrice: ProductDTO = {
        ...mockProduct,
        price: 99.999,
      };

      // Act
      renderWithRouter(productWithPrecisePrice);

      // Assert
      // toFixed(2) should round to 100.00
      expect(screen.getByText('100.00 kr')).toBeInTheDocument();
    });

    it('should handle different product IDs in link', () => {
      // Arrange
      const productWithDifferentId: ProductDTO = {
        ...mockProduct,
        id: 42,
      };

      // Act
      renderWithRouter(productWithDifferentId);

      // Assert
      const link = screen.getByRole('link', { name: mockProduct.name });
      expect(link).toHaveAttribute('href', '/products/42');
    });
  });
});
