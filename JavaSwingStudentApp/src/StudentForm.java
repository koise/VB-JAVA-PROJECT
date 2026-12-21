import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;
import java.sql.*;
import java.text.SimpleDateFormat;

public class StudentForm extends JFrame {

    JTextField txtName = new JTextField(20);
    JTextField txtAge  = new JTextField(5);
    JRadioButton radMale   = new JRadioButton("Male");
    JRadioButton radFemale = new JRadioButton("Female");
    ButtonGroup genderGroup = new ButtonGroup();
    JSpinner dtpBirthday = new JSpinner(new SpinnerDateModel());
    JComboBox<String> cmbProgram = new JComboBox<>(new String[] {"BSIT", "BSCS", "BSIS"});
    JButton btnSave    = new JButton("Save");
    JButton btnClear   = new JButton("Clear");
    JButton btnRefresh = new JButton("Refresh List");

    String gender = "";

    DefaultTableModel model = new DefaultTableModel(
            new String[] {"id", "fname", "age", "gender", "birthday", "program", "saved_from"}, 0);
    JTable dgvRecords = new JTable(model);

    public StudentForm() {
        setTitle("Java Swing - Student Registration");
        setSize(640, 520);
        setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        setLocationRelativeTo(null);

        JLabel lblTitle = new JLabel("Student Registration (Java Swing)", SwingConstants.CENTER);
        lblTitle.setFont(new Font("SansSerif", Font.BOLD, 18));
        lblTitle.setBorder(BorderFactory.createEmptyBorder(10, 0, 5, 0));

        genderGroup.add(radMale);
        genderGroup.add(radFemale);
        JPanel genderPanel = new JPanel(new FlowLayout(FlowLayout.LEFT, 0, 0));
        genderPanel.add(radMale);
        genderPanel.add(radFemale);

        dtpBirthday.setEditor(new JSpinner.DateEditor(dtpBirthday, "yyyy-MM-dd"));
        cmbProgram.setSelectedIndex(-1);

        JPanel inputPanel = new JPanel(new GridLayout(5, 2, 8, 6));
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
        tablePanel.setBorder(BorderFactory.createTitledBorder("All Records in ydardelossantos_db (VB.NET + Java)"));

        getRootPane().setBorder(BorderFactory.createEmptyBorder(0, 10, 10, 10));
        add(topPanel, BorderLayout.NORTH);
        add(tablePanel, BorderLayout.CENTER);

        radMale.addActionListener(e -> gender = "Male");
        radFemale.addActionListener(e -> gender = "Female");
        btnSave.addActionListener(e -> saveRecord());
        btnClear.addActionListener(e -> clearFields());
        btnRefresh.addActionListener(e -> loadRecords());

    }

    void testConnection() {
        try (Connection conn = DBConnection.openCon()) {
            JOptionPane.showMessageDialog(this, "Connected to database!");
        } catch (SQLException ex) {
            JOptionPane.showMessageDialog(this, ex.toString());
        }
        loadRecords();
    }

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

        String sql = "INSERT INTO student_tbl (fname, age, gender, birthday, program, saved_from) "
                   + "VALUES (?, ?, ?, ?, ?, 'Java')";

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

    void loadRecords() {
        model.setRowCount(0);

        try (Connection conn = DBConnection.openCon();
             Statement st = conn.createStatement();
             ResultSet rs = st.executeQuery("SELECT * FROM student_tbl ORDER BY id")) {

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

    void clearFields() {
        txtName.setText("");
        txtAge.setText("");
        genderGroup.clearSelection();
        gender = "";
        dtpBirthday.setValue(new java.util.Date());
        cmbProgram.setSelectedIndex(-1);
        txtName.requestFocus();
    }

    public static void main(String[] args) {
        SwingUtilities.invokeLater(() -> {
            StudentForm form = new StudentForm();
            form.setVisible(true);
            form.testConnection();
        });
    }
}
