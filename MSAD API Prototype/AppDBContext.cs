
using Microsoft.EntityFrameworkCore;
using System;

namespace MSAD_API_Prototype//All the EF Core stuff here
{
    public class AppDBContext: DbContext
    {
        // This passes configuration (connection string) into base DbContext, for when database is implementd 
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }




        // Each DbSet = a literal table in SQL database
        public DbSet<User> Users { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Shop> Shops { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {//enforces the unique rules to SQL (since EF Core is being used)


            base.OnModelCreating(modelBuilder);
            //1:1 relationship between User and Shop
            modelBuilder.Entity<User>()
                .HasOne(u => u.Shop)
                .WithOne(s => s.Owner)
                .HasForeignKey<Shop>(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Shop>()
            //A shop can have multiple Listings
                .HasMany(s => s.Inventory)
                .WithOne(l => l.Shop)
                .HasForeignKey(l => l.ShopId)
                .OnDelete(DeleteBehavior.Restrict);
            //used to be 
            //.OnDelete(DeleteBehavior.somethingelse); 
            //but this causes a cascading failure



            //dummy accounts for login demonstration

            var studentId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var adminId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var shopOwnerId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var shopId = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var dummyListingId = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var item1Id = Guid.Parse("44444555-5555-5555-5555-555555555555");
            var item2Id = Guid.Parse("66666666-6666-6666-6666-666666666666");
            var item3Id = Guid.Parse("77777777-7777-7777-7777-777777777777");
            var item4Id = Guid.Parse("88888888-8888-8888-8888-888888888888");
            var yogaMatId = Guid.Parse("99999999-9999-9999-9999-999999999991");
            var labGownId = Guid.Parse("99999999-9999-9999-9999-999999999992");
            var labGogglesId = Guid.Parse("99999999-9999-9999-9999-999999999993");

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>().HasData(
                //Dummy users
                new User { UserId = studentId, Email = "student@cit.edu", Role = UserRole.Student, PasswordHash = "password123", IsEmailVerified = true },
                new User { UserId = adminId, Email = "admin@cit.edu", Role = UserRole.Admin, PasswordHash = "password123", IsEmailVerified = true },
                new User { UserId = shopOwnerId, Email = "org@cit.edu", Role = UserRole.StoreOwner, PasswordHash = "password123", IsEmailVerified = true }
            );

            modelBuilder.Entity<Shop>().HasData(
                //dummy shop
                new Shop
                {
                    ShopId = shopId,
                    OwnerId = shopOwnerId,
                    ShopName = "Engineering Student Council",
                    Status = ShopState.Approved
                }

            );

            modelBuilder.Entity<Listing>().HasData(
                new Listing
                {
                    ListingId = dummyListingId,
                    SellerId = shopOwnerId,
                    ShopId = shopId,
                    Title = "Engineering Generic Shirt",
                    Category = "Org merch",
                    Price = 380.00m,
                    IsRentable = false,
                    StockQuantity = 60

                });

                modelBuilder.Entity<Listing>().HasData(
                new Listing
                {
                    ListingId = item1Id,
                    SellerId = shopOwnerId,
                    ShopId = shopId,
                    Title = "Engineering Org Tee",
                    Category = "Apparel",
                    Price = 380.00m,
                    IsRentable = false,
                    StockQuantity = 50
                },
                new Listing
                {
                    ListingId = item2Id,
                    SellerId = shopOwnerId,
                    ShopId = shopId,
                    Title = "CpE Department Lanyard",
                    Category = "Accessories",
                    Price = 150.00m,
                    IsRentable = false,
                    StockQuantity = 100
                },
                new Listing
                {
                    ListingId = item3Id,
                    SellerId = shopOwnerId,
                    ShopId = shopId,
                    Title = "MSAD Textbook (Used)",
                    Category = "School supplies",
                    Price = 500.00m,
                    IsRentable = false,
                    StockQuantity = 2
                },
                new Listing
                {
                    ListingId = item4Id,
                    SellerId = shopOwnerId,
                    ShopId = shopId,
                    Title = "Department Jacket",
                    Category = "Apparel",
                    Price = 1200.00m,
                    IsRentable = false,
                    StockQuantity = 15
                },
                new Listing
                {
                    ListingId = yogaMatId,
                    SellerId = studentId,
                    ShopId = null,
                    Title = "PE Yoga Mat (with Strap)",
                    Category = "PE gear",
                    Price = 50.00m,
                    IsRentable = true,
                    StockQuantity = 3
                },
                new Listing
                {
                    ListingId = labGownId,
                    SellerId = studentId,
                    ShopId = null,
                    Title = "Chemistry Lab Gown (Medium)",
                    Category = "Lab gear",
                    Price = 45.00m,
                    IsRentable = true,
                    StockQuantity = 4
                },
                new Listing
                {
                    ListingId = labGogglesId,
                    SellerId = studentId,
                    ShopId = null,
                    Title = "Safety Lab Goggles (Anti-Fog)",
                    Category = "Lab gear",
                    Price = 120.00m,
                    IsRentable = false,
                    StockQuantity = 5
                }

                );




        }




    }



}



