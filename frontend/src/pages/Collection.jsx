import React, { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { mockProducts, categories } from '../data/mockProducts';
import './Collection.css';

export default function Collection() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [filteredProducts, setFilteredProducts] = useState(mockProducts);
  
  // Filter States
  const [selectedCategory, setSelectedCategory] = useState('tat-ca-san-pham');
  const [selectedSizes, setSelectedSizes] = useState([]);
  const [selectedColors, setSelectedColors] = useState([]);
  const [priceRange, setPriceRange] = useState('all');
  const [sortBy, setSortBy] = useState('default');

  // Read URL query parameters initially
  useEffect(() => {
    const categoryParam = searchParams.get('category');
    const filterParam = searchParams.get('filter');

    if (categoryParam) {
      // Find matching category slug
      const foundCategory = categories.find(c => c.id === categoryParam || c.slug === categoryParam);
      if (foundCategory) {
        setSelectedCategory(foundCategory.slug);
      }
    } else {
      setSelectedCategory('tat-ca-san-pham');
    }

    if (filterParam === 'new') {
      setSortBy('newest');
    } else if (filterParam === 'bestseller') {
      setSortBy('bestseller');
    } else if (filterParam === 'outlet') {
      setPriceRange('outlet');
    } else {
      setPriceRange('all');
    }
  }, [searchParams]);

  // Apply filters and sorting
  useEffect(() => {
    let result = [...mockProducts];

    // 1. Filter by Category
    if (selectedCategory && selectedCategory !== 'tat-ca-san-pham') {
      result = result.filter(p => p.category === selectedCategory);
    }

    // 2. Filter by Sizes
    if (selectedSizes.length > 0) {
      result = result.filter(p => p.sizes.some(size => selectedSizes.includes(size)));
    }

    // 3. Filter by Colors
    if (selectedColors.length > 0) {
      result = result.filter(p => p.colors.some(color => selectedColors.includes(color.name)));
    }

    // 4. Filter by Price Range
    if (priceRange === 'under-250') {
      result = result.filter(p => p.price < 250000);
    } else if (priceRange === '250-400') {
      result = result.filter(p => p.price >= 250000 && p.price <= 400000);
    } else if (priceRange === 'above-400') {
      result = result.filter(p => p.price > 400000);
    } else if (priceRange === 'outlet') {
      result = result.filter(p => p.discount > 25); // high discount outlet items
    }

    // 5. Apply Sorting
    if (sortBy === 'price-asc') {
      result.sort((a, b) => a.price - b.price);
    } else if (sortBy === 'price-desc') {
      result.sort((a, b) => b.price - a.price);
    } else if (sortBy === 'newest') {
      result = result.filter(p => p.isNew);
    } else if (sortBy === 'bestseller') {
      result = result.filter(p => p.isBestSeller);
    }

    setFilteredProducts(result);
  }, [selectedCategory, selectedSizes, selectedColors, priceRange, sortBy]);

  // Toggle size helper
  const handleSizeToggle = (size) => {
    setSelectedSizes(prev => 
      prev.includes(size) ? prev.filter(s => s !== size) : [...prev, size]
    );
  };

  // Toggle color helper
  const handleColorToggle = (colorName) => {
    setSelectedColors(prev =>
      prev.includes(colorName) ? prev.filter(c => c !== colorName) : [...prev, colorName]
    );
  };

  // Clear all filters
  const handleClearFilters = () => {
    setSelectedCategory('tat-ca-san-pham');
    setSelectedSizes([]);
    setSelectedColors([]);
    setPriceRange('all');
    setSortBy('default');
    setSearchParams({});
  };

  // List of unique sizes and colors for filter indicators
  const allAvailableSizes = ['S', 'M', 'L', 'XL', 'XXL', '29', '30', '31', '32', '33', '34'];
  const allAvailableColors = [
    { name: 'Đen', hex: '#111111' },
    { name: 'Trắng', hex: '#ffffff' },
    { name: 'Xám', hex: '#888888' },
    { name: 'Xanh Navy', hex: '#1d2a44' },
    { name: 'Xanh Olive', hex: '#708090' },
    { name: 'Xanh Retro', hex: '#4f6d8a' },
    { name: 'Beige', hex: '#d2b48c' }
  ];

  return (
    <div className="collection-page animate-fade">
      
      {/* Banner Header */}
      <div className="collection-banner">
        <img 
          src="https://images.unsplash.com/photo-1441984904996-e0b6ba687e04?w=1600&auto=format&fit=crop&q=80" 
          alt="FashionGang Collection" 
          className="banner-img"
        />
        <div className="banner-overlay flex-center">
          <div className="banner-content text-center">
            <h1 className="banner-title">Tất Cả Sản Phẩm</h1>
            <p className="banner-subtitle">Thời trang trẻ - Phong cách riêng</p>
          </div>
        </div>
      </div>

      <div className="container collection-layout">
        
        {/* Left Side: Filter Sidebar */}
        <aside className="filters-sidebar">
          
          {/* Header filter controls */}
          <div className="sidebar-header flex-between">
            <h3 className="sidebar-title">Bộ lọc</h3>
            <button className="clear-filters-btn" onClick={handleClearFilters}>Xóa tất cả</button>
          </div>

          {/* Filter Group: Categories */}
          <div className="filter-group">
            <h4 className="filter-group-title">Danh mục</h4>
            <ul className="category-filter-list">
              {categories.map(cat => (
                <li key={cat.id}>
                  <button 
                    className={`category-filter-link ${selectedCategory === cat.slug ? 'active' : ''}`}
                    onClick={() => {
                      setSelectedCategory(cat.slug);
                      setSearchParams({ category: cat.id });
                    }}
                  >
                    {cat.name}
                  </button>
                </li>
              ))}
            </ul>
          </div>

          {/* Filter Group: Sizes */}
          <div className="filter-group">
            <h4 className="filter-group-title">Kích thước</h4>
            <div className="sizes-filter-grid">
              {allAvailableSizes.map(size => (
                <button
                  key={size}
                  className={`size-filter-box ${selectedSizes.includes(size) ? 'active' : ''}`}
                  onClick={() => handleSizeToggle(size)}
                >
                  {size}
                </button>
              ))}
            </div>
          </div>

          {/* Filter Group: Colors */}
          <div className="filter-group">
            <h4 className="filter-group-title">Màu sắc</h4>
            <div className="colors-filter-list">
              {allAvailableColors.map(color => (
                <button
                  key={color.name}
                  className={`color-filter-swatch ${selectedColors.includes(color.name) ? 'active' : ''}`}
                  style={{ backgroundColor: color.hex }}
                  onClick={() => handleColorToggle(color.name)}
                  title={color.name}
                >
                  <span className="sr-only">{color.name}</span>
                </button>
              ))}
            </div>
          </div>

          {/* Filter Group: Price */}
          <div className="filter-group">
            <h4 className="filter-group-title">Khoảng giá</h4>
            <div className="price-filter-list">
              <label className="price-radio">
                <input 
                  type="radio" 
                  name="price" 
                  value="all" 
                  checked={priceRange === 'all'}
                  onChange={() => setPriceRange('all')}
                />
                <span>Tất cả</span>
              </label>
              <label className="price-radio">
                <input 
                  type="radio" 
                  name="price" 
                  value="under-250" 
                  checked={priceRange === 'under-250'}
                  onChange={() => setPriceRange('under-250')}
                />
                <span>Dưới 250,000₫</span>
              </label>
              <label className="price-radio">
                <input 
                  type="radio" 
                  name="price" 
                  value="250-400" 
                  checked={priceRange === '250-400'}
                  onChange={() => setPriceRange('250-400')}
                />
                <span>250,000₫ - 400,000₫</span>
              </label>
              <label className="price-radio">
                <input 
                  type="radio" 
                  name="price" 
                  value="above-400" 
                  checked={priceRange === 'above-400'}
                  onChange={() => setPriceRange('above-400')}
                />
                <span>Trên 400,000₫</span>
              </label>
            </div>
          </div>

        </aside>

        {/* Right Side: Product Catalog */}
        <main className="catalog-content">
          
          {/* Controls Bar */}
          <div className="catalog-controls flex-between">
            <span className="results-count">Hiển thị <strong>{filteredProducts.length}</strong> sản phẩm</span>
            
            <div className="sorting-select-wrapper">
              <label htmlFor="sort-by">Sắp xếp:</label>
              <select 
                id="sort-by"
                value={sortBy}
                onChange={(e) => setSortBy(e.target.value)}
                className="sort-select"
              >
                <option value="default">Mặc định</option>
                <option value="bestseller">Bán chạy nhất</option>
                <option value="newest">Hàng mới về</option>
                <option value="price-asc">Giá: Thấp đến Cao</option>
                <option value="price-desc">Giá: Cao đến Thấp</option>
              </select>
            </div>
          </div>

          {/* Grid display */}
          {filteredProducts.length > 0 ? (
            <div className="grid-3">
              {filteredProducts.map(product => (
                <div key={product.id} className="product-card">
                  
                  {/* Image container & badging */}
                  <div className="card-images">
                    <img src={product.images[0]} alt={product.name} className="primary-img" />
                    {product.images[1] && (
                      <img src={product.images[1]} alt={`${product.name} back`} className="hover-img" />
                    )}
                    
                    {/* Badges */}
                    <div className="card-badges">
                      {product.isNew && <span className="card-badge new">New</span>}
                      {product.discount > 0 && (
                        <span className="card-badge discount">-{product.discount}%</span>
                      )}
                    </div>

                    {/* Quick actions overlay */}
                    <div className="card-action-overlay">
                      <button className="quick-add-btn">Thêm vào giỏ</button>
                    </div>
                  </div>

                  {/* Product Details */}
                  <div className="card-details">
                    <span className="card-category">{product.categoryName}</span>
                    <h3 className="card-name">{product.name}</h3>
                    
                    {/* Color swatches preview */}
                    <div className="card-colors">
                      {product.colors.map(color => (
                        <span 
                          key={color.name} 
                          className="color-dot" 
                          style={{ backgroundColor: color.hex }}
                          title={color.name}
                        />
                      ))}
                    </div>

                    {/* Prices */}
                    <div className="card-prices">
                      <span className="current-price">{product.price.toLocaleString('vi-VN')}₫</span>
                      {product.originalPrice > product.price && (
                        <span className="original-price">{product.originalPrice.toLocaleString('vi-VN')}₫</span>
                      )}
                    </div>
                  </div>

                </div>
              ))}
            </div>
          ) : (
            <div className="empty-catalog text-center">
              <svg className="empty-icon" xmlns="http://www.w3.org/2000/svg" width="64" height="64" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1" strokeLinecap="round" strokeLinejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="8" x2="16" y1="12" y2="12"></line></svg>
              <h3>Không tìm thấy sản phẩm nào</h3>
              <p>Thử xóa bộ lọc hoặc tìm kiếm các từ khóa khác xem sao nhé.</p>
              <button className="btn btn-primary" onClick={handleClearFilters}>Xóa bộ lọc</button>
            </div>
          )}

        </main>

      </div>
    </div>
  );
}
