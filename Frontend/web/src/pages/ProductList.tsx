import { useEffect, useState } from 'react';
import { listProducts } from '../api/products';
import type { ProductDTO } from '../types/dto';
import ProductCard from '../components/ProductCard';
import './ProductList.css';

export default function ProductList() {
	const [products, setProducts] = useState<ProductDTO[]>([]);
	const [loading, setLoading] = useState(true);
	useEffect(() => {
		listProducts({ page: 1, pageSize: 20 })
			.then((res) => {
				// Backend currently returns a plain array of products (not a paginated
				// response). Accept both shapes here to avoid runtime errors.
				const r = res as unknown;
				let items: ProductDTO[] = [];
				if (Array.isArray(r)) {
					items = r as ProductDTO[];
				} else if (typeof r === 'object' && r !== null) {
					const rr = r as { items?: ProductDTO[] };
					if (Array.isArray(rr.items)) items = rr.items;
				}
				setProducts(items);
			})
			.finally(() => setLoading(false));
	}, []);

	if (loading) return <p>Loading…</p>;
	return (
		<div className="product-grid">
			{products.map((p) => (
				<ProductCard key={p.id} product={p} />
			))}
		</div>
	);
}


