using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;
using BeaniesUtilities.SQLDataOperations.ValueConverters;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class TechTagMapping : BaseModelMapping<TechTagModel>
{
    public new const string TABLENAME = "TechTags";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<TechTagModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.Category).
            HasConversion(new ListSkillCategoryToIntArrayConverter()).
            IsRequired();

        builder.Property(x => x.URL)
            .HasColumnType("ntext")
            .HasColumnName("Link");

        builder.Property(x => x.Description)
            .HasColumnType("ntext");

        base.Configure(builder);
    }
}