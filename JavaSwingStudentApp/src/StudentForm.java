import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;
import java.sql.*;
import java.text.SimpleDateFormat;

/**
 * Java Swing app - saves into the SAME database (vb_tutorial)
 * as the VB.NET app. The connection is in DBConnection.java.
 */
public class StudentForm extends JFrame {

    // ---------- The controls on the form ----------
    JTextField txtName = new JTextField(20);
    JTextField txtAge  = new JTextField(5);
    JRadioButton radMale   = new JRadioButton("Male");
    JRadioButton radFemale = new JRadioButton("Female");
    ButtonGroup genderGroup = new ButtonGroup();          // only one can be picked
    JSpinner dtpBirthday = new JSpinner(new SpinnerDateModel()); // date picker
    JComboBox<String> cmbProgram = new JComboBox<>(new String[] {"BSIT", "BSCS", "BSIS"});
    JButton btnSave    = new JButton("Save");
    JButton btnClear   = new JButton("Clear");
    JButton btnRefresh = new JButton("Refresh List");

    // Holds "Male" or "Female" (set by the radio buttons)
    String gender = "";

    // Table that shows ALL records (from both apps)
    DefaultTableModel model = new DefaultTableModel(
            new String[] {"id", "fname", "age", "gender", "birthday", "program", "saved_from"}, 0);
    JTable dgvRecords = new JTable(model);

    // ---------- Build the window ----------
    public StudentForm() {
        setTitle("Java Swing - Student Registration");
        setSize(640, 520);
        setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        setLocationRelativeTo(null);

        JLabel lblTitle = new JLabel("Student Registration (Java Swing)", SwingConstants.CENTER);
        lblTitle.setFont(new Font("SansSerif", Font.BOLD, 18));
        lblTitle.setBorder(BorderFactory.createEmptyBorder(10, 0, 5, 0));

        // Gender: two radio buttons side by side
        genderGroup.add(radMale);
        genderGroup.add(radFemale);
        JPanel genderPanel = new JPanel(new FlowLayout(FlowLayout.LEFT, 0, 0));
        genderPanel.add(radMale);
        genderPanel.add(radFemale);

        // Birthday shows as year-month-day
        dtpBirthday.setEditor(new JSpinner.DateEditor(dtpBirthday, "yyyy-MM-dd"));
        cmbProgram.setSelectedIndex(-1);

        // Input panel: labels on the left, inputs on the right
        JPanel inputPanel = new JPanel(new GridLayout(5, 2, 8, 6)); // 5 rows, 2 columns
        inputPanel.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createTitledBorder("Enter Student Information"),
                BorderFactory.createEmptyBorder(5, 10, 5, 10)));
        inputPanel.add(new JLabel("Name:"));     inputPanel.add(txtName);
        inputPanel.add(new JLabel("Age:"));      inputPanel.add(txtAge);
        inputPanel.add(new JLabel("Gender:"));   inputPanel.add(genderPanel);
        inputPanel.add(new JLabel("Birthday:")); inputPanel.add(dtpBirthday);
        inputPanel.add(new JLabel("Program:"));  inputPanel.add(cmbProgram);

        JPanel buttonPanel = new JPanel();
        buttonPanel.add(btnSave);
        buttonPanel.add(btnClear);
        buttonPanel.add(btnRefresh);

        JPanel topPanel = new JPanel(new BorderLayout());
        topPanel.add(lblTitle, BorderLayout.NORTH);
        topPanel.add(inputPanel, BorderLayout.CENTER);
        topPanel.add(buttonPanel, BorderLayout.SOUTH);

        JScrollPane tablePanel = new JScrollPane(dgvRecords);
        tablePanel.setBorder(BorderFactory.createTitledBorder("All Records in vb_tutorial (VB.NET + Java)"));

        getRootPane().setBorder(BorderFactory.createEmptyBorder(0, 10, 10, 10)); // margin
        add(topPanel, BorderLayout.NORTH);
        add(tablePanel, BorderLayout.CENTER);

        // What happens when you click things
        radMale.addActionListener(e -> gender = "Male");
        radFemale.addActionListener(e -> gender = "Female");
        btnSave.addActionListener(e -> saveRecord());
        btnClear.addActionListener(e -> clearFields());
        btnRefresh.addActionListener(e -> loadRecords());

    }

    // ---------- When the window opens: test the connection ----------
    void testConnection() {
        try (Connection conn = DBConnection.openCon()) {
            JOptionPane.showMessageDialog(this, "Connected to database!");
        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, ex.toString());
        }
        loadRecords();
    }

    // ---------- SAVE button: INSERT the record ----------
    void saveRecord() {
        if (txtName.getText().isEmpty() || txtAge.getText().isEmpty()
                || gender.isEmpty() || cmbProgram.getSelectedIndex() == -1) {
            JOptionPane.showMessageDialog(this, "Please fill in all fields.");
            return;
        }
        if (!txtAge.getText().matches("\\d+")) {
            JOptionPane.showMessageDialog(this, "Age must be a number.");
            return;
        }

        String birthday = new SimpleDateFormat("yyyy-MM-dd").format(dtpBirthday.getValue());

        // ? marks are filled in below (safer than joining strings with +)
        String sql = "INSERT INTO tbl_sample (fname, age, gender, birthday, program, saved_from) "
                   + "VALUES (?, ?, ?, ?, ?, 'Java')";

        // try-with-resources closes the connection for us automatically
        try (Connection conn = DBConnection.openCon();
             PreparedStatement cmd = conn.prepareStatement(sql)) {

            cmd.setString(1, txtName.getText());
            cmd.setInt(2, Integer.parseInt(txtAge.getText()));
            cmd.setString(3, gender);
            cmd.setString(4, birthday);
            cmd.setString(5, cmbProgram.getSelectedItem().toString());
            cmd.executeUpdate();

            JOptionPane.showMessageDialog(this, "Successfully added!");
            clearFields();
        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, ex.toString());
        }
        loadRecords();
    }

    // ---------- Show all records (from VB.NET and Java) ----------
    void loadRecords() {
        model.setRowCount(0); // remove old rows

        try (Connection conn = DBConnection.openCon();
             Statement st = conn.createStatement();
             ResultSet rs = st.executeQuery("SELECT * FROM tbl_sample ORDER BY id")) {

            while (rs.next()) {
                model.addRow(new Object[] {
                        rs.getInt("id"),
                        rs.getString("fname"),
                        rs.getInt("age"),
                        rs.getString("gender"),
                        rs.getString("birthday"),
                        rs.getString("program"),
                        rs.getString("saved_from")
                });
            }
        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, ex.toString());
        }
    }

    // ---------- Empty the form after saving ----------
    void clearFields() {
        txtName.setText("");
        txtAge.setText("");
        genderGroup.clearSelection();
        gender = "";
        dtpBirthday.setValue(new java.util.Date());
        cmbProgram.setSelectedIndex(-1);
        txtName.requestFocus();
    }

    // ---------- Start the program ----------
    public static void main(String[] args) {
        SwingUtilities.invokeLater(() -> {
            StudentForm form = new StudentForm();
            form.setVisible(true);
            form.testConnection();
        });
    }
}
