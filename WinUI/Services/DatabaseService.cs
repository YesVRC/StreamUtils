using Google.Apis.YouTube.v3.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinUI.Models;

namespace WinUI.Services;

public partial class DatabaseService : DbContext
{
    public DbSet<KV> KV {  get; set; }
    public DbSet<ChatMessage> ChatMessage { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite($"Data Source={Path.Join(Constants.RootDirectoryPath, "sqlite.db")}");
    }

    public async Task Init()
    {
        await Database.MigrateAsync();
    }

}
