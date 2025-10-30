import type { ProductDTO } from './dto';

export interface CartItem {
	productId: number;
	name: string;
	price: number;
	imageUrl?: string;
	quantity: number;
}

export type Cart = CartItem[];

export function productToCartItem(product: ProductDTO, quantity: number = 1): CartItem {
	return {
		productId: product.id,
		name: product.name,
		price: product.price,
		imageUrl: product.imageUrl,
		quantity,
	};
}


