import React from 'react';
import './Dashboard.css';

export default function Dashboard() {
  const stats = [
    {
      id: 1,
      title: 'Doanh thu tháng',
      value: '124,500,000₫',
      trend: '+12.4%',
      trendClass: 'positive',
      icon: (
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><line x1="12" y1="1" x2="12" y2="23"></line><path d="M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6"></path></svg>
      )
    },
    {
      id: 2,
      title: 'Đơn hàng mới',
      value: '348',
      trend: '+8.2%',
      trendClass: 'positive',
      icon: (
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><circle cx="9" cy="21" r="1"></circle><circle cx="20" cy="21" r="1"></circle><path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"></path></svg>
      )
    },
    {
      id: 3,
      title: 'Khách hàng',
      value: '1,205',
      trend: '+15.1%',
      trendClass: 'positive',
      icon: (
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
      )
    },
    {
      id: 4,
      title: 'Chờ giao hàng',
      value: '24',
      trend: 'Đang xử lý',
      trendClass: 'neutral',
      icon: (
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><rect x="1" y="3" width="15" height="13"></rect><polygon points="16 8 20 8 23 11 23 16 16 16 16 8"></polygon><circle cx="5.5" cy="18.5" r="2.5"></circle><circle cx="18.5" cy="18.5" r="2.5"></circle></svg>
      )
    }
  ];

  const recentOrders = [
    { id: '#DH1004', customer: 'Nguyễn Văn A', date: '18/06/2026', total: '747,000₫', status: 'Đang xử lý', statusClass: 'processing' },
    { id: '#DH1003', customer: 'Trần Thị B', date: '18/06/2026', total: '499,000₫', status: 'Đang giao', statusClass: 'shipping' },
    { id: '#DH1002', customer: 'Phạm Minh C', date: '17/06/2026', total: '1,248,000₫', status: 'Đã giao', statusClass: 'delivered' },
    { id: '#DH1001', customer: 'Lê Hoàng D', date: '17/06/2026', total: '249,000₫', status: 'Đã hủy', statusClass: 'cancelled' }
  ];

  const stockAlerts = [
    { id: 1, name: 'Quần Jean Nam Slim-Fit Airflex', size: '30', stock: 2, status: 'Cực thấp' },
    { id: 2, name: 'Áo Thun Nam ProFit Regular', size: 'L', stock: 4, status: 'Sắp hết' },
    { id: 3, name: 'Quần Short Kaki Smart Stretch', size: '32', stock: 0, status: 'Hết hàng' }
  ];

  return (
    <div className="dashboard-view animate-fade">
      
      {/* Title */}
      <div className="view-title-bar">
        <h2>Tổng quan hệ thống</h2>
        <p className="view-subtitle">Báo cáo dữ liệu cửa hàng thời trang FashionGang</p>
      </div>

      {/* Stats Cards Grid */}
      <div className="stats-grid grid-4">
        {stats.map(stat => (
          <div key={stat.id} className="stat-card flex-between">
            <div className="stat-info">
              <span className="stat-title">{stat.title}</span>
              <h3 className="stat-value">{stat.value}</h3>
              <span className={`stat-trend ${stat.trendClass}`}>{stat.trend}</span>
            </div>
            <div className="stat-icon-wrapper">
              {stat.icon}
            </div>
          </div>
        ))}
      </div>

      {/* Main Grid: Orders & Products stock alert */}
      <div className="dashboard-main-grid">
        
        {/* Recent Orders Card */}
        <div className="dashboard-card recent-orders-card">
          <div className="card-header flex-between">
            <h3 className="card-title">Đơn hàng gần đây</h3>
            <button className="card-action-btn">Xem tất cả</button>
          </div>
          
          <div className="table-responsive">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>Mã đơn hàng</th>
                  <th>Khách hàng</th>
                  <th>Ngày đặt</th>
                  <th>Tổng tiền</th>
                  <th>Trạng thái</th>
                </tr>
              </thead>
              <tbody>
                {recentOrders.map(order => (
                  <tr key={order.id}>
                    <td><strong>{order.id}</strong></td>
                    <td>{order.customer}</td>
                    <td>{order.date}</td>
                    <td>{order.total}</td>
                    <td>
                      <span className={`status-badge ${order.statusClass}`}>{order.status}</span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        {/* Stock Alerts Card */}
        <div className="dashboard-card stock-alerts-card">
          <div className="card-header flex-between">
            <h3 className="card-title">Cảnh báo tồn kho</h3>
            <button className="card-action-btn">Kiểm kho</button>
          </div>
          
          <ul className="alert-list">
            {stockAlerts.map(alert => (
              <li key={alert.id} className="alert-item flex-between">
                <div className="alert-product-info">
                  <h4 className="alert-product-name">{alert.name}</h4>
                  <span className="alert-product-details">Kích thước: <strong>{alert.size}</strong></span>
                </div>
                <div className="alert-stock-status text-right">
                  <span className={`stock-count ${alert.stock === 0 ? 'out' : 'low'}`}>Tồn: {alert.stock}</span>
                  <span className={`stock-badge ${alert.stock === 0 ? 'badge-out' : 'badge-low'}`}>{alert.status}</span>
                </div>
              </li>
            ))}
          </ul>
        </div>

      </div>
    </div>
  );
}
