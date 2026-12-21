import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;
import java.sql.*;

/**
 * Java Swing app - Student Registration
 *
 * Saves students into the SAME MySQL database (school_db) that the
 * VB.NET app uses. Every record saved here is marked "Java".
 */
public class StudentForm extends JFrame {

    // ---------- 1. Database settings (same as the VB.NET app) ----------
    static final String DB_URL  = "jdbc:mysql://localhost:3306/school_db";
    static final String DB_USER = "student_user";
    static final String DB_PASS = "student123";

    // ---------- 2. The controls on the form ----------
    JTextField txtName  = new JTextField(20);
    JComboBox<String> cboCourse = new JComboBox<>(new String[] {"BSIT", "BSCS", "BSIS", "BSEMC"});
    JComboBox<String> cboYear   = new JComboBox<>(new String[] {"1", "2", "3", "4"});
    JTextField txtEmail = new JTextField(20);
    JButton btnSave    = new JButton("Save");
    JButton btnClear   = new JButton("Clear");
    JButton btnRefresh = new JButton("Refresh List");

    // Table that shows ALL students (from both apps)
    DefaultTableModel model = new DefaultTableModel(
            new String[] {"ID", "Full Name", "Course", "Year", "Email", "Saved From"}, 0);
    JTable table = new JTable(model);

    // ---------- 3. Build the window ----------
    public StudentForm() {
        setTitle("Java Swing - Student Registration");
        setSize(640, 480);
        setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        setLocationRelativeTo(null);

        // Title label at the top
        JLabel lblTitle = new JLabel("Student Registration (Java Swing)", SwingConstants.CENTER);
        lblTitle.setFont(new Font("SansSerif", Font.BOLD, 18));
        lblTitle.setBorder(BorderFactory.createEmptyBorder(10, 0, 5, 0));

        // Input panel: labels on the left, boxes on the right
        JPanel inputPanel = new JPanel(new GridLayout(4, 2, 8, 8)); // 4 rows, 2 columns
        inputPanel.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createTitledBorder("Enter Student Information"),
                BorderFactory.createEmptyBorder(5, 10, 5, 10)));
        inputPanel.add(new JLabel("Full Name:"));   inputPanel.add(txtName);
        inputPanel.add(new JLabel("Course:"));      inputPanel.add(cboCourse);
        inputPanel.add(new JLabel("Year Level:"));  inputPanel.add(cboYear);
        inputPanel.add(new JLabel("Email:"));       inputPanel.add(txtEmail);

        // Buttons
        JPanel buttonPanel = new JPanel();
        buttonPanel.add(btnSave);
        buttonPanel.add(btnClear);
        buttonPanel.add(btnRefresh);

        JPanel topPanel = new JPanel(new BorderLayout());
        topPanel.add(lblTitle, BorderLayout.NORTH);
        topPanel.add(inputPanel, BorderLayout.CENTER);
        topPanel.add(buttonPanel, BorderLayout.SOUTH);

        JScrollPane tablePanel = new JScrollPane(table);
        tablePanel.setBorder(BorderFactory.createTitledBorder("All Students in school_db (VB.NET + Java)"));

        getRootPane().setBorder(BorderFactory.createEmptyBorder(0, 10, 10, 10)); // margin
        add(topPanel, BorderLayout.NORTH);
        add(tablePanel, BorderLayout.CENTER);

        // What happens when each button is clicked
        btnSave.addActionListener(e -> saveStudent());
        btnClear.addActionListener(e -> clearForm());
        btnRefresh.addActionListener(e -> loadStudents());

        loadStudents(); // show the list when the window opens
    }

    // ---------- 4. Open a connection to MySQL ----------
    Connection getConnection() throws SQLException {
        return DriverManager.getConnection(DB_URL, DB_USER, DB_PASS);
    }

    // ---------- 5. SAVE button: insert the input into the database ----------
    void saveStudent() {
        String name  = txtName.getText().trim();
        String email = txtEmail.getText().trim();

        // Simple check: name is required
        if (name.isEmpty()) {
            JOptionPane.showMessageDialog(this, "Please enter the full name.");
            return;
        }

        String sql = "INSERT INTO students (full_name, course, year_level, email, source_app) "
                   + "VALUES (?, ?, ?, ?, ?)";

        // try-with-resources closes the connection for us automatically
        try (Connection con = getConnection();
             PreparedStatement ps = con.prepareStatement(sql)) {

            ps.setString(1, name);
            ps.setString(2, cboCourse.getSelectedItem().toString());
            ps.setInt(3, Integer.parseInt(cboYear.getSelectedItem().toString()));
            ps.setString(4, email);
            ps.setString(5, "Java");          // mark that this came from the Java app
            ps.executeUpdate();

            JOptionPane.showMessageDialog(this, "Student saved to database!");
            clearForm();
            loadStudents();

        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, "Database error: " + ex.getMessage());
        }
    }

    // ---------- 6. Show all students in the table ----------
    void loadStudents() {
        model.setRowCount(0); // remove old rows

        try (Connection con = getConnection();
             Statement st = con.createStatement();
             ResultSet rs = st.executeQuery("SELECT * FROM students ORDER BY id")) {

            while (rs.next()) {
                model.addRow(new Object[] {
                        rs.getInt("id"),
                        rs.getString("full_name"),
                        rs.getString("course"),
                        rs.getInt("year_level"),
                        rs.getString("email"),
                        rs.getString("source_app")
                });
            }
        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, "Cannot load students: " + ex.getMessage());
        }
    }

    // ---------- 7. CLEAR button ----------
    void clearForm() {
        txtName.setText("");
        txtEmail.setText("");
        cboCourse.setSelectedIndex(0);
        cboYear.setSelectedIndex(0);
        txtName.requestFocus();
    }

    // ---------- 8. Start the program ----------
    public static void main(String[] args) {
        SwingUtilities.invokeLater(() -> new StudentForm().setVisible(true));
    }
}
