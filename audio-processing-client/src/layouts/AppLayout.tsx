import { useState } from 'react';
import { NavLink, Outlet } from 'react-router-dom';

import DotGrid from '../shared/components/DotGrid';
import { useUser } from '../shared/context/UserContext';

const getInitials = (value: string) => {
  const trimmed = value.trim();
  if (!trimmed) return 'US';
  return trimmed.slice(0, 2).toUpperCase();
};

export const AppLayout = () => {
  const { userId } = useUser();
  const [isMenuOpen, setIsMenuOpen] = useState(false);

  const closeMenu = () => setIsMenuOpen(false);
  const toggleMenu = () => setIsMenuOpen(prev => !prev);

  return (
    <div className="app-frame">
      <div className="app-background" aria-hidden="true">
        <DotGrid
          dotSize={4}
          gap={18}
          baseColor="#15223a"
          activeColor="#26d7ff"
          proximity={160}
          shockRadius={260}
          shockStrength={0.7}
          resistance={0.9}
          returnDuration={1.6}
        />
      </div>
      <div className="app-shell">
      <header className="site-header">
        <div className="header-left">
          <div className="brand">
            <span className="brand-dot" />
            AudioFlow
          </div>
          <button
            className={`menu-toggle ${isMenuOpen ? 'open' : ''}`}
            type="button"
            aria-label="Toggle navigation menu"
            aria-expanded={isMenuOpen}
            aria-controls="mobile-menu"
            onClick={toggleMenu}
          >
            <span className="menu-bar" />
            <span className="menu-bar" />
            <span className="menu-bar" />
          </button>
        </div>
        <nav className="nav-links">
          <NavLink className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')} to="/" end>
            Home
          </NavLink>
          <NavLink className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')} to="/upload">
            Upload
          </NavLink>
          <NavLink className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')} to="/history">
            History
          </NavLink>
        </nav>
        <div className="header-actions">
          <div className="user-chip">{getInitials(userId)}</div>
        </div>

        <div id="mobile-menu" className={`mobile-menu ${isMenuOpen ? 'open' : ''}`}>
          <nav className="nav-links mobile-nav">
            <NavLink
              className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}
              to="/"
              end
              onClick={closeMenu}
            >
              Home
            </NavLink>
            <NavLink
              className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}
              to="/upload"
              onClick={closeMenu}
            >
              Upload
            </NavLink>
            <NavLink
              className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}
              to="/history"
              onClick={closeMenu}
            >
              History
            </NavLink>
          </nav>
          <div className="header-actions mobile-actions">
            <div className="user-chip">{getInitials(userId)}</div>
          </div>
        </div>
      </header>

        <main className="page-content">
          <Outlet />
        </main>
      </div>
    </div>
  );
};
