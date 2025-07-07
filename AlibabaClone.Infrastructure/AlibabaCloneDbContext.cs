using AlibabaClone.Domain.Aggregates;
using AlibabaClone.Domain.Aggregates.AccountAggregates;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.CompanyAggregates;
using AlibabaClone.Domain.Aggregates.LocationAggregates;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Aggregates.VehicleAggregates;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure
{
    public class AlibabaCloneDbContext : DbContext
    {
        #region [ - Ctor - ]
        public AlibabaCloneDbContext(DbContextOptions<AlibabaCloneDbContext> options) : base(options) { }
        #endregion

        #region [ - DbSets - ]

        #region [ - Account - ]
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountRole> AccountRoles { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<Role> Roles { get; set; }
        #endregion

        #region [ - Company - ]
        public DbSet<Company> Companies { get; set; }
        #endregion

        #region [ - Location - ]
        public DbSet<City> Cities { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<LocationType> LocationTypes { get; set; }
        #endregion

        #region [ - Transaction - ]
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionType> TransactionTypes { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        #endregion

        #region [ - Transportation - ]
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketOrder> TicketOrders { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<Transportation> Transportations { get; set; }
        #endregion

        #region [ - Vehicle - ]
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        #endregion

        #endregion

        #region [ - Methods - ]

        #region [ - OnModelCreating(ModelBuilder modelBuilder) - ]
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.UseCollation("Persian_100_CI_AI");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlibabaCloneDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        #endregion

        #region [ - OnConfiguring(DbContextOptionsBuilder optionsBuilder) - ]
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }
        #endregion

        #endregion
    }
}
