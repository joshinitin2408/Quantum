import React, { useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { setToken, setUser } from '../../features/storeSlice/userSlice';
import GridCreator from '../../components/GridCreator/GridCreator';
import ButtonComponent from '../../components/Button/ButtonComponent';
import FormCreator from '../../components/FormCreator/FormCreator';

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
  const columns = ['Name', 'Age', 'Country', 'City'];
  const data = [
    { Name: 'John Doe', Age: 30, Country: 'USA', City: "1" },
    { Name: 'Jane Smith', Age: 25, Country: 'UK', City: "1" },
    { Name: 'Sam Wilson', Age: 35, Country: 'Canada', City: "1" },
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
      <GridCreator columns={columns} data={data} />

      <h1>Custom Button Component</h1>
      <ButtonComponent variant="success" text="Success" onClick={handleSuccessClick} />
      <ButtonComponent variant="danger" text="Danger" onClick={handleDangerClick} />
      <ButtonComponent variant="warning" text="Warning" onClick={handleWarningClick} />

      <h1>Dynamic Form Creator</h1>
      <FormCreator fields={fields} onSubmit={onSubmit} />
    </>
  );
};

export default Home;
