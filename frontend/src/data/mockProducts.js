export const categories = [
  { id: 'tat-ca', name: 'Tất cả sản phẩm', slug: 'tat-ca-san-pham' },
  { id: 'ao-thun', name: 'Áo Thun', slug: 'ao-thun' },
  { id: 'ao-polo', name: 'Áo Polo', slug: 'ao-polo' },
  { id: 'ao-somi', name: 'Áo Sơmi', slug: 'ao-somi' },
  { id: 'ao-khoac', name: 'Áo Khoác', slug: 'ao-khoac' },
  { id: 'quan-jean', name: 'Quần Jeans', slug: 'quan-jean' },
  { id: 'quan-short', name: 'Quần Shorts', slug: 'quan-short' }
];

export const mockProducts = [
  {
    id: 1,
    name: 'Áo Thun Nam ProFit Regular',
    category: 'ao-thun',
    categoryName: 'Áo Thun',
    sku: 'AT-001',
    price: 249000,
    originalPrice: 350000,
    discount: 29,
    isNew: true,
    isBestSeller: false,
    images: [
      'https://images.unsplash.com/photo-1521572267360-ee0c2909d518?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Đen', hex: '#111111' },
      { name: 'Trắng', hex: '#ffffff' },
      { name: 'Xanh Navy', hex: '#1d2a44' }
    ],
    sizes: ['S', 'M', 'L', 'XL', 'XXL'],
    description: 'Áo thun nam chất liệu 100% cotton co giãn 4 chiều cực thoải mái. Thiết kế đơn giản, trẻ trung phù hợp mặc hàng ngày.'
  },
  {
    id: 2,
    name: 'Áo Polo Nam Imperial Procool',
    category: 'ao-polo',
    categoryName: 'Áo Polo',
    sku: 'AP-002',
    price: 349000,
    originalPrice: 499000,
    discount: 30,
    isNew: false,
    isBestSeller: true,
    images: [
      'https://images.unsplash.com/photo-1617137968427-85924c800a22?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1617137984095-74e4e5e3613f?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Xám Đậm', hex: '#555555' },
      { name: 'Xanh Rêu', hex: '#3b4b3c' },
      { name: 'Trắng', hex: '#ffffff' }
    ],
    sizes: ['M', 'L', 'XL', 'XXL'],
    description: 'Áo polo chất liệu Procool dệt kim siêu thoáng khí, công nghệ kháng khuẩn vượt trội. Form dáng đứng tôn ngực và vai.'
  },
  {
    id: 3,
    name: 'Quần Jean Nam Slim-Fit Airflex',
    category: 'quan-jean',
    categoryName: 'Quần Jeans',
    sku: 'QJ-003',
    price: 499000,
    originalPrice: 750000,
    discount: 33,
    isNew: true,
    isBestSeller: true,
    images: [
      'https://images.unsplash.com/photo-1542272604-787c3835535d?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Xanh Indigo', hex: '#23324d' },
      { name: 'Đen Tuyển', hex: '#1a1a1a' }
    ],
    sizes: ['29', '30', '31', '32', '34'],
    description: 'Quần Jeans công nghệ Airflex siêu nhẹ, co giãn tối đa giúp di chuyển thoải mái. Sợi vải bền màu sau nhiều lần giặt.'
  },
  {
    id: 4,
    name: 'Áo Sơ Mi Oxford Dài Tay Premium',
    category: 'ao-somi',
    categoryName: 'Áo Sơmi',
    sku: 'AS-004',
    price: 399000,
    originalPrice: 550000,
    discount: 27,
    isNew: false,
    isBestSeller: false,
    images: [
      'https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Xanh Nhạt', hex: '#a6c0fe' },
      { name: 'Trắng Oxford', hex: '#fafafa' }
    ],
    sizes: ['S', 'M', 'L', 'XL'],
    description: 'Áo sơ mi vải Oxford dệt cao cấp mềm mịn, ít nhăn. Đường may tỉ mỉ, form dáng ôm nhẹ lịch sự công sở.'
  },
  {
    id: 5,
    name: 'Quần Short Kaki Smart Stretch',
    category: 'quan-short',
    categoryName: 'Quần Shorts',
    sku: 'QS-005',
    price: 219000,
    originalPrice: 299000,
    discount: 26,
    isNew: true,
    isBestSeller: false,
    images: [
      'https://images.unsplash.com/photo-1591195853828-11db59a44f6b?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1560243563-062bff001d68?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Beige', hex: '#d2b48c' },
      { name: 'Đen Chàm', hex: '#212121' },
      { name: 'Xanh Rêu', hex: '#556b2f' }
    ],
    sizes: ['29', '30', '31', '32', '33'],
    description: 'Quần short kaki năng động, chất kaki thun co giãn nhẹ giúp bạn thoải mái trong mọi vận động thể thao hoặc dã ngoại.'
  },
  {
    id: 6,
    name: 'Áo Khoác Denim Techurban Classic',
    category: 'ao-khoac',
    categoryName: 'Áo Khoác',
    sku: 'AK-006',
    price: 599000,
    originalPrice: 899000,
    discount: 33,
    isNew: true,
    isBestSeller: true,
    images: [
      'https://images.unsplash.com/photo-1551028719-00167b16eac5?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1544022613-e87ca75a784a?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Xanh Retro', hex: '#4f6d8a' }
    ],
    sizes: ['M', 'L', 'XL'],
    description: 'Áo khoác bò denim truyền thống được nâng cấp với sợi vải siêu nhẹ và công nghệ trượt nước nhẹ. Phù hợp khoác thu đông cá tính.'
  },
  {
    id: 7,
    name: 'Áo Thun Graphic Golden Squad',
    category: 'ao-thun',
    categoryName: 'Áo Thun',
    sku: 'AT-007',
    price: 279000,
    originalPrice: 399000,
    discount: 30,
    isNew: false,
    isBestSeller: true,
    images: [
      'https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1489987707025-afc232f7ea0f?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Kem Vàng', hex: '#fbf5e6' },
      { name: 'Xám Khói', hex: '#888888' }
    ],
    sizes: ['S', 'M', 'L', 'XL'],
    description: 'Áo phông nam in hình Graphic Golden Squad sắc nét bền bỉ, không bong tróc. Form boxy cực chất cho các bạn trẻ streetwear.'
  },
  {
    id: 8,
    name: 'Áo Sơ Mi Linen Cổ Tàu Thoáng Mát',
    category: 'ao-somi',
    categoryName: 'Áo Sơmi',
    sku: 'AS-008',
    price: 359000,
    originalPrice: 480000,
    discount: 25,
    isNew: true,
    isBestSeller: false,
    images: [
      'https://images.unsplash.com/photo-1603252109303-2751441dd157?w=600&auto=format&fit=crop&q=80',
      'https://images.unsplash.com/photo-1598032895397-b9472444bf93?w=600&auto=format&fit=crop&q=80'
    ],
    colors: [
      { name: 'Trắng Tự Nhiên', hex: '#faf9f6' },
      { name: 'Xanh Olive', hex: '#708090' }
    ],
    sizes: ['M', 'L', 'XL'],
    description: 'Sơ mi cổ tàu chất liệu linen bột tự nhiên cực kỳ mát mẻ, thấm hút mồ hôi hiệu quả trong những ngày hè oi bức.'
  }
];
