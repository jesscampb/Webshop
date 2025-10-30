export type IsoDateString = string;

export interface ProductDTO {
	id: number;
	name: string;
	description: string;
	price: number;
	imageUrl?: string;
	inStock: boolean;
	createdAt: IsoDateString;
	updatedAt: IsoDateString;
}

export interface OrderItemDTO {
	productId: number;
	quantity: number;
	unitPrice: number;
	product?: ProductDTO;
}

export interface CreateOrderItemDTO {
	productId: number;
	quantity: number;
}

export interface CreateOrderDTO {
	customerName: string;
	customerEmail: string;
	items: CreateOrderItemDTO[];
	discountCode?: string;
}

export type OrderStatus = 'pending' | 'paid' | 'shipped' | 'cancelled';

export interface OrderDTO {
	id: number;
	status: OrderStatus;
	total: number;
	items: OrderItemDTO[];
	createdAt: IsoDateString;
	updatedAt: IsoDateString;
}

export interface PaginatedResponse<T> {
	items: T[];
	total: number;
	page: number;
	pageSize: number;
}

export interface DiscountValidationResponse {
	valid: boolean;
	discountAmount: number;
	code: string;
	error?: string;
}


