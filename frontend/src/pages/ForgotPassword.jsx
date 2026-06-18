import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './ForgotPassword.css';

export default function ForgotPassword() {
  const [email, setEmail] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const { forgotPassword } = useAuth();

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!email) {
      setError('Vui lòng điền địa chỉ email.');
      return;
    }

    try {
      setError('');
      setSuccess('');
      setSubmitting(true);
      await forgotPassword(email);
      setSuccess('Yêu cầu đặt lại mật khẩu đã được gửi! Vui lòng kiểm tra hộp thư email của bạn (bao gồm cả thư mục Spam/Quảng cáo).');
      setEmail('');
    } catch (err) {
      setError(err.message || 'Có lỗi xảy ra khi gửi yêu cầu. Vui lòng thử lại sau.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="forgot-password-page flex-center animate-fade">
      <div className="forgot-password-card">
        <div className="forgot-password-header text-center">
          <Link to="/" className="forgot-password-logo">
            FASHION<span className="accent-text">GANG</span>
          </Link>
          <p className="forgot-password-subtitle">Đặt lại mật khẩu tài khoản</p>
        </div>

        <p className="forgot-description">
          Nhập địa chỉ email liên kết với tài khoản của bạn. Chúng tôi sẽ gửi một liên kết bảo mật để thiết lập mật khẩu mới (có thời hạn trong 15 phút).
        </p>

        {error && <div className="auth-error-alert">{error}</div>}
        {success && <div className="auth-success-alert">{success}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="form-field">
            <label htmlFor="email">Địa chỉ Email của bạn</label>
            <input 
              type="email" 
              id="email"
              placeholder="name@example.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              disabled={submitting}
            />
          </div>

          <button 
            type="submit" 
            className="btn btn-accent btn-block auth-btn" 
            disabled={submitting}
          >
            {submitting ? 'Đang gửi yêu cầu...' : 'GỬI LIÊN KẾT ĐẶT LẠI'}
          </button>
        </form>

        <div className="auth-footer text-center">
          <Link to="/login" className="back-login-link">
            <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" style={{marginRight: '6px', verticalAlign: 'middle'}}><line x1="19" x2="5" y1="12" y2="12"></line><polyline points="12 19 5 12 12 5"></polyline></svg>
            Quay lại đăng nhập
          </Link>
        </div>
      </div>
    </div>
  );
}
