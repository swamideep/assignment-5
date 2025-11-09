// QueryConstructor.cs

public class QueryConstructor {

  public QueryConstructor() {
    client = new PostgreSQL_Client("university_database", "deepeshghimire", "");
    // retain university database
    // but change username and password
  }
 
  public PostgreSQL_Client client;

  // method definitions

  // dynamicQuery()
  // Get user-defined query, send query to db

  public void dynamicQuery() {
    // defining the query 
    Console.Write("Please type any SQL query: ");
    string? sql = Console.ReadLine();
  
    // printing query string to console
    Console.Write("Query to be executed: ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(sql+ "\n");
    Console.ForegroundColor = ConsoleColor.Black;

    // executing query
    client.query(sql);
  } // end method dynamicQuery() 

  // composedQuery()
  // Get dynamic part from user,
  // then compose dynamic and static part,
  // and send query to db

  virtual public void composedQuery() {
    // defining the query
    string staticSQLbefore = "select * from course where course_id = '";
    Console.Write("Please type id of a course: ");
    string? user_defined = Console.ReadLine();
    string staticSQLafter = "' and dept_name != 'Biology'";
    string sql = staticSQLbefore + user_defined + staticSQLafter;

    // printing query string to console
    Console.Write("Query to be executed: " + staticSQLbefore);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write(user_defined);
    Console.ForegroundColor = ConsoleColor.Black;
    Console.WriteLine(staticSQLafter+ "\n");

    // executing query
    client.query(sql);
  }
  // NEW METHOD updated
  public void safeComposedQuery() {
    // 1. Calls stored database function safe_course()
    string sql = "SELECT * FROM safe_course(@course_id)";
    
    Console.Write("Please type id of a course: ");
    string? user_defined = Console.ReadLine();

    // printing query string to console
    Console.Write("Query to be executed: SELECT * FROM safe_course(");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write(user_defined);
    Console.ForegroundColor = ConsoleColor.Black;
    Console.WriteLine(")\n");

    // 2. Uses separate parameter passing by calling query/3
    client.query(sql, "course_id", user_defined);
  }
}
