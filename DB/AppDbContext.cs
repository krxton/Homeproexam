using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<TodoApi.UserLike> UserLikes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // เพิ่มบรรทัดด้านล่างนี้เพื่อสั่งให้ EF Core เจน ID อัตโนมัติด้วย Postgres IDENTITY
    modelBuilder.Entity<Book>()
        .Property(b => b.id)
        .UseIdentityByDefaultColumn(); 
}
}



