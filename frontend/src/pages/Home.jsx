import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { mockProducts } from '../data/mockProducts';
import './Home.css';

export default function Home() {
  const [activeSlide, setActiveSlide] = useState(0);
  const bestSellers = mockProducts.filter(p => p.isBestSeller).slice(0, 4);

  const slides = [
    {
      image: 'https://images.unsplash.com/photo-1490481651871-ab68de25d43d?w=1600&auto=format&fit=crop&q=80',
      tag: 'New Season 2026',
      title: 'CHINH PHỤC PHONG CÁCH',
      subtitle: 'BST Đồ Hè Procool thấu khí tối đa, mát mẻ cả ngày dài năng động.',
      link: '/collections/all?category=ao-polo'
    },
    {
      image: 'https://images.unsplash.com/photo-1512436991641-6745cdb1723f?w=1600&auto=format&fit=crop&q=80',
      tag: 'Denim Signature',
      title: 'AIRFLEX™ SMART JEANS',
      subtitle: 'Quần Jeans co giãn đột phá, gọn nhẹ và ôm dáng hoàn hảo.',
      link: '/collections/all?category=quan-jean'
    }
  ];

  // Auto slide effect
  useEffect(() => {
    const interval = setInterval(() => {
      setActiveSlide(prev => (prev + 1) % slides.length);
    }, 6000);
    return () => clearInterval(interval);
  }, [slides.length]);

  return (
    <div className="home-page animate-fade">
      
      {/* Hero Slider */}
      <section className="hero-slider">
        {slides.map((slide, idx) => (
          <div 
            key={idx} 
            className={`slide ${activeSlide === idx ? 'active' : ''}`}
            style={{ backgroundImage: `url(${slide.image})` }}
          >
            <div className="slide-overlay flex-center">
              <div className="slide-content text-center">
                <span className="slide-tag">{slide.tag}</span>
                <h1 className="slide-title">{slide.title}</h1>
                <p className="slide-desc">{slide.subtitle}</p>
                <Link to={slide.link} className="btn btn-accent slide-btn">Mua ngay</Link>
              </div>
            </div>
          </div>
        ))}
        
        {/* Slider dots */}
        <div className="slider-dots">
          {slides.map((_, idx) => (
            <button 
              key={idx} 
              className={`dot-btn ${activeSlide === idx ? 'active' : ''}`}
              onClick={() => setActiveSlide(idx)}
              aria-label={`Slide ${idx + 1}`}
            />
          ))}
        </div>
      </section>

      {/* Featured Categories Grid */}
      <section className="featured-categories container">
        <h2 className="section-title text-center">Danh Mục Nổi Bật</h2>
        <p className="section-subtitle text-center">Khám phá các sản phẩm hot nhất mùa này</p>
        
        <div className="categories-grid grid-3">
          
          <div className="category-box">
            <img src="https://images.unsplash.com/photo-1617137968427-85924c800a22?w=600&auto=format&fit=crop&q=80" alt="Áo Nam" />
            <div className="cat-overlay">
              <h3 className="cat-title">Áo Nam</h3>
              <Link to="/collections/all?category=ao" className="cat-link">Xem Ngay</Link>
            </div>
          </div>

          <div className="category-box">
            <img src="https://images.unsplash.com/photo-1542272604-787c3835535d?w=600&auto=format&fit=crop&q=80" alt="Quần Nam" />
            <div className="cat-overlay">
              <h3 className="cat-title">Quần Nam</h3>
              <Link to="/collections/all?category=quan" className="cat-link">Xem Ngay</Link>
            </div>
          </div>

          <div className="category-box">
            <img src="https://images.unsplash.com/photo-1551028719-00167b16eac5?w=600&auto=format&fit=crop&q=80" alt="Áo Khoác" />
            <div className="cat-overlay">
              <h3 className="cat-title">Áo Khoác</h3>
              <Link to="/collections/all?category=ao-khoac" className="cat-link">Xem Ngay</Link>
            </div>
          </div>

        </div>
      </section>

      {/* Best Sellers Section */}
      <section className="best-sellers container">
        <h2 className="section-title text-center">Bán Chạy Nhất</h2>
        <p className="section-subtitle text-center">Nhận được sự tin tưởng và yêu thích từ đông đảo khách hàng</p>

        <div className="grid-4">
          {bestSellers.map(product => (
            <div key={product.id} className="product-card">
              
              <div className="card-images">
                <img src={product.images[0]} alt={product.name} className="primary-img" />
                {product.images[1] && (
                  <img src={product.images[1]} alt={`${product.name} back`} className="hover-img" />
                )}
                
                <div className="card-badges">
                  {product.isNew && <span className="card-badge new">New</span>}
                  {product.discount > 0 && (
                    <span className="card-badge discount">-{product.discount}%</span>
                  )}
                </div>

                <div className="card-action-overlay">
                  <button className="quick-add-btn">Thêm vào giỏ</button>
                </div>
              </div>

              <div className="card-details">
                <span className="card-category">{product.categoryName}</span>
                <h3 className="card-name">{product.name}</h3>
                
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
        
        <div className="view-more-container text-center">
          <Link to="/collections/all" className="btn btn-outline">Xem tất cả sản phẩm</Link>
        </div>
      </section>

      {/* Split Lookbook / Collection Banner */}
      <section className="lookbook-section">
        <div className="lookbook-split left-side">
          <img src="https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=800&auto=format&fit=crop&q=80" alt="Gang style" />
        </div>
        <div className="lookbook-split right-side flex-center">
          <div className="lookbook-content">
            <span className="lookbook-tag">FashionGang Denim</span>
            <h2 className="lookbook-title">BỀN BỈ & PHÓNG KHOÁNG</h2>
            <p className="lookbook-desc">
              Tôn vinh vẻ đẹp nam tính, phong trần thông qua những thiết kế Denim được chọn lọc sợi vải và mài wash thủ công tỉ mỉ. Nâng tầm cá tính của bạn với công nghệ sợi vải co giãn 4 chiều Airflex™ siêu nhẹ và thoáng mát.
            </p>
            <Link to="/collections/all?category=quan-jean" className="btn btn-primary">Khám phá bộ sưu tập</Link>
          </div>
        </div>
      </section>

    </div>
  );
}
