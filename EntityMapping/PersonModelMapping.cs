using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BeaniesUtilities.SQLDataOperations.EntityMapping;
using BeaniesUtilities.Models.Resume;

namespace BeaniesUtilities.SQLDataOperations.Resume.SQL.EntityMapping;

public class PersonModelMapping : BaseModelMapping<PersonModel>
{
    public new const string TABLENAME = "Person";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    // https://learn.microsoft.com/en-us/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16
    public override void Configure(EntityTypeBuilder<PersonModel> builder)
    {
        builder.ToTable(TABLENAME)
            .HasKey(x => x.EntryIdentity);

        builder.Property(x => x.PreferedName)
            .HasColumnType("nvarchar")
            .HasMaxLength(512);

        builder.Property(x => x.Pronouns);

        builder.Property(x => x.Emails);

        builder.Property(x => x.Socials);

        builder.HasMany(person => person.PhoneNumbers)
            .WithOne()
            .HasForeignKey("PersonId");
            //.HasPrincipalKey(person => person.CommonIdentity);

        builder.HasMany(person => person.Addresses)
            .WithMany()
            .UsingEntity("AddressOfPerson",
                left => left.HasOne(typeof(AddressModel))
                            .WithMany()
                            .HasForeignKey("AddressId")
                            //.HasPrincipalKey(nameof(AddressModel.CommonIdentity))
                            .HasConstraintName("FK_AddressOfPerson_Address")
                            .OnDelete(DeleteBehavior.Cascade),
                right => right.HasOne(typeof(PersonModel))
                            .WithMany()
                            .HasForeignKey("PersonId")
                            //.HasPrincipalKey(nameof(PersonModel.CommonIdentity))
                            .HasConstraintName("FK_AddressOfPerson_Person")
                            .OnDelete(DeleteBehavior.Cascade),
                linkBuilder => linkBuilder.HasKey("AddressId", "PersonId")
                );

        base.Configure(builder);
    }
}