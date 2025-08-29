

using MEBSApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class OracleDbContext : DbContext
{
    public OracleDbContext(DbContextOptions<OracleDbContext> options) : base(options)
    {
    }
    public DbSet<EmployeeMaster> EmployeeMaster { get; set; }
    public DbSet<InfosecAcess> InfosecAcess { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Employeemaster
        modelBuilder.Entity<EmployeeMaster>(entity =>
        {
            entity.ToTable("EMPLOYEE_MASTER");
            entity.HasKey(e => e.EmpCode);
            entity.Property(e => e.EmpCode)
                .HasColumnName("EMP_CODE")
                .IsRequired();

            entity.Property(e => e.DepartmentId)
                .HasColumnName("DEPARTMENT_ID")
                .IsRequired(false);

            entity.Property(e => e.StatusId)
                .HasColumnName("STATUS_ID")
                .IsRequired(false);
        });
        #endregion

        #region InfosecAcess
        modelBuilder.Entity<InfosecAcess>(entity =>
        {
            entity.ToTable("TBL_INFOSEC_ACCESS");
            entity.HasNoKey();


            entity.Property(e => e.DepartmentId)
                .HasColumnName("COL_DEPT_ID")
                .IsRequired();

            entity.Property(e => e.EmployeeId)
                .HasColumnName("COL_EMP_ID")
                .IsRequired();

            entity.Property(e => e.StatusId)
                .HasColumnName("COL_STATUS")
                .IsRequired();

            entity.Property(e => e.FormId)
                .HasColumnName("COL_FORM_ID")
                .IsRequired();
        });
        #endregion

        base.OnModelCreating(modelBuilder);
    }
}
