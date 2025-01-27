import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Login from './pages/Login/Login';
import ProtectedRoute from './components/ProtectedRoute';
import Counter from './pages/counter/Counter';
// import Home from './components/Home';
// import Dashboard from './components/Dashboard';

const protectedRoutes = [
  // { path: '/home', component: <Home /> },
  { path: '/counter', component: <Counter /> },
  // { path: '/dashboard', component: <Dashboard /> },
];

const App: React.FC = () => {
  return (
    <Router>
      <Routes>
        <Route path="/login" element={<Login />} />
        
        {/* Map protected routes dynamically */}
        {protectedRoutes.map(({ path, component }) => (
          <Route key={path} path={path} element={<ProtectedRoute>{component}</ProtectedRoute>} />
        ))}
        
        {/* Catch-all for undefined routes */}
        <Route path="*" element={<h1>Page Not Found</h1>} />
      </Routes>
    </Router>
  );
};

export default App;
