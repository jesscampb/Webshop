import { useEffect, useState } from 'react';
import { listProducts } from '../api/products';
import type { ProductDTO } from '../types/dto';
import ProductCard from '../components/ProductCard';
import './ProductList.css';

export default function ProductList() {
	const [products, setProducts] = useState<ProductDTO[]>([]);
	const [loading, setLoading] = useState(true);
	const [search, setSearch] = useState('');
	const [minPrice, setMinPrice] = useState('');
	const [maxPrice, setMaxPrice] = useState('');

	useEffect(() => {
		const params: Record<string, unknown> = { page: 1, pageSize: 100 };
		if (search.trim()) params.search = search.trim();
		if (minPrice.trim()) params.minPrice = parseFloat(minPrice);
		if (maxPrice.trim()) params.maxPrice = parseFloat(maxPrice);

		listProducts(params)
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
			.catch(() => setProducts([]))
			.finally(() => setLoading(false));
	}, [search, minPrice, maxPrice]);

	return (
		<div style={{ display: 'flex', flexDirection: 'column', height: '100%' }}>
			{/* Search/Filter Controls - Fixed at top */}
			<div style={{ 
				display: 'flex', 
				gap: 8, 
				flexWrap: 'wrap', 
				alignItems: 'flex-end',
				padding: '16px',
				backgroundColor: 'white',
				borderBottom: '1px solid #eee',
				position: 'sticky',
				top: 0,
				zIndex: 10
			}}>
				<label style={{ flex: '1 1 200px' }}>
					Search
					<input 
						type="text"
						value={search}
						onChange={(e) => setSearch(e.target.value)}
						placeholder="Search products..."
						style={{ width: '100%' }}
					/>
				</label>
				<label style={{ flex: '0 1 120px' }}>
					Min Price
					<input 
						type="number"
						value={minPrice}
						onChange={(e) => setMinPrice(e.target.value)}
						placeholder="0"
						style={{ width: '100%' }}
					/>
				</label>
				<label style={{ flex: '0 1 120px' }}>
					Max Price
					<input 
						type="number"
						value={maxPrice}
						onChange={(e) => setMaxPrice(e.target.value)}
						placeholder="999"
						style={{ width: '100%' }}
					/>
				</label>
				<button 
					type="button"
					onClick={() => {
						setSearch('');
						setMinPrice('');
						setMaxPrice('');
					}}
					style={{ height: 'fit-content' }}
				>
					Clear
				</button>
			</div>

			{/* Product Grid - Scrollable content area */}
			<div style={{ flex: 1, padding: '16px', overflow: 'auto' }}>
				{loading ? (
					<p>Loading…</p>
				) : (
					<div className="product-grid">
						{products.length === 0 ? (
							<p>No products found.</p>
						) : (
							products.map((p) => (
								<ProductCard key={p.id} product={p} />
							))
						)}
					</div>
				)}
			</div>
		</div>
	);
}


