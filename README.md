# DetailsForm – User Authentication and Personal Information Management System

## Project Overview

DetailsForm is a desktop-based application developed using C# and Windows Forms. It allows users to create personal accounts, log in securely, and manage their information through a simple graphical interface. After successful authentication, users can add, view, and modify details such as ID, Email, Age, and Address.

## Main Features

### 1. Login System
- Users can access the application using their registered username and password.
- Password characters remain hidden by default.
- A Show Password option allows users to view their passwords.
- Displays error messages for empty fields or incorrect login credentials.
- A Clear button resets both input fields.
- Provides a registration link for new users.
- Username comparison is case-insensitive, so uppercase and lowercase letters are treated equally.

### 2. User Registration
The registration page provides five input fields: Full Name, Email, Username, Password, and Confirm Password.

Before creating a new account, the application checks that:
1. All input fields are completed.
2. The email address contains '@' and a dot ('.').
3. The password contains at least four characters.
4. Both password fields have matching values.
5. The selected username has not already been registered.

Users can also use the Show Password, Clear, and Back to Login options.

### 3. Personal Details Management
After logging in, users are redirected to the main Details Form, where they can manage personal information.

The form contains four input fields: ID, Email, Age, and Address. A DataGridView is used to display all available records in an organized format.

The application provides four main operations:

- **Save:** Adds a new record to the table.
- **Data:** Displays all stored records in the DataGridView.
- **Details:** Displays the selected record's information in a message box.
- **Update:** Modifies the information of an existing selected record.

When a user selects a row from the table, its information automatically appears in the corresponding input fields.

### 4. Data Security and Storage
- User account information is stored in a local text file called `users.txt`.
- Passwords are converted into SHA-256 hashes before being saved.
- Previously registered users are loaded automatically when the application starts.
- A default administrator account is created if the user data file does not exist.

## Technologies Used

The application is developed using C# as its primary programming language and .NET Windows Forms for designing the graphical user interface. Visual Studio is used for coding, designing, debugging, and running the application. SHA-256 is implemented for password hashing, while a local text file is used to store registered user information. A DataTable and DataGridView are used to manage and display personal records during application execution.

## How to Run the Application

1. Install Visual Studio with the .NET Desktop Development workload.
2. Open the `DetailsForm.sln` solution file.
3. Wait for the project to load successfully.
4. Build the project to check for errors.
5. Press F5 to execute the application.

## How to Use the Application

1. Run the application to open the Login page.
2. For the first login, use the default administrator credentials:
   - Username: `admin`
   - Password: `1234`
3. To create a new account, click the registration link and enter the required information.
4. After successful login, the Details Form will open.
5. Enter ID, Email, Age, and Address, then click Save to add a new record.
6. Select any row from the DataGridView to display its information in the input fields.
7. Modify the required information and click Update to save the changes.
8. Click Details to view the selected record in a message box.
9. Click Data to display all available records.

## How the Application Works

The application uses a separate `UserStore` class to handle user account information. When the application starts, it checks whether the `users.txt` file exists. If the file is available, previously registered user information is loaded automatically. Otherwise, the system creates a default administrator account.

During registration, the application validates the entered information and checks whether the username is already in use. After successful validation, the password is converted into a SHA-256 hash, and the account information is saved in the text file. Each user record is stored on a separate line, with individual values separated by the pipe (`|`) character.

The personal details section uses a DataTable to store records temporarily while the application is running. The DataGridView displays the records and allows users to select and update existing information.

The `users.txt` file is generally located inside the application's output directory, such as `bin\Debug\net8.0-windows\users.txt`. If this file is deleted, the previously registered accounts will be lost, and the default administrator account will be created again.

## Limitations

- Personal information is stored temporarily in memory and is lost when the application closes.
- SHA-256 hashing is used without a salt, which is not sufficiently secure for a real-world authentication system.
- The application does not currently include Delete or Search functionality.
- User account information is stored in a text file rather than a database.

## Future Improvements

- Integrate SQL Server to store personal information permanently.
- Implement a stronger password-hashing method with individual salts.
- Add a Delete button to remove existing records.
- Introduce a Search option to find specific user information.
- Improve the graphical interface to make the application more attractive and user-friendly.

## Conclusion

DetailsForm is a basic Windows desktop application that demonstrates how C# and Windows Forms can be used to develop a user authentication and information management system. It combines registration, login verification, input validation, password hashing, and personal data management. Through this project, fundamental programming concepts such as file handling, object-oriented programming, Windows Forms controls, and data management can be understood and applied in a practical way.
