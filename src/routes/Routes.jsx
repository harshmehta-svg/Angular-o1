// src/routes/Routes.jsx
import React from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import GoHomePage from './pages/GoHomePage';
import Header from './components/Header';
import HomePage from './pages/HomePage'; // Assuming a HomePage component exists

const AppRoutes = () => {
  return (
    <BrowserRouter>
      <Header />
      <Routes>
        <Route path='/' element={<HomePage />} />
        <Route path='/go-home' element={<GoHomePage />} />
      </Routes>
    </BrowserRouter>
  );
};

export default AppRoutes;