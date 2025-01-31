import React from 'react';
import 'bootstrap/dist/css/bootstrap.min.css';
import 'bootstrap/dist/js/bootstrap.bundle.min.js';  // Import Bootstrap JS
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Layout from './components/Layout/Layout';
import Login from './pages/Login/Login';
import ProtectedRoute from './components/ProtectedRoute';
import Counter from './pages/Counter/Counter';
import Home from './pages/Home/Home';
// import Dashboard from './components/Dashboard';
const protectedRoutes = [
  { path: '/home', component: <Home /> },
  { path: '/counter', component: <Counter /> },
  // { path: '/dashboard', component: <Dashboard /> },
];



const App: React.FC = () => {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<Login />} />

        {/* Protected routes wrapped inside Layout */}
        <Route element={<Layout />}>
          {protectedRoutes.map(({ path, component }) => (
            <Route key={path} path={path} element={<ProtectedRoute>{component}</ProtectedRoute>} />
          ))}
        </Route>

        {/* Catch-all for undefined routes */}
        <Route path="*" element={<h1>Page Not Found</h1>} />
      </Routes>
    </Router>
  );
};

export default App;
