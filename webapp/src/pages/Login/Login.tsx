import React, { useState, useEffect } from 'react';
import { useLoginMutation } from '../../features/api/authApi';
import { useDispatch } from 'react-redux';
import { setUser, setToken } from '../../features/storeSlice/userSlice';
import { useForm, SubmitHandler } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';

interface IFormInput {
  email: string;
  password: string;
}

const Login: React.FC = () => {
  const [error, setError] = useState<string | null>(null);
  const { register, handleSubmit, formState: { errors, isValid }, reset } = useForm<IFormInput>({ mode: 'onChange' });
  const [login, { isLoading }] = useLoginMutation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  // Check if token exists and navigate to home if it does
  useEffect(() => {
    const token = localStorage.getItem('token');
    if (token) {
      dispatch(setToken(token));
      navigate('/home'); // Redirect to the home page
    }
  }, [dispatch, navigate]);

  const onSubmit: SubmitHandler<IFormInput> = async (data) => {
    try {
      const response = await login(data);
      if (response?.data?.token) {
        localStorage.setItem('token', response.data.token);
        dispatch(setToken(response.data.token)); // Assuming 'token' exists in the response
        navigate('/home'); // Redirect to the home page
      } else {
        setError('Failed to login. Please try again.');
      }
    } catch (err: any) {
      setError(err?.data?.message || 'Failed to login. Please check your credentials and try again.');
    }
  };

  return (
    <div className="d-flex justify-content-center align-items-center min-vh-100">
      <div className="card p-4" style={{ width: '100%', maxWidth: '400px' }}>
        <h2 className="text-center mb-4">Login</h2>
        <form onSubmit={handleSubmit(onSubmit)}>
          <div className="mb-3">
            <label htmlFor="email" className="form-label">Email:</label>
            <input
              type="email"
              className="form-control"
              id="email"
              {...register('email', { required: 'Email is required' })}
            />
            {errors.email && <p className="text-danger">{errors.email.message}</p>}
          </div>
          <div className="mb-3">
            <label htmlFor="password" className="form-label">Password:</label>
            <input
              type="password"
              className="form-control"
              id="password"
              {...register('password', { required: 'Password is required' })}
            />
            {errors.password && <p className="text-danger">{errors.password.message}</p>}
          </div>
          {error && <p className="text-danger">{error}</p>}
          <button type="submit" className="btn btn-primary w-100" disabled={isLoading || !isValid}>
            {isLoading ? 'Logging in...' : 'Login'}
          </button>
        </form>
      </div>
    </div>
  );
};

export default Login;
