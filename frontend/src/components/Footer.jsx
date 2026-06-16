import React from 'react';
import { Link } from 'react-router-dom';
import './Footer.css';

export default function Footer() {
  return (
    <footer className="site-footer">
      <div className="container footer-grid">
        
        {/* Branding & Socials */}
        <div className="footer-col branding-col">
          <h3 className="footer-logo">FASHION<span className="accent-text">GANG</span></h3>
          <p className="footer-desc">
            Thương hiệu thời trang nam hiện đại, phong cách và cá tính. Tỉ mỉ từ khâu chọn chất liệu đến hoàn thiện thiết kế.
          </p>
          <div className="social-links">
            <a href="https://facebook.com" target="_blank" rel="noreferrer" className="social-icon" aria-label="Facebook">
              <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M18 2h-3a5 5 0 0 0-5 5v3H7v4h3v8h4v-8h3l1-4h-4V7a1 1 0 0 1 1-1h3z"></path></svg>
            </a>
            <a href="https://instagram.com" target="_blank" rel="noreferrer" className="social-icon" aria-label="Instagram">
              <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><rect x="2" y="2" width="20" height="20" rx="5" ry="5"></rect><path d="M16 11.37A4 4 0 1 1 12.63 8 4 4 0 0 1 16 11.37z"></path><line x1="17.5" y1="6.5" x2="17.51" y2="6.5"></line></svg>
            </a>
            <a href="https://tiktok.com" target="_blank" rel="noreferrer" className="social-icon" aria-label="TikTok">
              <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M9 12a4 4 0 1 0 4 4V4a5 5 0 0 0 5 5"></path></svg>
            </a>
          </div>
        </div>

        {/* Quick Links */}
        <div className="footer-col">
          <h4 className="footer-title">Khám Phá</h4>
          <ul className="footer-links">
            <li><Link to="/collections/all">Tất Cả Sản Phẩm</Link></li>
            <li><Link to="/collections/all?filter=new">Hàng Mới Về</Link></li>
            <li><Link to="/collections/all?filter=bestseller">Bán Chạy Nhất</Link></li>
            <li><Link to="/collections/all?filter=outlet">Outlet - Sale 50%</Link></li>
          </ul>
        </div>

        {/* Customer Support */}
        <div className="footer-col">
          <h4 className="footer-title">Hỗ Trợ Khách Hàng</h4>
          <ul className="footer-links">
            <li><Link to="/pages/chinh-sach-doi-tra">Chính sách đổi trả 30 ngày</Link></li>
            <li><Link to="/pages/chinh-sach-bao-hanh">Chính sách bảo hành sản phẩm</Link></li>
            <li><Link to="/pages/huong-dan-size">Hướng dẫn chọn size chuẩn</Link></li>
            <li><Link to="/pages/faqs">Câu hỏi thường gặp (FAQs)</Link></li>
          </ul>
        </div>

        {/* Contact & Newsletter */}
        <div className="footer-col contact-col">
          <h4 className="footer-title">Đăng ký Nhận Bản Tin</h4>
          <p className="newsletter-text">Đăng ký để nhận thông tin ưu đãi và các bộ sưu tập mới sớm nhất.</p>
          <form className="newsletter-form" onSubmit={(e) => e.preventDefault()}>
            <input type="email" placeholder="Email của bạn..." className="newsletter-input" required />
            <button type="submit" className="newsletter-submit-btn">Đăng ký</button>
          </form>
          <div className="contact-details">
            <p><strong>Hotline:</strong> 1900-XXXX (9:00 - 22:00)</p>
            <p><strong>Địa chỉ:</strong> 123 Đường Thời Trang, Quận 1, TP. Hồ Chí Minh</p>
          </div>
        </div>

      </div>
      
      {/* Bottom Bar */}
      <div className="footer-bottom">
        <div className="container flex-between flex-wrap-mobile">
          <p className="copyright-text">&copy; {new Date().getFullYear()} FashionGang. All rights reserved.</p>
          <p className="payment-gateways-text">Thanh toán an toàn: COD, VNPAY, MOMO, Chuyển khoản ngân hàng</p>
        </div>
      </div>
    </footer>
  );
}
