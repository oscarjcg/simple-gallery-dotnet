using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using sg_dotnet.Models;

namespace sg_dotnet.Data
{
    public partial class GalleryDbContext: IdentityDbContext<IdentityUser>
    {
        public DbSet<Category> categories { get; set; }
        public DbSet<Channel> channels { get; set; }
        public DbSet<Comment> comments { get; set; }
        public DbSet<ChannelType> channelTypes { get; set; }

        public GalleryDbContext(DbContextOptions<GalleryDbContext> options): base(options)
        {
        }
    }
}

