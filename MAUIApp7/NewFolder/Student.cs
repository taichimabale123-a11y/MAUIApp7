using SQLite;

namespace MAUIApp7.Models;

[Table("section")]
public class Student
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(250)]
    public string Name { get; set; }
}