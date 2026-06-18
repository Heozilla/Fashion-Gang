import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Header.css';

export default function Header() {
  const [isScrolled, setIsScrolled] = useState(false);
  const [isSearchOpen, setIsSearchOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [isUserMenuOpen, setIsUserMenuOpen] = useState(false);

  const { user, logout } = useAuth();

  // Handle scroll detection
  useEffect(() => {
    const handleScroll = () => {
      if (window.scrollY > 20) {
        setIsScrolled(true);
      } else {
        setIsScrolled(false);
      }
    };
    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, []);

  return (
    <header className={`site-header ${isScrolled ? 'scrolled' : ''}`}>
      <div className="header-container">
        
        {/* Mobile Hamburger menu */}
        <div className="mobile-menu-btn hidden-lg">
          <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><line x1="4" x2="20" y1="12" y2="12"></line><line x1="4" x2="20" y1="6" y2="6"></line><line x1="4" x2="20" y1="18" y2="18"></line></svg>
        </div>

        {/* Brand Logo */}
        <div className="header-logo">
          <Link to="/">
            <span className="logo-text">FASHION<span className="accent-text">GANG</span></span>
          </Link>
        </div>

        {/* Main Desktop Navigation Menu */}
        <nav className="desktop-nav hidden-md">
          <ul className="nav-menu">
            <li className="menu-item has-mega">
              <Link to="/collections/all" className="menu-link">
                Sản phẩm
                <svg className="chevron-icon" xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round"><polyline points="6 9 12 15 18 9"></polyline></svg>
              </Link>
              
              {/* Mega Dropdown menu inspired by icondenim */}
              <div className="mega-menu">
                <div className="mega-container">
                  <div className="mega-column">
                    <h4 className="mega-title"><Link to="/collections/all">Tất cả sản phẩm</Link></h4>
                    <ul className="mega-sub">
                      <li><Link to="/collections/all?filter=new">Hàng mới về</Link></li>
                      <li><Link to="/collections/all?filter=bestseller">Bán chạy nhất</Link></li>
                      <li><Link to="/collections/all?filter=outlet">Outlet - Sale 50%</Link></li>
                    </ul>
                  </div>
                  <div className="mega-column">
                    <h4 className="mega-title"><Link to="/collections/all?category=ao">Áo Nam</Link></h4>
                    <ul className="mega-sub">
                      <li><Link to="/collections/all?category=ao-thun">Áo thun ngắn tay</Link></li>
                      <li><Link to="/collections/all?category=ao-polo">Áo polo Procool</Link></li>
                      <li><Link to="/collections/all?category=ao-somi">Áo sơ mi premium</Link></li>
                      <li><Link to="/collections/all?category=ao-khoac">Áo khoác denim</Link></li>
                    </ul>
                  </div>
                  <div className="mega-column">
                    <h4 className="mega-title"><Link to="/collections/all?category=quan">Quần Nam</Link></h4>
                    <ul className="mega-sub">
                      <li><Link to="/collections/all?category=quan-jean">Quần Jeans Airflex</Link></li>
                      <li><Link to="/collections/all?category=quan-short">Quần Shorts kaki</Link></li>
                      <li><Link to="/collections/all?category=quan-kaki">Quần dài Kaki</Link></li>
                    </ul>
                  </div>
                  <div className="mega-column image-column">
                    <div className="mega-promo-box">
                      <img src="https://images.unsplash.com/photo-1551028719-00167b16eac5?w=300&auto=format&fit=crop&q=80" alt="New Season" />
                      <div className="promo-overlay">
                        <span className="promo-tag">BST Mới</span>
                        <h5 className="promo-title">Retro Denim Collection</h5>
                        <Link to="/collections/all?category=ao-khoac" className="promo-btn">Xem ngay</Link>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </li>
            <li className="menu-item">
              <Link to="/collections/all?filter=new" className="menu-link">
                Hàng mới
                <span className="badge-tag new">New</span>
              </Link>
            </li>
            <li className="menu-item">
              <Link to="/collections/all?filter=bestseller" className="menu-link">Bán chạy</Link>
            </li>
            <li className="menu-item">
              <Link to="/collections/all?filter=outlet" className="menu-link highlight">
                Outlet
                <span className="badge-tag sale">-50%</span>
              </Link>
            </li>
          </ul>
        </nav>

        {/* Quick Action Icons */}
        <div className="header-actions">
          {/* Search Toggle */}
          <button 
            className="action-btn" 
            onClick={() => setIsSearchOpen(!isSearchOpen)}
            aria-label="Tìm kiếm"
          >
            <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
          </button>

          {/* User Profile / Menu */}
          {user ? (
            <div className="user-menu-wrapper" style={{ position: 'relative' }}>
              <button 
                className="action-btn user-profile-btn" 
                onClick={() => setIsUserMenuOpen(!isUserMenuOpen)}
                style={{ background: 'none', border: 'none', cursor: 'pointer', display: 'flex', alignItems: 'center' }}
                aria-label="Tài khoản"
              >
                {user.anhDaiDien ? (
                  <img 
                    src={user.anhDaiDien} 
                    alt={user.hoTen} 
                    style={{ width: '22px', height: '22px', borderRadius: '50%', objectFit: 'cover' }}
                  />
                ) : (
                  <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
                )}
              </button>
              
              {isUserMenuOpen && (
                <div className="user-dropdown-menu" style={{
                  position: 'absolute',
                  right: 0,
                  top: '100%',
                  marginTop: '10px',
                  backgroundColor: '#ffffff',
                  boxShadow: '0 4px 12px rgba(0,0,0,0.1)',
                  borderRadius: '4px',
                  padding: '10px 0',
                  minWidth: '160px',
                  zIndex: 1000,
                  border: '1px solid #eaeaea',
                  fontFamily: 'Montserrat, sans-serif'
                }}>
                  <div style={{
                    padding: '8px 16px',
                    borderBottom: '1px solid #f5f5f5',
                    fontSize: '12px',
                    fontWeight: '600',
                    color: '#111111'
                  }}>
                    Chào, {user.hoTen}
                  </div>
                  
                  {user.vaiTro === 'Admin' && (
                    <Link 
                      to="/admin" 
                      onClick={() => setIsUserMenuOpen(false)}
                      style={{
                        display: 'block',
                        padding: '10px 16px',
                        fontSize: '13px',
                        color: '#111111',
                        textDecoration: 'none',
                        transition: 'background-color 0.2s'
                      }}
                      onMouseEnter={(e) => e.target.style.backgroundColor = '#f9f9f9'}
                      onMouseLeave={(e) => e.target.style.backgroundColor = 'transparent'}
                    >
                      Trang quản trị
                    </Link>
                  )}
                  
                  <button 
                    onClick={() => {
                      logout();
                      setIsUserMenuOpen(false);
                    }}
                    style={{
                      display: 'block',
                      width: '100%',
                      textAlign: 'left',
                      padding: '10px 16px',
                      fontSize: '13px',
                      color: '#ff6310',
                      border: 'none',
                      backgroundColor: 'transparent',
                      cursor: 'pointer',
                      fontFamily: 'inherit',
                      fontWeight: '600',
                      transition: 'background-color 0.2s'
                    }}
                    onMouseEnter={(e) => e.target.style.backgroundColor = '#f9f9f9'}
                    onMouseLeave={(e) => e.target.style.backgroundColor = 'transparent'}
                  >
                    Đăng xuất
                  </button>
                </div>
              )}
            </div>
          ) : (
            <Link to="/login" className="action-btn" aria-label="Tài khoản">
              <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
            </Link>
          )}

          {/* Cart Quick Action */}
          <Link to="/cart" className="action-btn cart-btn" aria-label="Giỏ hàng">
            <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><path d="M6 2L3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4z"></path><line x1="3" y1="6" x2="21" y2="6"></line><path d="M16 10a4 4 0 0 1-8 0"></path></svg>
            <span className="cart-badge">0</span>
          </Link>
        </div>
      </div>

      {/* Floating Search Bar Drawer */}
      <div className={`search-drawer ${isSearchOpen ? 'open' : ''}`}>
        <div className="search-drawer-container">
          <input 
            type="text" 
            placeholder="Tìm kiếm sản phẩm thời trang..." 
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            className="search-drawer-input"
          />
          <button className="search-close-btn" onClick={() => setIsSearchOpen(false)}>
            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><line x1="18" x2="6" y1="6" y2="18"></line><line x1="6" x2="18" y1="6" y2="18"></line></svg>
          </button>
        </div>
      </div>
    </header>
  );
}
