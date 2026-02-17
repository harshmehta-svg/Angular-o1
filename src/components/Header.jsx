import React from 'react';
import './Header.css';

/**
 * The Header component represents the application's header with navigation links.
 * 
 * @returns {JSX.Element} The JSX element representing the header.
 */
const Header = () => {
  return (
    <header className="app-header">
      <nav>
        <ul>
          <li><a href='#'>Existing Link 1</a></li>
          <li><a href='#'>Existing Link 2</a></li>
          <li><button className="home-v-button">Home-v</button></li>
        </ul>
      </nav>
    </header>
  );
};

export default Header;