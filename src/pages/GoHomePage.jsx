import React from 'react';

/**
 * GoHomePage component.
 * 
 * This component represents the 'Go Home' page.
 * It is the target for the 'Go Home' button navigation from the Header.
 * 
 * @returns {JSX.Element} The 'Go Home' page component.
 */
const GoHomePage = () => {
  return (
    <div className="go-home-page">
      <h1>Welcome to Go Home Page</h1>
      <p>You have successfully navigated to the 'Go Home' page.</p>
    </div>
  );
};

export default GoHomePage;