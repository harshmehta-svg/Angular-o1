import React from 'react';

/**
 * Header component that renders navigation links.
 *
 * @returns {JSX.Element} The header component.
 */
const Header = () => {
  return (
    <header>
      <nav>
        <ul>
          <li><a href='#'>Existing Link</a></li>
          <li><a href='#'>Home-v</a></li>
        </ul>
      </nav>
    </header>
  );
};

export default Header;