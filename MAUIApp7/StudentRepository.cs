using SQLite;
using MAUIApp7.Models;

namespace MAUIApp7;

public class StudentRepository
{
    private string _dbPath;
    private SQLiteConnection conn;

    public string StatusMessage { get; set; }

    public StudentRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    private void Init()
    {
        if (conn != null)
            return;

        conn = new SQLiteConnection(_dbPath);
        conn.CreateTable<Student>();
    }

    public void AddNewStudent(string name)
    {
        try
        {
            Init();

            if (string.IsNullOrEmpty(name))
                throw new Exception("Valid name required");

            var result = conn.Insert(new Student { Name = name });

            StatusMessage = string.Format("{0} record(s) added (Name: {1})", result, name);
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Failed to add {0}. Error: {1}", name, ex.Message);
        }
    }

    public List<Student> GetSection()
    {
        try
        {
            Init();
            return conn.Table<Student>().ToList();
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Failed to retrieve data. {0}", ex.Message);
        }

        return new List<Student>();
    }
}