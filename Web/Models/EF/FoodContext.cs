using Core.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Web.Models.EF
{
    public class FoodContext : DbContext
    {
        public FoodContext(DbContextOptions<FoodContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>().HasData(
     new Group()
     {
         Id = Guid.Parse("4EC316F5-28D8-4F9C-8DDB-D330F9BC1460"),
         Name = "Quản trị viên"
     }
 );
            modelBuilder.Entity<Member>().HasData(
     new Member()
     {
         Id = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
         Name = "Nguyễn Thành Nghĩa",
         LoginName = "nghia",
         Picture = "/img/user/nghia.jpg",
         Password = "202cb962ac59075b964b07152d234b70",
         Email = "nghiant.23th@sv.dla.edu.vn",
         CreatedOn = DateTime.Now,
         GroupId = Guid.Parse("4EC316F5-28D8-4F9C-8DDB-D330F9BC1460")
     }
     );
            modelBuilder.Entity<Category>().HasData(
                new Category()
                {
                    Id = Guid.Parse("5155682E-A45D-4ED2-ABCC-D7C893036D92"),
                    Name = "Root",
                    CreatedBy = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
                    CreatedOn = DateTime.Now,
                },
                new Category()
                {
                    Id = Guid.Parse("EFFD077E-AC86-4588-BEB0-62D71A229EEC"),
                    Name = "Authorized",
                    CreatedBy = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
                    CreatedOn = DateTime.Now,
                    ParentId = Guid.Parse("5155682E-A45D-4ED2-ABCC-D7C893036D92"),
                },
                new Category()
                {
                    Id = Guid.Parse("60808F0B-39F1-4166-9CEC-70322FF3C143"),
                    Name = "Nhóm Quyền",
                    CreatedBy = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
                    CreatedOn = DateTime.Now,
                    ParentId = Guid.Parse("EFFD077E-AC86-4588-BEB0-62D71A229EEC"),
                },
                new Category()
                {
                    Id = Guid.Parse("E080EC20-4496-456F-A109-C2F810879C22"),
                    Name = "Article",
                    CreatedBy = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
                    CreatedOn = DateTime.Now,
                    ParentId = Guid.Parse("5155682E-A45D-4ED2-ABCC-D7C893036D92"),
                },
                new Category()
                {
                    Id = Guid.Parse("24C9F1E2-5B1D-45EB-815F-B78F6D7749A0"),
                    Name = "Product",
                    CreatedBy = Guid.Parse("78C27F5F-3855-4255-A38B-193363050B0E"),
                    CreatedOn = DateTime.Now,
                    ParentId = Guid.Parse("5155682E-A45D-4ED2-ABCC-D7C893036D92"),
                }
                );
            modelBuilder.Entity<Role>().HasData(
                new Role()
                {
                    Id = Guid.Parse("39C325CD-45A2-4B29-AC6B-C6EF5416DCD5"),
                    Name = "Xem danh sách",
                    Code = "view-groups",
                    CategoryId = Guid.Parse("60808F0B-39F1-4166-9CEC-70322FF3C143"),
                },
                    new Role()
                    {
                        Id = Guid.Parse("551B1504-B9B8-4FF6-9AC5-4E959C49A4CB"),
                        Name = "Cập nhật",
                        Code = "edit-group",
                        CategoryId = Guid.Parse("60808F0B-39F1-4166-9CEC-70322FF3C143"),
                    }
                );
            modelBuilder.Entity<Authorized>().HasData(
                new Authorized()
                {
                    Id = Guid.NewGuid(),
                    GroupId = Guid.Parse("4EC316F5-28D8-4F9C-8DDB-D330F9BC1460"),
                    RoleId = Guid.Parse("39C325CD-45A2-4B29-AC6B-C6EF5416DCD5"),
                }
                );
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Authorized> Authorizeds { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Role> Roles { get; set; }
        protected FoodContext()
        {
        }
    }
}