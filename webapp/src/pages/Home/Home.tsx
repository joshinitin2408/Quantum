import React, { useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { setToken, setUser } from '../../features/storeSlice/userSlice';
import GridCreator from '../../components/GridCreator/GridCreator';
import ButtonComponent from '../../components/Button/ButtonComponent';
import FormCreator from '../../components/FormCreator/FormCreator';
import MyForm from './Formik/MyForm';

const Home: React.FC = () => {
  const dispatch = useDispatch();
  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem('token');
    if (!token) {
      navigate('/login'); // Redirect to login if not authenticated
    }
  }, [navigate]);

  const handleLogout = () => {
    localStorage.removeItem('token');
    dispatch(setToken(null));
    dispatch(setUser(null));
    navigate('/login');
  };
  const columns = ['Name', 'Age', 'City'];
  const data = [
    { Name: 'Alice', Age: 25, City: 'New York' },
    { Name: 'Bob', Age: 30, City: 'Los Angeles' },
    { Name: 'Charlie', Age: 35, City: 'Chicago' },
    { Name: 'David', Age: 40, City: 'Houston' },
    { Name: 'Eve', Age: 45, City: 'Phoenix' },
    { Name: 'Frank', Age: 50, City: 'San Francisco' },
    { Name: 'Grace', Age: 55, City: 'Seattle' },
    { Name: 'Helen', Age: 60, City: 'Boston' },
    { Name: 'Ivy', Age: 65, City: 'Denver' },
    { Name: 'Jack', Age: 70, City: 'Dallas' },
  ];

  const handleSuccessClick = () => alert('Success Button Clicked!');
  const handleDangerClick = () => alert('Danger Button Clicked!');
  const handleWarningClick = () => alert('Warning Button Clicked!');

  const fields = [
    {
      name: 'name',
      label: 'Full Name',
      type: 'text',
      validation: { required: 'Name is required' },
      css: 'col-12 col-md-6',  // Full width on mobile, half width on medium screens and above
      placeholder: 'Enter your full name',
      defaultValue: 'John Doe',  // Default value
    },
    {
      name: 'email',
      label: 'Email Address',
      type: 'email',
      validation: {
        required: 'Email is required',
        pattern: {
          value: /^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}$/,
          message: 'Invalid email address',
        },
      },
      css: 'col-12 col-md-6',
      placeholder: 'Enter your email',
    },
    {
      name: 'message',
      label: 'Message',
      type: 'textarea',
      validation: { required: 'Message is required' },
      css: 'col-12',
      placeholder: 'Write your message here...',
    },
  ];


  const onSubmit = (data: any) => {
    console.log('Form Data:', data);
  };
  return (
    <>
      <div className="container mt-5 text-center">
        <h1>Welcome to Home Page</h1>
        <p>This is a protected route. You must be logged in to access it.</p>
        <button className="btn btn-danger" onClick={handleLogout}>Logout</button>
      </div>

      <h1>Dynamic Table Creator</h1>
      <GridCreator columns={columns} data={data} rowsPerPage={5} />

      <h1>Custom Button Component</h1>
      <ButtonComponent variant="success" text="Success" onClick={handleSuccessClick} />
      <ButtonComponent variant="danger" text="Danger" onClick={handleDangerClick} />
      <ButtonComponent variant="warning" text="Warning" onClick={handleWarningClick} />

      <h1>Dynamic Form Creator ReactHook</h1>
      <FormCreator fields={fields} onSubmit={onSubmit} />

      <h1>Dynamic Form Creator Formik</h1>
      <MyForm />
    </>
  );
};

export default Home;
