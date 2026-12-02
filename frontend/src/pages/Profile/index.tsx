import { Navigate } from 'react-router';
import { useAuth } from '../../contexts/AuthContext/useAuth';

export function Profile() {
  const { isAuthenticated } = useAuth();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  return (
    <section className="mx-auto max-w-7xl px-6 py-8">
      <h1 className="text-2xl font-semibold text-(--text-primary)">
        My profile
      </h1>
    </section>
  );
}
