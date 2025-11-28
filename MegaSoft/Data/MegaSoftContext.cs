
using MegaSoft.Models;
using MegaSoft.Models.Accessories;
using MegaSoft.Models.Components;
using MegaSoft.Models.Computers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Monitor = MegaSoft.Models.Components.Monitor;

namespace MegaSoft.Data
{
    public class MegaSoftContext : IdentityDbContext<AppUser>
    {
        public MegaSoftContext(DbContextOptions<MegaSoftContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // очень важные строки сверху и снизу

            // ----------------------------------------------------------------
            //                         DEFINE KEYS
            // ----------------------------------------------------------------
            builder.Entity<Producer>().HasKey(p => p.ProducerId);

            builder.Entity<CPU>().HasKey(c => c.Id);
            builder.Entity<GPU>().HasKey(g => g.Id);
            builder.Entity<Mouse>().HasKey(m => m.Id);
            builder.Entity<Others>().HasKey(o => o.Id);
            builder.Entity<PcBuilder>().HasKey(u => u.Id);
            builder.Entity<Monitor>().HasKey(m => m.Id);
            builder.Entity<Storage>().HasKey(s => s.Id);
            builder.Entity<Keyboard>().HasKey(k => k.Id);
            builder.Entity<Mousepad>().HasKey(mp => mp.Id);
            builder.Entity<CaseBlock>().HasKey(cb => cb.Id);
            builder.Entity<HomePc>().HasKey(hpc => hpc.PcId);
            builder.Entity<Motherboard>().HasKey(mb => mb.Id);

            // ----------------------------------------------------------------
            //              COMPONENTS RELATIONS ON PRODUCER
            // ----------------------------------------------------------------

            builder.Entity<CPU>().HasOne(c => c.Producer)
                                 .WithMany(p => p.CPUs)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<GPU>().HasOne(g => g.Producer)
                                 .WithMany(p => p.GPUs)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Monitor>().HasOne(m => m.Producer)
                                 .WithMany(p => p.Monitors)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Storage>().HasOne(s => s.Producer)
                                 .WithMany(p => p.Storages)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Motherboard>().HasOne(mb => mb.Producer)
                                 .WithMany(p => p.Motherboards)
                                 .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------------------------------------------
            //              ACCESSORIES RELATIONS ON PRODUCER
            // ----------------------------------------------------------------

            builder.Entity<Others>().HasOne(o => o.Producer)
                                 .WithMany(p => p.Others)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Mouse>().HasOne(m => m.Producer)
                                 .WithMany(p => p.Mice)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Keyboard>().HasOne(k => k.Producer)
                                 .WithMany(p => p.Keyboards)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Mousepad>().HasOne(mp => mp.Producer)
                                 .WithMany(p => p.Mousepads)
                                 .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<CaseBlock>().HasOne(cb => cb.Producer)
                                 .WithMany(p => p.CaseBlocks)
                                 .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------------------------------------------
            //              HOME PC RELATIONS
            // ----------------------------------------------------------------

            builder.Entity<HomePc>().HasOne(hpc  => hpc.CaseBlock)
                                    .WithMany(cb => cb.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.Keyboard)
                                    .WithMany(k => k.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.Mouse)
                                    .WithMany(m => m.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.Mousepad)
                                    .WithMany(mp => mp.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.CPU)
                                    .WithMany(c => c.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.GPU)
                                    .WithMany(g => g.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.Monitor)
                                    .WithMany(m => m.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HomePc>().HasOne(hpc => hpc.Motherboard)
                                    .WithMany(mb => mb.HomePcs)
                                    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<IdentityRole>(entity =>
            {
                entity.Property(r => r.ConcurrencyStamp)
                      .HasColumnType("longtext");
            });

            builder.Entity<IdentityUser>(entity =>
            {
                entity.Property(u => u.ConcurrencyStamp)
                      .HasColumnType("longtext");
            });
        }          
        public DbSet<GPU> GPU { get; set; }
        public DbSet<CPU> CPUs { get; set; }
        public DbSet<Mouse> Mouse { get; set;}
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Others> Other { get; set; }
        public DbSet<PcBuilder> PcBuilders { get; set; }
        public DbSet<Storage> Storage { get; set; }
        public DbSet<Keyboard> Keyboard { get; set; }
        public DbSet<Mousepad> Mousepad { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Producer> Producers { get; set; }
        public DbSet<CaseBlock> CaseBlock { get; set; }
        public DbSet<Motherboard> Motherboard { get; set; }
        public DbSet<Laptop> Laptop { get; set; } = default!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<HomePc> HomePc { get; set; } = default!;
        public DbSet<Models.Components.Monitor> Monitor { get; set; }

    }
}
