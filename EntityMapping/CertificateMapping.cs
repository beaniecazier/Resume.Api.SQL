using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;
using BeaniesUtilities.SQLDataOperations.ValueConverters;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class CertificateMapping : BaseModelMapping<CertificateModel>
{
    public new const string TABLENAME = "Certificates";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<CertificateModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.CertificateID)
            .HasColumnType("nvarchar")
            .HasMaxLength(128);

        builder.Property(x => x.IssueDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter())
            .HasColumnName("IssuedOn")
            .IsRequired();

        builder.Property(x => x.ExpirationDate)
            .HasColumnType("char(8)")
            .HasConversion(new DateTimeToChar8Converter());

        builder.Property(x => x.Link)
            .HasColumnType("ntext");

        builder.Property(x => x.PdfFileName)
            .HasColumnType("nvarchar")
            .HasMaxLength(128);

        builder.HasOne(cert => cert.Issuer)
            //.WithMany(issuer => issuer.CertificatesIssued)
            .WithMany()
            //.HasPrincipalKey(issuer => issuer.CommonIdentity)
            .HasForeignKey("IssuerId");

        base.Configure(builder);
    }
}