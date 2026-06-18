import React, { useState, useEffect } from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Login.css';

export default function Login() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [rememberMe, setRememberMe] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const { user, login, socialLogin } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  // If already logged in, redirect depending on role
  useEffect(() => {
    if (user) {
      redirectUser(user.vaiTro);
    }
  }, [user]);

  const redirectUser = (role) => {
    if (role === 'Admin') {
      navigate('/admin', { replace: true });
    } else {
      // Default path from location state or root
      const from = location.state?.from?.pathname || '/';
      navigate(from, { replace: true });
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!email || !password) {
      setError('Vui lòng điền đầy đủ email và mật khẩu.');
      return;
    }

    try {
      setError('');
      setSubmitting(true);
      const res = await login(email, password, rememberMe);
      redirectUser(res.user.vaiTro);
    } catch (err) {
      setError(err.message || 'Email hoặc mật khẩu không chính xác.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleSocialLogin = async (provider) => {
    try {
      setError('');
      setSubmitting(true);
      const res = await socialLogin(provider);
      redirectUser(res.user.vaiTro);
    } catch (err) {
      setError(err.message || `Lỗi khi đăng nhập bằng ${provider}.`);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="login-page flex-center animate-fade">
      <div className="login-card">
        <div className="login-header text-center">
          <Link to="/" className="login-logo">
            FASHION<span className="accent-text">GANG</span>
          </Link>
          <p className="login-subtitle">Chào mừng bạn trở lại! Vui lòng đăng nhập để tiếp tục.</p>
        </div>

        {error && <div className="auth-error-alert">{error}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="form-field">
            <label htmlFor="email">Địa chỉ Email</label>
            <input 
              type="email" 
              id="email"
              placeholder="name@example.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div className="form-field">
            <div className="flex-between">
              <label htmlFor="password">Mật khẩu</label>
              <Link to="/forgot-password" className="forgot-pwd-link">Quên mật khẩu?</Link>
            </div>
            <div className="password-input-wrapper">
              <input 
                type={showPassword ? 'text' : 'password'} 
                id="password"
                placeholder="Nhập mật khẩu..."
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
              <button 
                type="button" 
                className="password-toggle"
                onClick={() => setShowPassword(!showPassword)}
                tabIndex="-1"
              >
                {showPassword ? (
                  <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path><line x1="1" y1="1" x2="23" y2="23"></line></svg>
                ) : (
                  <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>
                )}
              </button>
            </div>
          </div>

          <div className="flex-between remember-me-container">
            <label className="checkbox-label">
              <input 
                type="checkbox" 
                checked={rememberMe}
                onChange={(e) => setRememberMe(e.target.checked)}
              />
              <span className="checkbox-text">Ghi nhớ đăng nhập</span>
            </label>
          </div>

          <button 
            type="submit" 
            className="btn btn-accent btn-block auth-btn" 
            disabled={submitting}
          >
            {submitting ? 'Đang xử lý...' : 'ĐĂNG NHẬP'}
          </button>
        </form>

        <div className="auth-separator">
          <span>Hoặc đăng nhập bằng</span>
        </div>

        <div className="social-auth-grid">
          <button 
            type="button" 
            className="social-btn google-btn flex-center"
            onClick={() => handleSocialLogin('google')}
            disabled={submitting}
          >
            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="currentColor">
              <path d="M12.24 10.285V14.4h6.887c-.648 2.41-2.519 4.114-5.136 4.114A5.5 5.5 0 0 1 8.5 13a5.5 5.5 0 0 1 5.491-5.518c1.363 0 2.61.509 3.564 1.345l3.1-3.1C18.827 3.973 16.573 3 14 3 8.477 3 4 7.477 4 13s4.477 10 10 10c5.782 0 9.873-4.064 9.873-10 0-.673-.082-1.327-.236-1.955H12.24z"/>
            </svg>
            <span>Google</span>
          </button>

          <button 
            type="button" 
            className="social-btn facebook-btn flex-center"
            onClick={() => handleSocialLogin('facebook')}
            disabled={submitting}
          >
            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="currentColor">
              <path d="M22 12c0-5.52-4.48-10-10-10S2 6.48 2 12c0 4.84 3.44 8.87 8 9.8V15H8v-3h2V9.5C10 7.57 11.57 6 13.5 6H16v3h-2c-.55 0-1 .45-1 1v2h3v3h-3v6.95c4.56-.93 8-4.96 8-9.75z"/>
            </svg>
            <span>Facebook</span>
          </button>
        </div>

        <div className="auth-footer text-center">
          <span>Chưa có tài khoản? </span>
          <Link to="/register" className="auth-redirect-link">Đăng ký ngay</Link>
        </div>
      </div>
    </div>
  );
}
