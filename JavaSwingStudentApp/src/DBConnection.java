import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;

/**
 * DBConnection - the database connection (same idea as Module1.vb in VB.NET).
 * Call DBConnection.openCon() every time you need to talk to the database.
 *
 * Needs the MySQL driver: lib/mysql-connector-j-8.4.0.jar
 */
public class DBConnection {

    // Same settings as the VB.NET app (XAMPP default: root, no password)
    static final String URL      = "jdbc:mysql://localhost:3306/vb_tutorial";
    static final String USERNAME = "root";
    static final String PASSWORD = "";

    public static Connection openCon() throws SQLException {
        return DriverManager.getConnection(URL, USERNAME, PASSWORD);
    }
}
