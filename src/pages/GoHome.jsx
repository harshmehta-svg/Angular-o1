import React from 'react';
import Sidebar from '../components/Sidebar';

/**
 * GoHome page component.
 * 
 * @returns {JSX.Element} The GoHome page element.
 */
const GoHome = () => {
  return (
    <div className="go-home-page">
      <Sidebar />
      <main className="go-home-content">
        <h1>Go Home Page</h1>
      </main>
    </div>
  );
};

export default GoHome;