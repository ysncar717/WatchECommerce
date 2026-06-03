using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Concretes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public static class DbInitializer
    {
        public static void Seed(ShopContext context)
        {
            context.Database.Migrate();

            if (context.Set<Product>().Any()) return;
            
            // Categories
            var catClassic = new Category { Name = "Klasik Saatler" };
            var catSport = new Category { Name = "Spor Saatler" };
            var catSmart = new Category { Name = "Akıllı Saatler" };
            context.Set<Category>().AddRange(catClassic, catSport, catSmart);
            context.SaveChanges();

            // SubCategories
            var subAutomatic = new Subcategory { Name = "Otomatik", Category = catClassic };
            var subQuartz = new Subcategory { Name = "Quartz", Category = catClassic };
            var subChronograph = new Subcategory { Name = "Kronograf", Category = catSport };
            var subDigital = new Subcategory { Name = "Dijital", Category = catSmart };
            context.Set<Subcategory>().AddRange(subAutomatic, subQuartz, subChronograph, subDigital);
            context.SaveChanges();

            // Brands
            var brandRolex = new Brand { Name = "Rolex" };
            var brandOmega = new Brand { Name = "Omega" };
            var brandSeiko = new Brand { Name = "Seiko" };
            var brandCasio = new Brand { Name = "Casio" };
            var brandTissot = new Brand { Name = "Tissot" }; 
            var brandCartier = new Brand { Name = "Cartier" };
           
            context.Set<Brand>().AddRange(brandRolex, brandOmega, brandSeiko, brandCasio, brandTissot, brandCartier);
            context.SaveChanges();

            
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Submariner Blue",
                    Price = 700500,
                    DiscountRate = 10,
                    Brand = brandRolex,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/rolex-submariner.jpg", IsCoverImage = true } }
                },
                
                new Product
                {
                    Name = "Cosmograph Daytona Platinum", 
                    Price = 900000, 
                    DiscountRate = 10, Active = true, 
                    Brand = brandRolex, 
                    SubCategory = subChronograph,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/cosmograph-daytona.jpg", IsCoverImage = true } }
                },

                new Product
                {
                    Name = "Day-Date 40 mm",
                    Price = 420000,
                    DiscountRate = 10, Active = true,
                    Brand = brandRolex,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/rolex-daydate.jpg", IsCoverImage = true } }
                },


                new Product
                {
                    Name = "Speedmaster Moonwatch",
                    Price = 685000,
                    DiscountRate = 5,
                    Brand = brandOmega,
                    SubCategory = subChronograph,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/OMEGA-Speedmaster-Moonwatch.jpg", IsCoverImage = true } }
                },

                new Product
                {
                    Name = "Seamaster Diver",
                    Price = 165000,
                    DiscountRate = 10, Active = true,
                    Brand = brandOmega,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/seamaster-diver.jpg", IsCoverImage = true } }
                },

                new Product
                {
                    Name = "Constellation",
                    Price = 135000,
                    DiscountRate = 10, Active = true,
                    Brand = brandOmega,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/omega-constellation.jpg", IsCoverImage = true } }
                },

                new Product
                {
                    Name = "Presage Automatic", 
                    Price = 18500, 
                    DiscountRate = 12, Active = true, 
                    Brand = brandSeiko, 
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/seiko-presage.jpg", IsCoverImage = true } }
                },
                
                new Product
                {
                    Name = "Seiko 5 Sports GMT", 
                    Price = 12700, 
                    DiscountRate = 8, Active = true, 
                    Brand = brandSeiko, 
                    SubCategory = subChronograph,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/seiko-sports-5-gmt.jpg", IsCoverImage = true } }
                },
                
                
                new Product
                {
                    Name = "Prx Powermatic", 
                    Price = 25000, 
                    DiscountRate = 15, Active = true, 
                    Brand = brandTissot, 
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/tissot-prx.jpg", IsCoverImage = true } }
                },

                new Product
                {
                    Name = "Squelette",
                    Price = 54000,
                    DiscountRate = 15, Active = true,
                    Brand = brandTissot,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/tissot-squelette.jpg", IsCoverImage = true } }
                },

                 new Product
                 {
                    Name = "Retro Watch",
                    Price = 1800,
                    DiscountRate = 0,
                    Brand = brandCasio,
                    SubCategory = subDigital,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/retro-watch.jpg", IsCoverImage = true } }
                 },

                 new Product
                 {
                    Name = "Quartz Leather Strap",
                    Price = 2600,
                    DiscountRate = 0,
                    Brand = brandCasio,
                    SubCategory = subQuartz,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/leather-strap.jpg", IsCoverImage = true } }
                 },


                 new Product
                 {
                    Name = "G-Shock Full Metal",
                    Price = 22500,
                    DiscountRate = 0,
                    Brand = brandCasio,
                    SubCategory = subDigital,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/g-shock-full-metal.jpg", IsCoverImage = true } }
                 },


                new Product
                {
                    Name = "Santos De Cartier",
                    Price = 465000,
                    DiscountRate = 0,
                    Brand = brandCartier,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/cartier-santos.jpg", IsCoverImage = true } }
                },
               
                new Product
                {
                    Name = "Tank Must",
                    Price = 850000,
                    DiscountRate = 0,
                    Brand = brandCartier,
                    SubCategory = subAutomatic,
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/tank-must.jpg", IsCoverImage = true } }
                }
            };

            context.Set<Product>().AddRange(products);
            context.SaveChanges();
        }
    }
}
