import React from 'react';
import { useNavigate } from 'react-router-dom';

const GoHomeButton = () => {
  const navigate = useNavigate();

  const handleGoHome = () => {
    navigate('/');
  };

  return (
    <button onClick={handleGoHome}>Go Home</button>
  );
};

export default GoHomeButton;