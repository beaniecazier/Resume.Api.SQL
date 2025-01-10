using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class ResumeModelMapping : BaseModelMapping<ResumeModel>
{
    public new const string TABLENAME = "Resume";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<ResumeModel> builder)
    {

        builder.Property(x => x.HeroStatement)
            .HasColumnType("ntext")
            .IsRequired();

        builder.HasMany(resume => resume.Certificates)
            .WithOne()
            .HasForeignKey("PersonId");
        //.HasPrincipalKey(resume => resume.CommonIdentity);

        builder.HasMany(resume => resume.Degrees)
            .WithOne()
            .HasForeignKey("PersonId");
        //.HasPrincipalKey(resume => resume.CommonIdentity);

        builder.HasMany(resume => resume.WorkExperience)
            .WithOne()
            .HasForeignKey("PersonId");
        //.HasPrincipalKey(resume => resume.CommonIdentity);

        builder.HasMany(resume => resume.Projects)
            .WithOne()
            .HasForeignKey("PersonId");
            //.HasPrincipalKey(resume => resume.CommonIdentity);
    }
}