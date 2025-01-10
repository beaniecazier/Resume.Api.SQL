using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;
using BeaniesUtilities.SQLDataOperations.ValueConverters;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class ProjectModelMapping : BaseModelMapping<ProjectModel>
{
    public new const string TABLENAME = "Projects";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<ProjectModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.Version)
            .HasColumnType("nvarchar(MAX)");

        builder.Property(x => x.StartDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter());

        builder.Property(x => x.CompletionDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter());

        builder.Property(x => x.ProjectUrl)
            .HasColumnType("ntext")
            .HasColumnName("Link");

        builder.Property(x => x.Description)
            .HasColumnType("ntext")
            .IsRequired();

        builder.HasMany(project => project.TechTags)
            .WithMany()
            .UsingEntity("ProjectTags",
                left => left.HasOne(typeof(TechTagModel))
                            .WithMany()
                            .HasForeignKey("TagId")
                            //.HasPrincipalKey(nameof(TechTagModel.CommonIdentity))
                            .HasConstraintName("FK_ProjectTags_Tag")
                            .OnDelete(DeleteBehavior.Cascade),
                right => right.HasOne(typeof(ProjectModel))
                            .WithMany()
                            .HasForeignKey("ProjectId")
                            //.HasPrincipalKey(nameof(ProjectModel.CommonIdentity))
                            .HasConstraintName("FK_ProjectTags_Project")
                            .OnDelete(DeleteBehavior.Cascade),
                linkBuilder => linkBuilder.HasKey("TagId", "ProjectId")
            );

        base.Configure(builder);
    }
}