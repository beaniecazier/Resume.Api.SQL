using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;
using BeaniesUtilities.SQLDataOperations.ValueConverters;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class WorkExperienceMapping : BaseModelMapping<WorkExperienceModel>
{
    public new const string TABLENAME = "WorkExperiences";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<WorkExperienceModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey("CompanyId")
            .IsRequired();

        //builder.Property(x => x.EmploymentType)
        //    .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter())
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter());

        builder.Property(x => x.Description)
            .HasColumnType("ntext")
            .IsRequired();

        builder.Property(work => work.Responsibilities)
            .IsRequired();
        
        builder.Property(x => x.EmploymentType)
            .HasColumnType("int")
            .HasConversion<int>()
            .IsRequired();

        builder.HasMany(experience => experience.TechUsed)
            .WithMany()
            .UsingEntity("WorkTechnologies",
                left => left.HasOne(typeof(TechTagModel))
                            .WithMany()
                            .HasForeignKey("TagId")
                            //.HasPrincipalKey(nameof(TechTagModel.CommonIdentity))
                            .HasConstraintName("FK_WorkTechnologies_Tag")
                            .OnDelete(DeleteBehavior.Cascade),
                right => right.HasOne(typeof(WorkExperienceModel))
                            .WithMany()
                            .HasForeignKey("WorkId")
                            //.HasPrincipalKey(nameof(WorkExperienceModel.CommonIdentity))
                            .HasConstraintName("FK_WorkTechnologies_Work")
                            .OnDelete(DeleteBehavior.Cascade),
                linkBuilder => linkBuilder.HasKey("TagId", "WorkId")
            );


        base.Configure(builder);
    }
}