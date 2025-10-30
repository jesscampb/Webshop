import { useParams, Link } from 'react-router-dom';

export default function OrderConfirmation() {
	const { id } = useParams();
	return (
		<div style={{ display: 'grid', gap: 12 }}>
			<h2>Thank you for your order!</h2>
			<p>Your order ID is <strong>#{id}</strong>.</p>
			<Link to="/">Back to home</Link>
		</div>
	);
}


