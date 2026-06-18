import React, { createContext, useState, useEffect, useContext } from 'react';

const AuthContext = createContext(null);

const API_URL = 'http://localhost:5208/api';

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  // Verify auth on mount
  useEffect(() => {
    checkAuthStatus();
  }, []);

  const checkAuthStatus = async () => {
    try {
      const res = await fetch(`${API_URL}/auth/me`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
        // Include cookies (credentials) for httpOnly token
        credentials: 'include'
      });

      if (res.ok) {
        const data = await res.json();
        setUser(data);
      } else {
        setUser(null);
      }
    } catch (err) {
      console.error('Error verifying auth status:', err);
      setUser(null);
    } finally {
      setLoading(false);
    }
  };

  // 1. Traditional Login
  const login = async (email, password, rememberMe) => {
    try {
      const res = await fetch(`${API_URL}/auth/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, matKhau: password, rememberMe }),
        credentials: 'include'
      });

      const data = await res.json();
      if (!res.ok) {
        throw new Error(data.message || 'Đăng nhập thất bại.');
      }

      setUser(data.user);
      return data;
    } catch (err) {
      throw err;
    }
  };

  // 2. Traditional Register
  const register = async (name, email, password, phone) => {
    try {
      const res = await fetch(`${API_URL}/auth/register`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ hoTen: name, email, matKhau: password, soDienThoai: phone }),
        credentials: 'include'
      });

      const data = await res.json();
      if (!res.ok) {
        throw new Error(data.message || 'Đăng ký thất bại.');
      }
      return data;
    } catch (err) {
      throw err;
    }
  };

  // 3. Social Login (Google / Facebook via Firebase Proxy)
  const socialLogin = async (providerName) => {
    try {
      let socialUser = null;

      // Check for real Firebase setup if variables exist
      const firebaseApiKey = import.meta.env.VITE_FIREBASE_API_KEY;
      if (firebaseApiKey) {
        // Dynamic import of firebase to avoid bundling issues if not configured
        const { initializeApp } = await import('https://www.gstatic.com/firebasejs/10.8.0/firebase-app.js');
        const { getAuth, signInWithPopup, GoogleAuthProvider, FacebookAuthProvider } = await import('https://www.gstatic.com/firebasejs/10.8.0/firebase-auth.js');
        
        const firebaseConfig = {
          apiKey: firebaseApiKey,
          authDomain: import.meta.env.VITE_FIREBASE_AUTH_DOMAIN,
          projectId: import.meta.env.VITE_FIREBASE_PROJECT_ID,
          storageBucket: import.meta.env.VITE_FIREBASE_STORAGE_BUCKET,
          messagingSenderId: import.meta.env.VITE_FIREBASE_MESSAGING_SENDER_ID,
          appId: import.meta.env.VITE_FIREBASE_APP_ID
        };

        const app = initializeApp(firebaseConfig);
        const auth = getAuth(app);
        let provider;

        if (providerName === 'google') {
          provider = new GoogleAuthProvider();
        } else if (providerName === 'facebook') {
          provider = new FacebookAuthProvider();
        }

        const result = await signInWithPopup(auth, provider);
        socialUser = {
          email: result.user.email,
          displayName: result.user.displayName,
          photoURL: result.user.photoURL
        };
      } else {
        // Premium Simulator: fallback if no VITE_FIREBASE_API_KEY is configured
        socialUser = await new Promise((resolve, reject) => {
          // Open simulated window modal
          const mockEmail = providerName === 'google' ? 'google.user@gmail.com' : 'facebook.user@gmail.com';
          const mockName = providerName === 'google' ? 'Google User' : 'Facebook User';
          const mockPhoto = providerName === 'google' 
            ? 'https://images.unsplash.com/photo-1535713875002-d1d0cf377fde?w=100&auto=format&fit=crop&q=80'
            : 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=100&auto=format&fit=crop&q=80';

          const confirmMock = window.confirm(`[MÔ PHỎNG OAUTH2.0 - FIREBASE AUTH]\nBạn muốn tiếp tục đăng nhập bằng tài khoản ${providerName.toUpperCase()}:\nEmail: ${mockEmail}\nTên: ${mockName}?`);
          if (confirmMock) {
            resolve({
              email: mockEmail,
              displayName: mockName,
              photoURL: mockPhoto
            });
          } else {
            reject(new Error('Người dùng hủy đăng nhập mạng xã hội.'));
          }
        });
      }

      // Send to Backend
      const res = await fetch(`${API_URL}/auth/social-login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          email: socialUser.email,
          hoTen: socialUser.displayName,
          anhDaiDien: socialUser.photoURL,
          rememberMe: true // Default to stay logged in
        }),
        credentials: 'include'
      });

      const data = await res.json();
      if (!res.ok) {
        throw new Error(data.message || 'Lỗi đăng nhập mạng xã hội.');
      }

      setUser(data.user);
      return data;

    } catch (err) {
      console.error('Social login error:', err);
      throw err;
    }
  };

  // 4. Logout
  const logout = async () => {
    try {
      await fetch(`${API_URL}/auth/logout`, {
        method: 'POST',
        credentials: 'include'
      });
      setUser(null);
    } catch (err) {
      console.error('Logout error:', err);
      setUser(null); // Fallback
    }
  };

  // 5. Forgot Password Request
  const forgotPassword = async (email) => {
    try {
      const clientUri = window.location.origin;
      const res = await fetch(`${API_URL}/auth/forgot-password`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, clientUri }),
        credentials: 'include'
      });

      const data = await res.json();
      if (!res.ok) {
        throw new Error(data.message || 'Yêu cầu thất bại.');
      }
      return data;
    } catch (err) {
      throw err;
    }
  };

  // 6. Reset Password Confirmation
  const resetPassword = async (email, token, newPassword) => {
    try {
      const res = await fetch(`${API_URL}/auth/reset-password`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, token, newPassword }),
        credentials: 'include'
      });

      const data = await res.json();
      if (!res.ok) {
        throw new Error(data.message || 'Đặt lại mật khẩu thất bại.');
      }
      return data;
    } catch (err) {
      throw err;
    }
  };

  return (
    <AuthContext.Provider value={{ user, loading, login, register, socialLogin, logout, forgotPassword, resetPassword }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
