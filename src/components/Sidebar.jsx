import React, { useState } from 'react';
import styled from 'styled-components';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faBars, faTimes } from '@fortawesome/free-solid-svg-icons';

const SidebarContainer = styled.div`
  background-color: #f0f0f0;
  width: ${props => (props.collapsed ? '60px' : '250px')};
  height: 100vh;
  transition: width 0.3s ease-in-out;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  position: fixed;
  top: 0;
  left: 0;
  z-index: 1000;
  box-shadow: 2px 0px 5px rgba(0, 0, 0, 0.1);
`;

const CollapseButton = styled.button`
  background-color: transparent;
  border: none;
  padding: 15px;
  cursor: pointer;