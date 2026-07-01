using Common.Utilities;
using Entities;
using Entities.Gvex;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Data
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, int>
    {

        public ApplicationDbContext(DbContextOptions options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entitiesAssembly = typeof(IEntity).Assembly;

            modelBuilder.RegisterAllEntities<IEntity>(entitiesAssembly);
            modelBuilder.RegisterEntityTypeConfiguration(entitiesAssembly);
            modelBuilder.AddRestrictDeleteBehaviorConvention();
            modelBuilder.AddSequentialGuidForIdConvention();

            modelBuilder.Entity<User>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Author>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<AuthorTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<CategoryTitle>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<CategoryTree>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<CategoryTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<City>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<ConfigDashboard>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<ConfirmEmail>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Country>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<EmailSetting>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Language>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Links>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Panel>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Poem>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<PoemPraiser>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<PoemText>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<PoemTextTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<PoemTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Praiser>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<PraiserTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Request>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<BaseText>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<BaseTextTranslation>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Banner>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<SocialNetwork>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<Info>().HasQueryFilter(y => y.IsDeleted == false);
            modelBuilder.Entity<InfoTranslation>().HasQueryFilter(y => y.IsDeleted == false);
        }

        public override int SaveChanges()
        {
            _cleanString();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            _cleanString();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            _cleanString();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            _cleanString();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void _cleanString()
        {
            var changedEntities = ChangeTracker.Entries()
                .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified);
            foreach (var item in changedEntities)
            {
                if (item.Entity == null)
                    continue;

                var properties = item.Entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead && p.CanWrite && p.PropertyType == typeof(string));

                foreach (var property in properties)
                {
                    var propName = property.Name;
                    var val = (string)property.GetValue(item.Entity, null);

                    if (val.HasValue())
                    {
                        var newVal = val.Fa2En().FixPersianChars();
                        if (newVal == val)
                            continue;
                        property.SetValue(item.Entity, newVal, null);
                    }
                }
            }
        }
    }
}
