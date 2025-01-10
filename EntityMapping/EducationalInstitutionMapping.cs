using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class EducationalInstitutionMapping : BaseModelMapping<EducationInstitutionModel>
{
    public new const string TABLENAME = "Institutions";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<EducationInstitutionModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.Website)
            .HasColumnType("nvarchar(MAX)")
            .HasColumnName("Link");

        builder.HasOne(institution => institution.Address)
            .WithMany()
            .HasForeignKey("AddressId");
            //.HasPrincipalKey(address => address.CommonIdentity);

        base.Configure(builder);
    }
}