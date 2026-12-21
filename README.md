# VB.NET + Java Swing → One MySQL Database

Two separate beginner projects that both **accept user input** and **save it into the same MySQL database**.

| Project | Language / GUI | Folder |
|---|---|---|
| App 1 | VB.NET Windows Forms | `VBNetStudentApp/` |
| App 2 | Java Swing | `JavaSwingStudentApp/` |
| Shared database | MySQL (`school_db`, table `students`) | `database/school_db.sql` |

Both apps use the **same connection details**:

```
Server:   localhost   Port: 3306
Database: school_db
User:     student_user
Password: student123
```

Each saved row has a `source_app` column (`VB.NET` or `Java`), so you can see which app saved it.

```
 VB.NET Form  ──┐
                ├──►  MySQL: school_db.students
 Java Swing   ──┘
```

---

## Step 1 – Create the database (do this once)

1. Install **MySQL Server** + **MySQL Workbench** (or use XAMPP).
2. Open MySQL Workbench → **File → Open SQL Script** → choose `database/school_db.sql` → click the ⚡ (Execute) button.

Or on the command line:

```bash
mysql -u root -p < database/school_db.sql
```

> Using `root` instead? Just change the user/password at the top of `Form1.vb` and `StudentForm.java`.

---

## Step 2 – Run the VB.NET app

1. Open `VBNetStudentApp/VBNetStudentApp.vbproj` in **Visual Studio 2022**.
2. The NuGet package **MySql.Data** restores automatically
   (if not: *Project → Manage NuGet Packages → Browse → MySql.Data → Install*).
3. Press **F5**.

Files to read:
- `Form1.vb` – all the code (Save / Clear / Refresh List)
- `Form1.Designer.vb` – the controls on the form (made by the designer)

---

## Step 3 – Run the Java Swing app

The MySQL driver is already included: `JavaSwingStudentApp/lib/mysql-connector-j-8.4.0.jar`.

**NetBeans / IntelliJ / Eclipse:** create a Java project, copy `src/StudentForm.java` into it,
add `lib/mysql-connector-j-8.4.0.jar` as a library (NetBeans: right-click *Libraries → Add JAR/Folder*), then Run.

**Command line** (inside `JavaSwingStudentApp/`):

Windows:
```bash
javac -d out src/StudentForm.java
java -cp "out;lib/mysql-connector-j-8.4.0.jar" StudentForm
```

Mac / Linux:
```bash
javac -d out src/StudentForm.java
java -cp "out:lib/mysql-connector-j-8.4.0.jar" StudentForm
```

---

## Step 4 – Check that both apps use ONE database

```sql
SELECT * FROM school_db.students;
```

---

## Screenshots (real runs of both apps)

**1. VB.NET – enter data**

![](screenshots/01_vbnet_enter_data.png)

**2. VB.NET – click Save**

![](screenshots/02_vbnet_saved_message.png)

**3. VB.NET – record is in the database**

![](screenshots/03_vbnet_record_in_list.png)

**4. Java Swing – opens and already shows the VB.NET record (same database!), enter data**

![](screenshots/04_java_enter_data.png)

**5. Java Swing – click Save**

![](screenshots/05_java_saved_message.png)

**6. Java Swing – both records (VB.NET + Java)**

![](screenshots/06_java_both_records_in_list.png)

**7. VB.NET – click Refresh List: the Java record appears too**

![](screenshots/07_vbnet_refresh_shows_java_record.png)

**8. Both apps side by side**

![](screenshots/08_both_apps_same_database.png)

**9. MySQL – one table, rows from both apps**

![](screenshots/09_mysql_one_database_both_records.png)

**10. Everything together**

![](screenshots/10_full_overview.png)

---

## Common problems

| Error | Fix |
|---|---|
| `Access denied for user 'student_user'` | Run `database/school_db.sql` again, or change user/password in both apps |
| `Unknown database 'school_db'` | You skipped Step 1 |
| `Unable to connect to any of the specified MySQL hosts` / `Communications link failure` | MySQL server is not running (start it in XAMPP or Services) |
| Java: `No suitable driver found` | The `.jar` in `lib/` is not on the classpath |
| VB.NET: `Type 'MySqlConnection' is not defined` | Install the **MySql.Data** NuGet package |
