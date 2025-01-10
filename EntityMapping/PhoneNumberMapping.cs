using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class PhoneNumberMapping : BaseModelMapping<PhoneNumberModel>
{
    public new const string TABLENAME = "PhoneNumbers";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<PhoneNumberModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.CountryCode)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(x => x.AreaCode)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(x => x.TelephonePrefix)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(x => x.LineNumber)
            .HasColumnType("smallint")
            .IsRequired();

        base.Configure(builder);
    }
}