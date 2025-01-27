// src/services/authApi.ts
import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

const BASE_URL = 'https://localhost:44343/api/'; // Replace with your actual API base URL

interface LoginCredentials {
  email: string;
  password: string;
}

interface SignupData {
  username: string;
  email: string;
  password: string;
}

interface AuthResponse {
  token: string;
  user: { id: number; username: string };
}

export const authApi = createApi({
  reducerPath: 'authApi', // Unique key for this slice in the Redux store
  baseQuery: fetchBaseQuery({
    baseUrl: BASE_URL,
  }),
  endpoints: (builder) => ({
    login: builder.mutation<AuthResponse, LoginCredentials>({
      query: (credentials) => ({
        url: 'Auth/Login', // Replace with your login API endpoint
        method: 'POST',
        body: credentials,
        headers: {
          'Content-Type': 'application/json', // Ensure JSON content type
        },
      }),
    }),
    signup: builder.mutation<AuthResponse, SignupData>({
      query: (userData) => ({
        url: 'Auth/SignUp', // Replace with your signup API endpoint
        method: 'POST',
        body: userData,
        headers: {
          'Content-Type': 'application/json', // Ensure JSON content type
        },
      }),
    }),
  }),
});

// Export the auto-generated hooks for the login and signup mutations
export const { useLoginMutation, useSignupMutation } = authApi;
