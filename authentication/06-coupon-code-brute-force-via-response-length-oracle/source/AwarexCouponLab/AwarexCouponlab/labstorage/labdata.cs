using AwarexCouponLab.Models;
using System.Collections.Concurrent;

namespace AwarexCouponLab.LabStorage;

public class LabData
{
    public const string Flag = "FLAG{COUPON_SECURITY_LAB_06}";

    public List<User> Users { get; } = new()
    {
        new User
        {
            Id = 1,
            Username = "player",
            Password = "Player@1234",
            Name = "player",
            Email = "player@shoply.test"
        },
        new User
        {
            Id = 2,
            Username = "omar",
            Password = "Omar@1234",
            Name = "omar",
            Email = "omar@shoply.test"
        }
    };

    public List<Product> Products { get; } = new()
    {
        new Product
        {
            Id = 1,
            Name = "Sony WH-1000XM5 Wireless Headphones",
            Category = "electronics",
            Price = 349.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/1.svg"
        },
        new Product
        {
            Id = 2,
            Name = "Apple AirPods Pro 2",
            Category = "electronics",
            Price = 249.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/2.svg"
        },
        new Product
        {
            Id = 3,
            Name = "Samsung Galaxy Buds3 Pro",
            Category = "electronics",
            Price = 199.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/3.svg"
        },
        new Product
        {
            Id = 4,
            Name = "Bose QuietComfort Ultra",
            Category = "electronics",
            Price = 429.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/4.svg"
        },
        new Product
        {
            Id = 5,
            Name = "Canon EOS R6 Mark II",
            Category = "electronics",
            Price = 2499.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/5.svg"
        },
        new Product
        {
            Id = 6,
            Name = "Sony Alpha A7 IV",
            Category = "electronics",
            Price = 2498m,
            Rating = 4.8m,
            ImageUrl = "/img/p/6.svg"
        },
        new Product
        {
            Id = 7,
            Name = "Nikon Z6 III",
            Category = "electronics",
            Price = 2496.95m,
            Rating = 4.7m,
            ImageUrl = "/img/p/7.svg"
        },
        new Product
        {
            Id = 8,
            Name = "Samsung 55 Inch QLED 4K TV",
            Category = "electronics",
            Price = 899.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/8.svg"
        },
        new Product
        {
            Id = 9,
            Name = "LG 65 Inch OLED 4K TV",
            Category = "electronics",
            Price = 1599.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/9.svg"
        },
        new Product
        {
            Id = 10,
            Name = "Sony Bravia 55 Inch 4K TV",
            Category = "electronics",
            Price = 1099.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/10.svg"
        },
        new Product
        {
            Id = 11,
            Name = "Sonos Arc Soundbar",
            Category = "electronics",
            Price = 899.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/11.svg"
        },
        new Product
        {
            Id = 12,
            Name = "Bose Smart Soundbar",
            Category = "electronics",
            Price = 499.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/12.svg"
        },
        new Product
        {
            Id = 13,
            Name = "Apple Watch Series 10",
            Category = "electronics",
            Price = 429.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/13.svg"
        },
        new Product
        {
            Id = 14,
            Name = "Samsung Galaxy Watch 7",
            Category = "electronics",
            Price = 299.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/14.svg"
        },
        new Product
        {
            Id = 15,
            Name = "Amazon Echo Dot",
            Category = "electronics",
            Price = 49.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/15.svg"
        },
        new Product
        {
            Id = 16,
            Name = "Google Nest Hub",
            Category = "electronics",
            Price = 99.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/16.svg"
        },
        new Product
        {
            Id = 17,
            Name = "Anker USB-C Hub",
            Category = "electronics",
            Price = 39.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/electronics-accessories.jpg"
        },
        new Product
        {
            Id = 18,
            Name = "Belkin Wireless Charger",
            Category = "electronics",
            Price = 59.99m,
            Rating = 4.4m,
            ImageUrl = "/img/photo/electronics-accessories.jpg"
        },
        new Product
        {
            Id = 19,
            Name = "MacBook Air M3",
            Category = "computers-accessories",
            Price = 1099.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/laptop.jpg"
        },
        new Product
        {
            Id = 20,
            Name = "Dell XPS 15",
            Category = "computers-accessories",
            Price = 1499.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/laptop.jpg"
        },
        new Product
        {
            Id = 21,
            Name = "Lenovo ThinkPad X1 Carbon",
            Category = "computers-accessories",
            Price = 1399.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/laptop.jpg"
        },
        new Product
        {
            Id = 22,
            Name = "ASUS ROG Zephyrus G16",
            Category = "computers-accessories",
            Price = 1799.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/laptop.jpg"
        },
        new Product
        {
            Id = 23,
            Name = "Apple Mac Mini M4",
            Category = "computers-accessories",
            Price = 599.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/23.svg"
        },
        new Product
        {
            Id = 24,
            Name = "Dell Inspiron Desktop",
            Category = "computers-accessories",
            Price = 749.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/24.svg"
        },
        new Product
        {
            Id = 25,
            Name = "LG UltraGear 27 Inch",
            Category = "computers-accessories",
            Price = 399.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/monitor.jpg"
        },
        new Product
        {
            Id = 26,
            Name = "Samsung Odyssey G7",
            Category = "computers-accessories",
            Price = 649.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/monitor.jpg"
        },
        new Product
        {
            Id = 27,
            Name = "Logitech MX Mechanical",
            Category = "computers-accessories",
            Price = 149.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/keyboard.jpg"
        },
        new Product
        {
            Id = 28,
            Name = "Keychron K2 Mechanical Keyboard",
            Category = "computers-accessories",
            Price = 99.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/keyboard.jpg"
        },
        new Product
        {
            Id = 29,
            Name = "Logitech MX Master 3S",
            Category = "computers-accessories",
            Price = 99.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/mouse.jpg"
        },
        new Product
        {
            Id = 30,
            Name = "Razer DeathAdder V3",
            Category = "computers-accessories",
            Price = 69.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/mouse.jpg"
        },
        new Product
        {
            Id = 31,
            Name = "AMD Ryzen 7 7800X3D",
            Category = "computers-accessories",
            Price = 399.99m,
            Rating = 4.9m,
            ImageUrl = "/img/p/31.svg"
        },
        new Product
        {
            Id = 32,
            Name = "Intel Core i7 Processor",
            Category = "computers-accessories",
            Price = 349.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/32.svg"
        },
        new Product
        {
            Id = 33,
            Name = "Samsung 990 Pro 2TB SSD",
            Category = "computers-accessories",
            Price = 169.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/33.svg"
        },
        new Product
        {
            Id = 34,
            Name = "WD Black 2TB NVMe SSD",
            Category = "computers-accessories",
            Price = 149.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/34.svg"
        },
        new Product
        {
            Id = 35,
            Name = "HP LaserJet Pro",
            Category = "computers-accessories",
            Price = 299.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/35.svg"
        },
        new Product
        {
            Id = 36,
            Name = "Canon PIXMA Printer",
            Category = "computers-accessories",
            Price = 149.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/36.svg"
        },
        new Product
        {
            Id = 37,
            Name = "Logitech Webcam C920",
            Category = "computers-accessories",
            Price = 79.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/37.svg"
        },
        new Product
        {
            Id = 38,
            Name = "iPhone 16 Pro",
            Category = "mobiles-tablets",
            Price = 999.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/phones.jpg"
        },
        new Product
        {
            Id = 39,
            Name = "Samsung Galaxy S25 Ultra",
            Category = "mobiles-tablets",
            Price = 1299.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/phones.jpg"
        },
        new Product
        {
            Id = 40,
            Name = "Google Pixel 9 Pro",
            Category = "mobiles-tablets",
            Price = 999.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/phones.jpg"
        },
        new Product
        {
            Id = 41,
            Name = "OnePlus 13",
            Category = "mobiles-tablets",
            Price = 899.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/phones.jpg"
        },
        new Product
        {
            Id = 42,
            Name = "iPad Pro M4",
            Category = "mobiles-tablets",
            Price = 1099.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/42.svg"
        },
        new Product
        {
            Id = 43,
            Name = "Samsung Galaxy Tab S10",
            Category = "mobiles-tablets",
            Price = 749.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/43.svg"
        },
        new Product
        {
            Id = 44,
            Name = "iPhone 16 Pro Silicone Case",
            Category = "mobiles-tablets",
            Price = 49.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/44.svg"
        },
        new Product
        {
            Id = 45,
            Name = "Spigen Tough Armor Case",
            Category = "mobiles-tablets",
            Price = 29.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/45.svg"
        },
        new Product
        {
            Id = 46,
            Name = "Anker 65W USB-C Charger",
            Category = "mobiles-tablets",
            Price = 39.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/46.svg"
        },
        new Product
        {
            Id = 47,
            Name = "Belkin USB-C Cable",
            Category = "mobiles-tablets",
            Price = 24.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/47.svg"
        },
        new Product
        {
            Id = 48,
            Name = "Anker PowerCore 20K",
            Category = "mobiles-tablets",
            Price = 49.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/48.svg"
        },
        new Product
        {
            Id = 49,
            Name = "Baseus 20,000mAh Power Bank",
            Category = "mobiles-tablets",
            Price = 39.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/49.svg"
        },
        new Product
        {
            Id = 50,
            Name = "Spigen Tempered Glass",
            Category = "mobiles-tablets",
            Price = 19.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/50.svg"
        },
        new Product
        {
            Id = 51,
            Name = "PopSockets Phone Grip",
            Category = "mobiles-tablets",
            Price = 14.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/51.svg"
        },
        new Product
        {
            Id = 52,
            Name = "Nike Men's Dri-FIT T-Shirt",
            Category = "fashion",
            Price = 29.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/men-fashion.jpg"
        },
        new Product
        {
            Id = 53,
            Name = "Adidas Essentials Hoodie",
            Category = "fashion",
            Price = 59.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/men-fashion.jpg"
        },
        new Product
        {
            Id = 54,
            Name = "Puma Men's Jacket",
            Category = "fashion",
            Price = 89.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/men-fashion.jpg"
        },
        new Product
        {
            Id = 55,
            Name = "Zara Women's Blazer",
            Category = "fashion",
            Price = 99.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/women-fashion.jpg"
        },
        new Product
        {
            Id = 56,
            Name = "H&M Women's Sweater",
            Category = "fashion",
            Price = 39.99m,
            Rating = 4.4m,
            ImageUrl = "/img/photo/women-fashion.jpg"
        },
        new Product
        {
            Id = 57,
            Name = "Nike Kids Sports Set",
            Category = "fashion",
            Price = 49.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/57.svg"
        },
        new Product
        {
            Id = 58,
            Name = "Adidas Kids Hoodie",
            Category = "fashion",
            Price = 44.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/58.svg"
        },
        new Product
        {
            Id = 59,
            Name = "Nike Air Max 270",
            Category = "fashion",
            Price = 149.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/shoes-2.jpg"
        },
        new Product
        {
            Id = 60,
            Name = "Adidas Ultraboost",
            Category = "fashion",
            Price = 179.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/shoes-2.jpg"
        },
        new Product
        {
            Id = 61,
            Name = "New Balance 990v6",
            Category = "fashion",
            Price = 199.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/shoes-2.jpg"
        },
        new Product
        {
            Id = 62,
            Name = "Nike Sports Backpack",
            Category = "fashion",
            Price = 69.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/62.svg"
        },
        new Product
        {
            Id = 63,
            Name = "Samsonite Travel Backpack",
            Category = "fashion",
            Price = 119.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/63.svg"
        },
        new Product
        {
            Id = 64,
            Name = "Apple Watch Series 10",
            Category = "fashion",
            Price = 429.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/64.svg"
        },
        new Product
        {
            Id = 65,
            Name = "Casio G-Shock",
            Category = "fashion",
            Price = 129.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/65.svg"
        },
        new Product
        {
            Id = 66,
            Name = "Swarovski Crystal Necklace",
            Category = "fashion",
            Price = 149.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/66.svg"
        },
        new Product
        {
            Id = 67,
            Name = "Pandora Silver Bracelet",
            Category = "fashion",
            Price = 99.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/67.svg"
        },
        new Product
        {
            Id = 68,
            Name = "Ray-Ban Aviator Sunglasses",
            Category = "fashion",
            Price = 179.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/fashion-accessories.jpg"
        },
        new Product
        {
            Id = 69,
            Name = "IKEA Modern Sofa",
            Category = "home-living",
            Price = 599.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/furniture.jpg"
        },
        new Product
        {
            Id = 70,
            Name = "Ashley Dining Table",
            Category = "home-living",
            Price = 799.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/furniture.jpg"
        },
        new Product
        {
            Id = 71,
            Name = "IKEA Wall Mirror",
            Category = "home-living",
            Price = 89.99m,
            Rating = 4.4m,
            ImageUrl = "/img/photo/home-decor.jpg"
        },
        new Product
        {
            Id = 72,
            Name = "Yankee Candle Decorative Set",
            Category = "home-living",
            Price = 49.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/home-decor.jpg"
        },
        new Product
        {
            Id = 73,
            Name = "KitchenAid Stand Mixer",
            Category = "home-living",
            Price = 399.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/kitchen.jpg"
        },
        new Product
        {
            Id = 74,
            Name = "Ninja Air Fryer",
            Category = "home-living",
            Price = 129.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/kitchen.jpg"
        },
        new Product
        {
            Id = 75,
            Name = "IKEA Premium Duvet Set",
            Category = "home-living",
            Price = 79.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/75.svg"
        },
        new Product
        {
            Id = 76,
            Name = "TOTO Modern Bathroom Set",
            Category = "home-living",
            Price = 299.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/76.svg"
        },
        new Product
        {
            Id = 77,
            Name = "Philips Hue Smart Lamp",
            Category = "home-living",
            Price = 99.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/77.svg"
        },
        new Product
        {
            Id = 78,
            Name = "IKEA Floor Lamp",
            Category = "home-living",
            Price = 59.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/78.svg"
        },
        new Product
        {
            Id = 79,
            Name = "IKEA Storage Cabinet",
            Category = "home-living",
            Price = 149.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/storage.jpg"
        },
        new Product
        {
            Id = 80,
            Name = "Dyson V15 Detect",
            Category = "home-living",
            Price = 749.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/80.svg"
        },
        new Product
        {
            Id = 81,
            Name = "Philips Air Purifier",
            Category = "home-living",
            Price = 249.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/81.svg"
        },
        new Product
        {
            Id = 82,
            Name = "CeraVe Hydrating Cleanser",
            Category = "beauty",
            Price = 19.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/skin-care.jpg"
        },
        new Product
        {
            Id = 83,
            Name = "The Ordinary Niacinamide Serum",
            Category = "beauty",
            Price = 12.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/skin-care.jpg"
        },
        new Product
        {
            Id = 84,
            Name = "Maybelline Fit Me Foundation",
            Category = "beauty",
            Price = 14.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/makeup.jpg"
        },
        new Product
        {
            Id = 85,
            Name = "L'Oréal True Match Foundation",
            Category = "beauty",
            Price = 16.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/makeup.jpg"
        },
        new Product
        {
            Id = 86,
            Name = "Olaplex No.4 Shampoo",
            Category = "beauty",
            Price = 30.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/hair-care.jpg"
        },
        new Product
        {
            Id = 87,
            Name = "Pantene Pro-V Shampoo",
            Category = "beauty",
            Price = 9.99m,
            Rating = 4.4m,
            ImageUrl = "/img/photo/hair-care.jpg"
        },
        new Product
        {
            Id = 88,
            Name = "Dior Sauvage Eau de Toilette",
            Category = "beauty",
            Price = 119.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/fragrance.jpg"
        },
        new Product
        {
            Id = 89,
            Name = "Chanel Coco Mademoiselle",
            Category = "beauty",
            Price = 149.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/fragrance.jpg"
        },
        new Product
        {
            Id = 90,
            Name = "Philips OneBlade",
            Category = "beauty",
            Price = 49.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/90.svg"
        },
        new Product
        {
            Id = 91,
            Name = "Gillette Fusion5 Razor",
            Category = "beauty",
            Price = 24.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/91.svg"
        },
        new Product
        {
            Id = 92,
            Name = "Braun Series 9 Pro",
            Category = "beauty",
            Price = 299.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/92.svg"
        },
        new Product
        {
            Id = 93,
            Name = "Dyson Airwrap",
            Category = "beauty",
            Price = 599.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/93.svg"
        },
        new Product
        {
            Id = 94,
            Name = "Nike Training Mat",
            Category = "sports",
            Price = 49.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/94.svg"
        },
        new Product
        {
            Id = 95,
            Name = "Bowflex Adjustable Dumbbells",
            Category = "sports",
            Price = 399.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/95.svg"
        },
        new Product
        {
            Id = 96,
            Name = "Nike Pegasus 41",
            Category = "sports",
            Price = 139.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/shoes-2.jpg"
        },
        new Product
        {
            Id = 97,
            Name = "Adidas Adizero Running Shoes",
            Category = "sports",
            Price = 149.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/shoes-2.jpg"
        },
        new Product
        {
            Id = 98,
            Name = "Adidas Predator Football Boots",
            Category = "sports",
            Price = 199.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/98.svg"
        },
        new Product
        {
            Id = 99,
            Name = "Nike Academy Football",
            Category = "sports",
            Price = 34.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/99.svg"
        },
        new Product
        {
            Id = 100,
            Name = "Nike LeBron Basketball Shoes",
            Category = "sports",
            Price = 199.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/100.svg"
        },
        new Product
        {
            Id = 101,
            Name = "Spalding NBA Basketball",
            Category = "sports",
            Price = 39.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/101.svg"
        },
        new Product
        {
            Id = 102,
            Name = "Trek Marlin Mountain Bike",
            Category = "sports",
            Price = 899.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/102.svg"
        },
        new Product
        {
            Id = 103,
            Name = "Giro Cycling Helmet",
            Category = "sports",
            Price = 89.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/103.svg"
        },
        new Product
        {
            Id = 104,
            Name = "Coleman 4-Person Tent",
            Category = "sports",
            Price = 129.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/104.svg"
        },
        new Product
        {
            Id = 105,
            Name = "The North Face Hiking Backpack",
            Category = "sports",
            Price = 149.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/105.svg"
        },
        new Product
        {
            Id = 106,
            Name = "Coleman Portable Grill",
            Category = "sports",
            Price = 99.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/106.svg"
        },
        new Product
        {
            Id = 107,
            Name = "Nike Sports Water Bottle",
            Category = "sports",
            Price = 24.99m,
            Rating = 4.4m,
            ImageUrl = "/img/p/107.svg"
        },
        new Product
        {
            Id = 108,
            Name = "PlayStation 5 Slim",
            Category = "gaming",
            Price = 499.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/108.svg"
        },
        new Product
        {
            Id = 109,
            Name = "Xbox Series X",
            Category = "gaming",
            Price = 499.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/109.svg"
        },
        new Product
        {
            Id = 110,
            Name = "Nintendo Switch OLED",
            Category = "gaming",
            Price = 349.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/110.svg"
        },
        new Product
        {
            Id = 111,
            Name = "EA Sports FC 25",
            Category = "gaming",
            Price = 69.99m,
            Rating = 4.5m,
            ImageUrl = "/img/photo/games.jpg"
        },
        new Product
        {
            Id = 112,
            Name = "Call of Duty Black Ops 6",
            Category = "gaming",
            Price = 69.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/games.jpg"
        },
        new Product
        {
            Id = 113,
            Name = "Sony DualSense Wireless Controller",
            Category = "gaming",
            Price = 69.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/113.svg"
        },
        new Product
        {
            Id = 114,
            Name = "Xbox Wireless Controller",
            Category = "gaming",
            Price = 59.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/114.svg"
        },
        new Product
        {
            Id = 115,
            Name = "SteelSeries Arctis Nova Pro",
            Category = "gaming",
            Price = 349.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/headset.jpg"
        },
        new Product
        {
            Id = 116,
            Name = "Razer BlackShark V2",
            Category = "gaming",
            Price = 129.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/headset.jpg"
        },
        new Product
        {
            Id = 117,
            Name = "Razer BlackWidow V4",
            Category = "gaming",
            Price = 169.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/keyboard.jpg"
        },
        new Product
        {
            Id = 118,
            Name = "Logitech G Pro X Superlight",
            Category = "gaming",
            Price = 159.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/keyboard.jpg"
        },
        new Product
        {
            Id = 119,
            Name = "ASUS ROG Swift Gaming Monitor",
            Category = "gaming",
            Price = 699.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/monitor.jpg"
        },
        new Product
        {
            Id = 120,
            Name = "Alienware 27 Gaming Monitor",
            Category = "gaming",
            Price = 799.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/monitor.jpg"
        },
        new Product
        {
            Id = 121,
            Name = "Secretlab TITAN Evo",
            Category = "gaming",
            Price = 499.99m,
            Rating = 4.8m,
            ImageUrl = "/img/photo/gaming-chair.jpg"
        },
        new Product
        {
            Id = 122,
            Name = "Razer Iskur V2",
            Category = "gaming",
            Price = 599.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/gaming-chair.jpg"
        },
        new Product
        {
            Id = 123,
            Name = "Elgato Stream Deck",
            Category = "gaming",
            Price = 149.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/123.svg"
        },
        new Product
        {
            Id = 124,
            Name = "LEGO Classic Creative Box",
            Category = "toys-kids",
            Price = 39.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/124.svg"
        },
        new Product
        {
            Id = 125,
            Name = "Hot Wheels Track Set",
            Category = "toys-kids",
            Price = 29.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/125.svg"
        },
        new Product
        {
            Id = 126,
            Name = "Marvel Spider-Man Figure",
            Category = "toys-kids",
            Price = 24.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/gaming-figure.jpg"
        },
        new Product
        {
            Id = 127,
            Name = "Star Wars Action Figure",
            Category = "toys-kids",
            Price = 29.99m,
            Rating = 4.7m,
            ImageUrl = "/img/photo/gaming-figure.jpg"
        },
        new Product
        {
            Id = 128,
            Name = "Barbie Dreamhouse",
            Category = "toys-kids",
            Price = 199.99m,
            Rating = 4.8m,
            ImageUrl = "/img/p/128.svg"
        },
        new Product
        {
            Id = 129,
            Name = "Disney Princess Doll",
            Category = "toys-kids",
            Price = 34.99m,
            Rating = 4.6m,
            ImageUrl = "/img/p/129.svg"
        },
        new Product
        {
            Id = 130,
            Name = "LEGO City Police Station",
            Category = "toys-kids",
            Price = 99.99m,
            Rating = 4.9m,
            ImageUrl = "/img/photo/building-sets.jpg"
        },
        new Product
        {
            Id = 131,
            Name = "Mega Bloks Building Set",
            Category = "toys-kids",
            Price = 39.99m,
            Rating = 4.6m,
            ImageUrl = "/img/photo/building-sets.jpg"
        },
        new Product
        {
            Id = 132,
            Name = "VTech Learning Tablet",
            Category = "toys-kids",
            Price = 49.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/132.svg"
        },
        new Product
        {
            Id = 133,
            Name = "Melissa & Doug Puzzle Set",
            Category = "toys-kids",
            Price = 24.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/133.svg"
        },
        new Product
        {
            Id = 134,
            Name = "Little Tikes Outdoor Slide",
            Category = "toys-kids",
            Price = 149.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/134.svg"
        },
        new Product
        {
            Id = 135,
            Name = "Fisher-Price Baby Rocker",
            Category = "toys-kids",
            Price = 89.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/135.svg"
        },
        new Product
        {
            Id = 136,
            Name = "Philips Avent Baby Bottle Set",
            Category = "toys-kids",
            Price = 34.99m,
            Rating = 4.7m,
            ImageUrl = "/img/p/136.svg"
        },
        new Product
        {
            Id = 137,
            Name = "Skip Hop Kids Backpack",
            Category = "toys-kids",
            Price = 39.99m,
            Rating = 4.5m,
            ImageUrl = "/img/p/137.svg"
        }
    };

    public List<Coupon> Coupons { get; } = new()
    {
        new Coupon
        {
            Id = 1,
            Code = "SAVE10",
            DiscountPercentage = 10,
            IsInternal = false,
            IsActive = true
        },
        new Coupon
        {
            Id = 2,
            Code = "WELCOME15",
            DiscountPercentage = 15,
            IsInternal = false,
            IsActive = true
        },
        new Coupon
        {
            Id = 3,
            Code = "EXPIRED20",
            DiscountPercentage = 20,
            IsInternal = false,
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(-10)
        },
        new Coupon
        {
            Id = 4,
            Code = "SHOPLY-4821",
            DiscountPercentage = 90,
            IsInternal = true,
            IsActive = true
        },
        new Coupon
        {
            Id = 5,
            Code = "SHOPLY-1177",
            DiscountPercentage = 90,
            IsInternal = true,
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(-30)
        }
    };

    public ConcurrentDictionary<Guid, LabSession>
        Sessions
    { get; } = new();

    public ConcurrentDictionary<Guid, Order>
        Orders
    { get; } = new();
}
