import httpClient from './http';
import type { CreateOrderDTO, OrderDTO, PaginatedResponse } from '../types/dto';

// Backend returns a lightweight confirmation object after creating an order.
// The C# DTO uses PascalCase (OrderId) but JSON will typically be camelCase (orderId).
export interface OrderConfirmationDTO {
	orderId: number;
	subtotal: number;
	discountAmount: number;
	total: number;
	paymentStatus: string;
	paymentTransactionId?: string;
	createdAt: string;
}

export interface ListOrdersParams {
	page?: number;
	pageSize?: number;
	status?: string;
}

export async function createOrder(payload: CreateOrderDTO): Promise<OrderConfirmationDTO> {
	const { data } = await httpClient.post<OrderConfirmationDTO>('/api/Orders', payload);
	return data;
}

export async function getOrderById(orderId: number): Promise<OrderDTO> {
	const { data } = await httpClient.get<OrderDTO>(`/api/Orders/${orderId}`);
	return data;
}

export async function listOrders(params: ListOrdersParams = {}): Promise<PaginatedResponse<OrderDTO>> {
	const { data } = await httpClient.get<PaginatedResponse<OrderDTO>>('/api/Orders', { params });
	return data;
}


