# VB.NET + Java Swing → One MySQL Database

Two separate beginner projects that both **accept user input** and **save it into the same MySQL database**.
The VB.NET part follows the usual YouTube tutorial steps (XAMPP + MySQL connector + `Module1` with `openCon()`).

| Project | Language / GUI | Folder |
|---|---|---|
| App 1 | VB.NET Windows Forms | `VBNetStudentApp/` |
| App 2 | Java Swing | `JavaSwingStudentApp/` |
| Shared database | MySQL (`vb_tutorial`, table `tbl_sample`) | `database/vb_tutorial.sql` |

```
 VB.NET Form  ──┐
                ├──►  MySQL (XAMPP): vb_tutorial.tbl_sample
 Java Swing   ──┘
```

Both apps log in the same way (XAMPP default):

```
server=localhost   username=root   password=(blank)   database=vb_tutorial
```

### The table

| Field | Type | Notes |
|---|---|---|
| `id` | INT | Primary key, AUTO_INCREMENT |
| `fname` | VARCHAR(60) | Full name |
| `age` | INT | |
| `gender` | VARCHAR(6) | `Male` / `Female` (6 characters max) |
| `birthday` | DATE | |
| `program` | VARCHAR(60) | BSIT, BSCS, BSIS |
| `saved_from` | VARCHAR(10) | Extra: `VB.NET` or `Java`, to show which app saved the row |

---

## 🎬 Demo video

[**video/demo.mp4**](video/demo.mp4) (78 seconds). It shows a real run of both apps:
the VB.NET app saves a student, the Java app sees it and saves another, and MySQL shows both in one table.

---

## Step 1 – Start XAMPP and create the database

1. Open the **XAMPP Control Panel** → click **Start** on **Apache** and **MySQL**.
2. Go to <http://localhost/phpmyadmin> → **SQL** tab → paste the contents of `database/vb_tutorial.sql` → **Go**.

---

## Step 2 – VB.NET app (Visual Studio 2019 / 2022)

1. Install **MySQL Connector/NET** (8.0 or newer).
2. Open `VBNetStudentApp/VBNetStudentApp.vbproj`.
3. Make sure **MySql.Data** is referenced. NuGet restores it automatically. If you created your own project, add it yourself:
   *Solution Explorer → right-click **References** → **Add Reference** → search `MySql.Data` → check it → OK*.
4. Press **F5**. You should see **"Connected to database!"**.

| File | What it does |
|---|---|
| `Module1.vb` | `Public conn As MySqlConnection`, `Public cmd As MySqlCommand`, and `Sub openCon()` with the connection string |
| `Form1.vb` | Form_Load connection test, gender radio buttons, **Save** (`INSERT INTO tbl_sample`), clearing the fields |
| `Form1.Designer.vb` | The controls: `txtName`, `txtAge`, `radMale`, `radFemale`, `dtpBirthday`, `cmbProgram`, `btnSave` |

> **One difference from the video:** the video builds the INSERT by joining strings
> (`"VALUES('" & txtName.Text & "', ...)"`). This project uses `@name`, `@age` ... parameters instead.
> It works the same way, but a name like **O'Brien** won't break it and it's safe from SQL injection.

---

## Step 3 – Java Swing app

The MySQL driver is already included: `JavaSwingStudentApp/lib/mysql-connector-j-8.4.0.jar`.

| File | What it does |
|---|---|
| `src/DBConnection.java` | Same idea as `Module1.vb`: `openCon()` with URL, `root`, blank password |
| `src/StudentForm.java` | The form: name, age, gender radio buttons, birthday, program, **Save** |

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

In phpMyAdmin open `vb_tutorial` → `tbl_sample` → **Browse**, or run:

```sql
SELECT * FROM tbl_sample;
```

---

## Screenshots (real runs of both apps)

**1. VB.NET – opens and tests the connection**

![](screenshots/01_vbnet_connected.png)

**2. VB.NET – enter name, age, gender, birthday, program**

![](screenshots/02_vbnet_enter_data.png)

**3. VB.NET – click Save**

![](screenshots/03_vbnet_successfully_added.png)

**4. VB.NET – record saved (fields cleared)**

![](screenshots/04_vbnet_record_in_list.png)

**5. Java Swing – opens and tests the connection**

![](screenshots/05_java_connected.png)

**6. Java Swing – already shows the VB.NET record (same database!), enter data**

![](screenshots/06_java_enter_data.png)

**7. Java Swing – click Save**

![](screenshots/07_java_successfully_added.png)

**8. Java Swing – both records**

![](screenshots/08_java_both_records.png)

**9. VB.NET – click Refresh List: the Java record appears too**

![](screenshots/09_vbnet_refresh_shows_java_record.png)

**10. Both apps side by side**

![](screenshots/10_both_apps_same_database.png)

**11. MySQL – one table, rows from both apps**

![](screenshots/11_mysql_one_table_both_records.png)

**12. Everything together**

![](screenshots/12_full_overview.png)

---

## Common problems

| Error | Fix |
|---|---|
| `Unable to connect to any of the specified MySQL hosts` / `Communications link failure` | MySQL is not started in XAMPP |
| `Unknown database 'vb_tutorial'` | You skipped Step 1 |
| `Access denied for user 'root'` | Your root has a password. Put it in `Module1.vb` (`password=...`) and `DBConnection.java` (`PASSWORD = "..."`) |
| VB.NET: `Type 'MySqlConnection' is not defined` | Add the **MySql.Data** reference (Step 2.3) |
| Java: `No suitable driver found` | The `.jar` in `lib/` is not added as a library / not on the classpath |
