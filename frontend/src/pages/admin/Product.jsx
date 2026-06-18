import React, { useState } from 'react';
import { mockProducts, categories } from '../../data/mockProducts';
import './Product.css';

export default function Product() {
  const [productsList, setProductsList] = useState(mockProducts);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('all');
  const [isModalOpen, setIsModalOpen] = useState(false);

  // New Product Form State
  const [newProduct, setNewProduct] = useState({
    name: '',
    category: 'ao-thun',
    sku: '',
    price: '',
    originalPrice: '',
    stock: '',
    image: '',
    sizes: [],
    colors: '',
    description: ''
  });

  // Handle product delete
  const handleDelete = (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')) {
      setProductsList(prev => prev.filter(p => p.id !== id));
    }
  };

  // Filter products based on search term & category
  const filteredProducts = productsList.filter(product => {
    const matchesSearch = product.name.toLowerCase().includes(searchTerm.toLowerCase()) || 
                          product.sku.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesCategory = selectedCategory === 'all' || product.category === selectedCategory;
    return matchesSearch && matchesCategory;
  });

  // Handle Form Submission
  const handleSubmit = (e) => {
    e.preventDefault();

    // Find category details
    const catDetails = categories.find(c => c.slug === newProduct.category);

    const productToAdd = {
      id: Date.now(),
      name: newProduct.name,
      category: newProduct.category,
      categoryName: catDetails ? catDetails.name : 'Khác',
      sku: newProduct.sku || `SP-${Date.now().toString().slice(-4)}`,
      price: Number(newProduct.price) || 0,
      originalPrice: Number(newProduct.originalPrice) || Number(newProduct.price) || 0,
      discount: newProduct.originalPrice ? Math.round(((newProduct.originalPrice - newProduct.price) / newProduct.originalPrice) * 100) : 0,
      isNew: true,
      isBestSeller: false,
      images: [
        newProduct.image || 'https://images.unsplash.com/photo-1521572267360-ee0c2909d518?w=600&auto=format&fit=crop&q=80',
        'https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&auto=format&fit=crop&q=80'
      ],
      colors: newProduct.colors ? newProduct.colors.split(',').map(c => ({ name: c.trim(), hex: '#777777' })) : [{ name: 'Đen', hex: '#111111' }],
      sizes: newProduct.sizes.length > 0 ? newProduct.sizes : ['M', 'L', 'XL'],
      description: newProduct.description
    };

    setProductsList(prev => [productToAdd, ...prev]);
    setIsModalOpen(false);

    // Reset Form
    setNewProduct({
      name: '',
      category: 'ao-thun',
      sku: '',
      price: '',
      originalPrice: '',
      stock: '',
      image: '',
      sizes: [],
      colors: '',
      description: ''
    });
  };

  // Checkbox size toggle
  const handleSizeCheckbox = (size) => {
    setNewProduct(prev => {
      const sizes = prev.sizes.includes(size) ? 
                    prev.sizes.filter(s => s !== size) : 
                    [...prev.sizes, size];
      return { ...prev, sizes };
    });
  };

  const availableSizes = ['S', 'M', 'L', 'XL', 'XXL', '29', '30', '31', '32', '33', '34'];

  return (
    <div className="product-view animate-fade">
      
      {/* Title Bar */}
      <div className="view-title-bar flex-between flex-wrap-mobile">
        <div>
          <h2>Quản lý sản phẩm</h2>
          <p className="view-subtitle">Danh sách quần áo, biến thể và mức độ tồn kho</p>
        </div>
        <button className="btn btn-accent add-prod-btn" onClick={() => setIsModalOpen(true)}>
          <svg className="btn-icon" xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><line x1="12" y1="5" x2="12" y2="19"></line><line x1="5" y1="12" x2="19" y2="12"></line></svg>
          Thêm sản phẩm
        </button>
      </div>

      {/* Filter & Search Bar */}
      <div className="filters-bar flex-between flex-wrap-mobile">
        <div className="search-box">
          <input 
            type="text" 
            placeholder="Tìm theo tên sản phẩm hoặc SKU..." 
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="admin-search-input"
          />
        </div>

        <div className="category-select">
          <select 
            value={selectedCategory} 
            onChange={(e) => setSelectedCategory(e.target.value)}
            className="admin-category-select"
          >
            <option value="all">Tất cả danh mục</option>
            {categories.filter(c => c.id !== 'tat-ca').map(cat => (
              <option key={cat.id} value={cat.slug}>{cat.name}</option>
            ))}
          </select>
        </div>
      </div>

      {/* Datagrid Table */}
      <div className="dashboard-card datagrid-card">
        <div className="table-responsive">
          <table className="admin-table products-table">
            <thead>
              <tr>
                <th>Ảnh</th>
                <th>Tên sản phẩm / SKU</th>
                <th>Phân loại</th>
                <th>Giá gốc</th>
                <th>Giá bán</th>
                <th>Stock</th>
                <th>Hành động</th>
              </tr>
            </thead>
            <tbody>
              {filteredProducts.length > 0 ? (
                filteredProducts.map(product => (
                  <tr key={product.id}>
                    <td>
                      <img src={product.images[0]} alt={product.name} className="table-thumbnail" />
                    </td>
                    <td>
                      <div className="table-product-info">
                        <strong>{product.name}</strong>
                        <span className="sku-text">{product.sku}</span>
                      </div>
                    </td>
                    <td><span className="category-tag">{product.categoryName}</span></td>
                    <td>{product.originalPrice.toLocaleString('vi-VN')}₫</td>
                    <td><strong className="text-accent">{product.price.toLocaleString('vi-VN')}₫</strong></td>
                    <td>
                      <span className={`stock-level ${product.id === 3 ? 'low' : ''}`}>150</span>
                    </td>
                    <td>
                      <div className="action-buttons">
                        <button className="table-action-btn edit-btn" title="Chỉnh sửa">
                          <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M12 20h9"></path><path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"></path></svg>
                        </button>
                        <button 
                          className="table-action-btn delete-btn" 
                          onClick={() => handleDelete(product.id)}
                          title="Xóa sản phẩm"
                        >
                          <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path><line x1="10" y1="11" x2="10" y2="17"></line><line x1="14" y1="11" x2="14" y2="17"></line></svg>
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              ) : (
                <tr>
                  <td colSpan="7" className="text-center empty-table-cell">Không tìm thấy sản phẩm nào khớp với bộ lọc.</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Add Product Modal (Popup dialog overlay) */}
      {isModalOpen && (
        <div className="modal-overlay flex-center">
          <div className="modal-container animate-slide">
            
            <div className="modal-header flex-between">
              <h3>Thêm sản phẩm mới</h3>
              <button className="modal-close-btn" onClick={() => setIsModalOpen(false)}>
                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round"><line x1="18" x2="6" y1="6" y2="18"></line><line x1="6" x2="18" y1="6" y2="18"></line></svg>
              </button>
            </div>

            <form onSubmit={handleSubmit} className="modal-form">
              <div className="form-grid">
                
                <div className="form-group span-2">
                  <label>Tên sản phẩm *</label>
                  <input 
                    type="text" 
                    placeholder="VD: Áo Thun Polo Procool"
                    value={newProduct.name}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, name: e.target.value }))}
                    required 
                  />
                </div>

                <div className="form-group">
                  <label>Danh mục *</label>
                  <select 
                    value={newProduct.category}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, category: e.target.value }))}
                    required
                  >
                    {categories.filter(c => c.id !== 'tat-ca').map(cat => (
                      <option key={cat.id} value={cat.slug}>{cat.name}</option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label>Mã SKU</label>
                  <input 
                    type="text" 
                    placeholder="Tự động nếu để trống"
                    value={newProduct.sku}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, sku: e.target.value }))}
                  />
                </div>

                <div className="form-group">
                  <label>Giá bán (VND) *</label>
                  <input 
                    type="number" 
                    placeholder="VD: 350000"
                    value={newProduct.price}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, price: e.target.value }))}
                    required 
                  />
                </div>

                <div className="form-group">
                  <label>Giá gốc (nếu có giảm giá)</label>
                  <input 
                    type="number" 
                    placeholder="VD: 500000"
                    value={newProduct.originalPrice}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, originalPrice: e.target.value }))}
                  />
                </div>

                <div className="form-group span-2">
                  <label>Đường dẫn hình ảnh (URL)</label>
                  <input 
                    type="text" 
                    placeholder="VD: https://images.unsplash.com/photo-..."
                    value={newProduct.image}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, image: e.target.value }))}
                  />
                </div>

                <div className="form-group span-2">
                  <label>Màu sắc (phân cách bằng dấu phẩy)</label>
                  <input 
                    type="text" 
                    placeholder="VD: Đen, Trắng, Xanh Navy"
                    value={newProduct.colors}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, colors: e.target.value }))}
                  />
                </div>

                <div className="form-group span-2">
                  <label>Kích thước</label>
                  <div className="sizes-checkbox-grid">
                    {availableSizes.map(size => (
                      <label key={size} className="size-checkbox-label">
                        <input 
                          type="checkbox" 
                          checked={newProduct.sizes.includes(size)}
                          onChange={() => handleSizeCheckbox(size)}
                        />
                        <span>{size}</span>
                      </label>
                    ))}
                  </div>
                </div>

                <div className="form-group span-2">
                  <label>Mô tả chi tiết</label>
                  <textarea 
                    rows="3" 
                    placeholder="Nhập chất liệu, form dáng và hướng dẫn giặt..."
                    value={newProduct.description}
                    onChange={(e) => setNewProduct(prev => ({ ...prev, description: e.target.value }))}
                  />
                </div>

              </div>

              <div className="modal-footer flex-end">
                <button type="button" className="btn btn-outline" onClick={() => setIsModalOpen(false)}>Hủy bỏ</button>
                <button type="submit" className="btn btn-accent">Lưu sản phẩm</button>
              </div>
            </form>

          </div>
        </div>
      )}

    </div>
  );
}
