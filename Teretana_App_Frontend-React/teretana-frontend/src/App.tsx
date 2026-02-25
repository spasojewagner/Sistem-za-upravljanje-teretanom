import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import AdminPage from './pages/AdminPage'
import KorisnikPage from './pages/KorisnikPage'
import { useAuthStore } from './store/authStore'

// Zaštićena ruta — ako nije ulogovan, šalje na /login
function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { user } = useAuthStore()
  return user ? <>{children}</> : <Navigate to="/login" replace />
}

// Ruta samo za Admin/Radnik/Trener — ako je Korisnik, šalje na /korisnik
function AdminRoute({ children }: { children: React.ReactNode }) {
  const { user } = useAuthStore()
  if (!user) return <Navigate to="/login" replace />
  if (user.role === 'Korisnik') return <Navigate to="/korisnik" replace />
  return <>{children}</>
}

// Ruta samo za Korisnik — ako je Admin/Radnik/Trener, šalje na /admin
function KorisnikRoute({ children }: { children: React.ReactNode }) {
  const { user } = useAuthStore()
  if (!user) return <Navigate to="/login" replace />
  if (user.role !== 'Korisnik') return <Navigate to="/admin" replace />
  return <>{children}</>
}

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />

        {/* Admin/Radnik/Trener panel */}
        <Route
          path="/admin"
          element={
            <AdminRoute>
              <AdminPage />
            </AdminRoute>
          }
        />

        {/* Obični korisnik — samo zahtev za učlanjenje */}
        <Route
          path="/korisnik"
          element={
            <KorisnikRoute>
              <KorisnikPage />
            </KorisnikRoute>
          }
        />

        {/* Fallback — nepoznata ruta */}
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App