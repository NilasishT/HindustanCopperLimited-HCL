using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Infrastructure;


namespace Hindustancopperlimited.Models
{
    public class Vw_Applicationdetailscontext:DbContext
    {

        public Vw_Applicationdetailscontext()
            : base("name=HclEntities")
        {
            // Get the ObjectContext related to this DbContext
            var objectContext = (this as IObjectContextAdapter).ObjectContext;
            // Sets the command timeout for all the commands
            objectContext.CommandTimeout = 300;
        }
        public DbSet<vw_ITIListCandidate> vw_ITIListCandidate { get; set; }
        public DbSet<Vw_Applicationdetails> Vw_Applicationdetails { get; set; }
        public DbSet<Vw_ApplicationdetailsNew> Vw_ApplicationdetailsNew { get; set; }
        public DbSet<vw_HallTicket> vw_HallTicket { get; set; }
        public DbSet<vw_InterviewLetter> vw_InterviewLetter { get; set; }
        public DbSet<tbl_transactions> tbl_transactions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<vw_ListCandidate> vw_ListCandidate { get; set; }
        public DbSet<vw_DraftData> vw_DraftData { get; set; }
        public DbSet<AdvId99_CandidateDetails> AdvId99_CandidateDetails { get; set; }
        public DbSet<AdvId99_CandidateDetailsInterview> AdvId99_CandidateDetailsInterview { get; set; }

        public DbSet<AdvId99_CandidateDetailsInterview_139> AdvId99_CandidateDetailsInterview_139 { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vw_Applicationdetails>().HasKey(p => p.Pk_int_CandidateRegistrationID);
            modelBuilder.Entity<Vw_Applicationdetails>().Property(c => c.Pk_int_CandidateRegistrationID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            modelBuilder.Entity<Vw_ApplicationdetailsNew>().HasKey(p => p.Pk_int_CandidateRegistrationID);
            modelBuilder.Entity<Vw_ApplicationdetailsNew>().Property(c => c.Pk_int_CandidateRegistrationID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

             modelBuilder.Entity<AdvId99_CandidateDetails>().HasKey(p => p.Pk_int_CandidateRegistrationID);
            modelBuilder.Entity<AdvId99_CandidateDetails>().Property(c => c.Pk_int_CandidateRegistrationID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            base.OnModelCreating(modelBuilder);
        }
        public override int SaveChanges()
        {
            foreach (var ent in this.ChangeTracker.Entries().Where(p => p.State == System.Data.EntityState.Added || p.State == System.Data.EntityState.Deleted || p.State == System.Data.EntityState.Modified))
            {
                // For each changed record, get the audit record entries and add them
                foreach (AuditLog x in GetAuditRecordsForChange(ent))
                {
                    this.AuditLogs.Add(x);
                }
            }

            // Call the original SaveChanges(), which will save both the changes made and the audit records
            return base.SaveChanges();
        }


        private List<AuditLog> GetAuditRecordsForChange(DbEntityEntry dbEntry)
        {
            List<AuditLog> result = new List<AuditLog>();

            DateTime changeTime = DateTime.UtcNow;

            // Get the Table() attribute, if one exists
            //TableAttribute tableAttr = dbEntry.Entity.GetType().GetCustomAttributes(typeof(TableAttribute), false).SingleOrDefault() as TableAttribute;

            TableAttribute tableAttr = dbEntry.Entity.GetType().GetCustomAttributes(typeof(TableAttribute), true).SingleOrDefault() as TableAttribute;

            // Get table name (if it has a Table attribute, use that, otherwise get the pluralized name)
            string tableName = tableAttr != null ? tableAttr.Name : dbEntry.Entity.GetType().Name;

            // Get primary key value (If you have more than one key column, this will need to be adjusted)
            var keyNames = dbEntry.Entity.GetType().GetProperties().Where(p => p.GetCustomAttributes(typeof(KeyAttribute), false).Count() > 0).ToList();

            string keyName = keyNames[0].Name; //dbEntry.Entity.GetType().GetProperties().Single(p => p.GetCustomAttributes(typeof(KeyAttribute), false).Count() > 0).Name;

            if (dbEntry.State == System.Data.EntityState.Added)
            {
                // For Inserts, just add the whole record
                // If the entity implements IDescribableEntity, use the description from Describe(), otherwise use ToString()

                foreach (string propertyName in dbEntry.CurrentValues.PropertyNames)
                {
                    result.Add(new AuditLog()
                    {
                        AuditLogId = Guid.NewGuid(),
                        UserId = Convert.ToString(System.Web.HttpContext.Current.Session["UserID"]),
                        HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                        EventDateUTC = changeTime,
                        EventType = "A",    // Added
                        TableName = tableName,
                        RecordId = Convert.ToInt64(dbEntry.CurrentValues.GetValue<object>(keyName)),
                        ColumnName = propertyName,
                        NewValue = dbEntry.CurrentValues.GetValue<object>(propertyName) == null ? null : dbEntry.CurrentValues.GetValue<object>(propertyName).ToString()
                    }
                            );
                }
            }
            else if (dbEntry.State == System.Data.EntityState.Deleted)
            {
                // Same with deletes, do the whole record, and use either the description from Describe() or ToString()
                result.Add(new AuditLog()
                {
                    AuditLogId = Guid.NewGuid(),
                    UserId = Convert.ToString(System.Web.HttpContext.Current.Session["UserID"]),
                    HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                    EventDateUTC = changeTime,
                    EventType = "D", // Deleted
                    TableName = tableName,
                    RecordId = Convert.ToInt64(dbEntry.OriginalValues.GetValue<object>(keyName)),
                    ColumnName = "*ALL"
                    //NewValue = (dbEntry.OriginalValues.ToObject() is IDescribableEntity) ? (dbEntry.OriginalValues.ToObject() as IDescribableEntity).Describe() : dbEntry.OriginalValues.ToObject().ToString()
                }
                    );
            }
            else if (dbEntry.State == System.Data.EntityState.Modified)
            {
                foreach (string propertyName in dbEntry.OriginalValues.PropertyNames)
                {
                    // For updates, we only want to capture the columns that actually changed
                    if (!object.Equals(dbEntry.OriginalValues.GetValue<object>(propertyName), dbEntry.CurrentValues.GetValue<object>(propertyName)))
                    {
                        result.Add(new AuditLog()
                        {
                            AuditLogId = Guid.NewGuid(),
                            UserId = Convert.ToString(System.Web.HttpContext.Current.Session["UserID"]),
                            HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                            EventDateUTC = changeTime,
                            EventType = "M",    // Modified
                            TableName = tableName,
                            RecordId = Convert.ToInt64(dbEntry.OriginalValues.GetValue<object>(keyName)),
                            ColumnName = propertyName,
                            OriginalValue = dbEntry.OriginalValues.GetValue<object>(propertyName) == null ? null : dbEntry.OriginalValues.GetValue<object>(propertyName).ToString(),
                            NewValue = dbEntry.CurrentValues.GetValue<object>(propertyName) == null ? null : dbEntry.CurrentValues.GetValue<object>(propertyName).ToString()
                        }
                            );
                    }
                }
            }
            // Otherwise, don't do anything, we don't care about Unchanged or Detached entities

            return result;
        }
    }
}
