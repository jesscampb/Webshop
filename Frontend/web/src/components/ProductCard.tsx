import { Link } from 'react-router-dom';
import type { ProductDTO } from '../types/dto';
import { addToCart } from '../utils/cart';
import { productToCartItem } from '../types/cart';

interface Props {
	product: ProductDTO;
}

export default function ProductCard({ product }: Props) {
	return (
		<div style={{ border: '1px solid #eee', padding: 12, borderRadius: 6 }}>
			<Link to={`/products/${product.id}`} style={{ textDecoration: 'none', color: 'inherit' }}>
				<h3>{product.name}</h3>
			</Link>
			<p>{product.description}</p>
			<p><strong>{product.price.toFixed(2)} kr</strong></p>
			<button onClick={() => addToCart(productToCartItem(product, 1))}>Add to cart</button>
		</div>
	);
}


