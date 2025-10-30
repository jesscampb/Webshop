import httpClient from './http';
import type { PaginatedResponse, ProductDTO } from '../types/dto';

export interface ListProductsParams {
	page?: number;
	pageSize?: number;
	search?: string;
}

export async function listProducts(params: ListProductsParams = {}): Promise<PaginatedResponse<ProductDTO>> {
	// The backend controller is `ProductsController` (route: api/[controller]).
	// ASP.NET Core routing is case-insensitive, but some environments/tools
	// or developer expectations may use a capitalized controller name. Use
	// `/api/Products` to match the controller class name exactly.
	const { data } = await httpClient.get<PaginatedResponse<ProductDTO>>('/api/Products', { params });
	return data;
}

export async function getProductById(productId: number): Promise<ProductDTO> {
	const { data } = await httpClient.get<ProductDTO>(`/api/Products/${productId}`);
	return data;
}


