using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;
using BeaniesUtilities.SQLDataOperations.ValueConverters;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class EducationDegreeMapping : BaseModelMapping<EducationDegreeModel>
{
    public new const string TABLENAME = "Degrees";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<EducationDegreeModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.GPA)
            .HasColumnType("numeric");

        builder.Property(x => x.StartDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter())
            .IsRequired();

        builder.Property(x => x.EndDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter());

        builder.HasOne(degree => degree.Institution)
            //.WithMany(issuer => issuer.DegreesGiven)
            .WithMany()
            //.HasPrincipalKey(issuer => issuer.CommonIdentity)
            .HasForeignKey("IssuerId");

        base.Configure(builder);
    }
}