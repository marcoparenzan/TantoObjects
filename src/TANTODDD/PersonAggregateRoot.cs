using Microsoft.EntityFrameworkCore;
using TANTODTO;

namespace TANTODDD;

public class PersonAggregateRoot: DbContext
{
    public PersonAggregateRoot(DbContextOptions<PersonAggregateRoot> options) : base(options)
    { 
    }

    DbSet<PersonEntity> Persons => Set<PersonEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PersonEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
        });
    }

    public int SetPerson(string firstName, string lastName)
    {
        var person = new PersonEntity
        {
            FirstName = firstName,
            LastName = lastName
        };
        Persons.Add(person);
        SaveChanges();
        return person.Id;
    }

    public PersonDTO Find(string fullName)
    {
        var names = fullName.Split(' ');
        var firstName = names[0];
        var lastName = names.Length > 1 ? names[1] : string.Empty;
        var person = Persons.FirstOrDefault(p => p.FirstName == firstName && p.LastName == lastName);
        if (person == null)
        {
            return null;
        }
        return new PersonDTO(person.Id, $"{person.FirstName} {person.LastName}");
    }

}

internal class PersonEntity
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

