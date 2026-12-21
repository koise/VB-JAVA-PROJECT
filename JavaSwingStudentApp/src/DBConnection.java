import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;

public class DBConnection {

    static final String URL      = "jdbc:mysql://localhost:3306/ydardelossantos_db";
    static final String USERNAME = "root";
    static final String PASSWORD = "";

    public static Connection openCon() throws SQLException {
        return DriverManager.getConnection(URL, USERNAME, PASSWORD);
    }
}
