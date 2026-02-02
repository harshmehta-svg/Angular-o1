import React from 'react';
import { useNavigate } from 'react-router-dom';

/**
 * A reusable 'Go Home' button component that navigates to the 'Go Home' page.
 * 
 * @returns {JSX.Element} A button element that redirects to the 'Go Home' page when clicked.
 */
const GoHomeButton = () => {
  const navigate = useNavigate();

  /**
   * Handles the click event of the 'Go Home' button.
   * Navigates to the 'Go Home' page.
   */
  const handleClick = () => {
    navigate('/go-home');
  };

  return (
    <button 
      onClick={handleClick} 
      className="go-home-button"
    >
      Go Home
    </button>
  );
};

export default GoHomeButton;