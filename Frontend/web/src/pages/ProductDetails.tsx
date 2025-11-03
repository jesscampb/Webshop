import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getProductById } from '../api/products';
import type { ProductDTO } from '../types/dto';
import { addToCart } from '../utils/cart';
import { productToCartItem } from '../types/cart';

export default function ProductDetails() {
	const { id } = useParams();
	const productId = Number(id);
	const [product, setProduct] = useState<ProductDTO | null>(null);
	const [loading, setLoading] = useState(true);

	useEffect(() => {
		if (!productId) return;
		getProductById(productId)
			.then(setProduct)
			.catch(() => setProduct(null))
			.finally(() => setLoading(false));
	}, [productId]);

	if (loading) return <p>Loading…</p>;
	if (!product) return <p>Product not found.</p>;
	return (
		<div style={{ display: 'grid', gap: 12 }}>
			<h2>{product.name}</h2>
			<p>{product.description}</p>
			<p><strong>{product.price.toFixed(2)} kr</strong></p>
			<button onClick={() => addToCart(productToCartItem(product, 1))}>Add to cart</button>
		</div>
	);
}


