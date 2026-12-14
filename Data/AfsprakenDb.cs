using Microsoft.EntityFrameworkCore;
using AfsprakenApi.Models;

namespace AfsprakenApi.Data;

public class AfsprakenDb : DbContext
{
    public AfsprakenDb(DbContextOptions<AfsprakenDb> options) : base (options) {}

    public DbSet<Behandeling> Behandelingen => Set<Behandeling>();
    public DbSet<Afspraak> Afspraken => Set<Afspraak>();
}