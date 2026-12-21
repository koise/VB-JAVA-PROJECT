# VB.NET + Java Swing → One MySQL Database

Two separate beginner projects that both **accept user input** and **save it into the same MySQL database**.

| Project | Language / GUI | Folder |
|---|---|---|
| App 1 | VB.NET Windows Forms | `VBNetStudentApp/` |
| App 2 | Java Swing | `JavaSwingStudentApp/` |
| Shared database | MySQL (`ydardelossantos_db`, table `student_tbl`) | `database/ydardelossantos_db.sql` |

```
 VB.NET Form  ──┐
                ├──►  MySQL: ydardelossantos_db.student_tbl
 Java Swing   ──┘
```

Both apps log in the same way (XAMPP default):

```
server=localhost   username=root   password=(blank)   database=ydardelossantos_db
```

### The table `student_tbl`

| Field | Type | Notes |
|---|---|---|
| `id` | INT | Primary key, AUTO_INCREMENT |
| `fname` | VARCHAR(60) | Full name |
| `age` | INT | |
| `gender` | VARCHAR(6) | `Male` / `Female` |
| `birthday` | DATE | |
| `program` | VARCHAR(60) | BSIT, BSCS, BSIS |
| `saved_from` | VARCHAR(10) | `VB.NET` or `Java` (which app saved the row) |

---

## 🎬 Demo video

[**video/demo.mp4**](video/demo.mp4) (90 seconds). It shows a real run on **Apache + MySQL 8.0 + phpMyAdmin**:
the VB.NET app saves **Ydar Delos Santos**, the Java app sees that record and saves **Gambit Xmen**,
and phpMyAdmin shows both rows in one table.

---

## Step 1 – Start Apache and MySQL, then create the database

1. Open the **XAMPP Control Panel** → click **Start** on **Apache** and **MySQL**.
2. Go to <http://localhost/phpmyadmin> → **SQL** tab → paste the contents of `database/ydardelossantos_db.sql` → **Go**.

---

## Step 2 – VB.NET app (Visual Studio 2019 / 2022)

1. Open `VBNetStudentApp/VBNetStudentApp.vbproj`.
2. Make sure **MySql.Data** is referenced. NuGet restores it automatically. In a project you made yourself, add it:
   *Solution Explorer → right-click **References** → **Add Reference** → search `MySql.Data` → check it → OK*.
3. Press **F5**. You should see **"Connected to database!"**.

| File | What it does |
|---|---|
| `Module1.vb` | `Public conn`, `Public cmd`, and `Sub openCon()` with the connection string |
| `Form1.vb` | Connection test on load, gender radio buttons, **Save** (`INSERT INTO student_tbl`), clear fields, record list |
| `Form1.Designer.vb` | The controls: `txtName`, `txtAge`, `radMale`, `radFemale`, `dtpBirthday`, `cmbProgram`, `btnSave` |

---

## Step 3 – Java Swing app

The MySQL driver is already included: `JavaSwingStudentApp/lib/mysql-connector-j-8.4.0.jar`.

| File | What it does |
|---|---|
| `src/DBConnection.java` | Same idea as `Module1.vb`: `openCon()` with URL, `root`, blank password |
| `src/StudentForm.java` | The form: name, age, gender, birthday, program, **Save**, record list |

**NetBeans / IntelliJ / Eclipse:** create a Java project, copy both `.java` files into its `src` folder,
add `lib/mysql-connector-j-8.4.0.jar` as a library (NetBeans: right-click *Libraries → Add JAR/Folder*), then run `StudentForm`.

**Command line** (inside `JavaSwingStudentApp/`):

Windows:
```bash
javac -d out src/*.java
java -cp "out;lib/mysql-connector-j-8.4.0.jar" StudentForm
```

Mac / Linux:
```bash
javac -d out src/*.java
java -cp "out:lib/mysql-connector-j-8.4.0.jar" StudentForm
```

---

## Step 4 – Check that both apps use ONE database

In phpMyAdmin, open `ydardelossantos_db` → `student_tbl` → **Browse**, or run:

```sql
SELECT * FROM student_tbl;
```

---

## Screenshots (real runs of both apps)

| | |
|---|---|
| **0. Apache and MySQL running** | ![](screenshots/00_apache_mysql_running.png) |
| **1. phpMyAdmin: `student_tbl` is empty** | ![](screenshots/01_phpmyadmin_empty_table.png) |
| **2. VB.NET: connected** | ![](screenshots/02_vbnet_connected.png) |
| **3. VB.NET: enter Ydar Delos Santos** | ![](screenshots/03_vbnet_enter_data.png) |
| **4. VB.NET: Save** | ![](screenshots/04_vbnet_successfully_added.png) |
| **5. VB.NET: record saved** | ![](screenshots/05_vbnet_record_in_list.png) |
| **6. Java: connected, already shows Ydar** | ![](screenshots/06_java_connected.png) |
| **7. Java: enter Gambit Xmen** | ![](screenshots/07_java_enter_data.png) |
| **8. Java: Save** | ![](screenshots/08_java_successfully_added.png) |
| **9. Java: both records** | ![](screenshots/09_java_both_records.png) |
| **10. VB.NET: Refresh List shows Gambit** | ![](screenshots/10_vbnet_refresh_shows_java_record.png) |
| **11. Both apps side by side** | ![](screenshots/11_both_apps_same_database.png) |
| **12. phpMyAdmin: both rows in `student_tbl`** | ![](screenshots/12_phpmyadmin_both_records.png) |

---

## Common problems

| Error | Fix |
|---|---|
| `Unable to connect to any of the specified MySQL hosts` / `Communications link failure` | MySQL is not started |
| `Unknown database 'ydardelossantos_db'` | You skipped Step 1 |
| `Table 'ydardelossantos_db.student_tbl' doesn't exist` | Run `database/ydardelossantos_db.sql` again |
| `Access denied for user 'root'` | Your root has a password. Put it in `Module1.vb` (`password=...`) and `DBConnection.java` (`PASSWORD = "..."`) |
| VB.NET: `Type 'MySqlConnection' is not defined` | Add the **MySql.Data** reference |
| Java: `No suitable driver found` | The `.jar` in `lib/` is not on the classpath |
