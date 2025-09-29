public class Student
{

    private int id;
    private string firstName;
    private string lastName;
    private string email;
    private string dateOfBirth;
    private string phoneNumber;
    private string standard;

    // seting and getting  properties of the class
    public int Id { get { return id; } set { id = value; } }
    public string FirstName { get { return firstName; } set { firstName = value; } }
    public string LastName { get { return lastName; } set { lastName = value; } }
    public string Email { get { return email; } set { email = value; } }
    public string DateOfBirth { get { return dateOfBirth; } set { dateOfBirth = value; } }
    public string PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
    public string Standard { get { return standard; } set { standard = value; } }


    public Student()
    {
        id = 0;
        firstName = string.Empty;
        lastName = string.Empty;
        email = string.Empty;
        dateOfBirth = string.Empty;
        phoneNumber = string.Empty;
        standard = string.Empty;

    }

}


public class Teacher
{
    private int teacherId;
    private string firstName;
    private string lastName;
    private string email;
    private string dateOfJoin;
    private string phoneNumber;
    private string experties;

    public int TeacherId { get { return teacherId; } set { teacherId = value; } }
    public string FirstName { get { return firstName; } set { firstName = value; } }
    public string LastName { get { return lastName; } set { lastName = value; } }
    public string Email { get { return email; } set { email = value; } }
    public string DateOfJoin { get { return dateOfJoin; } set { dateOfJoin = value; } }
    public string PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
    public string Experties { get { return experties; } set { experties = value; } }

    public Teacher()
    {
        teacherId = 0;
        firstName = string.Empty;
        lastName = string.Empty;
        email = string.Empty;
        dateOfJoin = string.Empty;
        phoneNumber = string.Empty;
        experties = string.Empty;

    }

}
public class MyClass
{

    static List<Student> students = new List<Student>();
    static List<Teacher> teachers = new List<Teacher>();
    static void AddStudent(int id, string firstName, string lastName, string email, string dob, string mobileNo, string standard)
    {
        // this is class that are save the user in the table
        Student student = new Student();
        student.Id = id;
        student.FirstName = firstName;
        student.LastName = lastName;
        student.Email = email;
        student.DateOfBirth = dob;
        student.Standard = standard;
        student.PhoneNumber = mobileNo;
        students.Add(student);
        Console.WriteLine("Student Added...!!");
        getStudents();

    }
    static void UpdateStudent(int id, string firstName, string lastName, string email, string dob, string mobileNo, string standard)
    {

        // this is class that are update the user in the table

        if (!(students.Count > 0))
        {
            Console.WriteLine("There is No student Present");
        }
        else
        {
            bool isFound = false;
            for (int i = 0; i < students.Count; i++)
            {

                if (students[i].Id == id)
                {

                    if (!(firstName == "N/A"))
                        students[i].FirstName = firstName;
                    if (!(lastName == "N/A"))
                        students[i].LastName = lastName;
                    if (!(email == "N/A"))
                        students[i].Email = email;
                    if (!(dob == "N/A"))
                        students[i].DateOfBirth = dob;
                    if (!(mobileNo == "N/A"))
                        students[i].PhoneNumber = mobileNo;
                    if (!(standard == "N/A"))
                        students[i].Standard = standard;

                    isFound = true;
                    break;
                }
            }

            if (isFound)
            {
                Console.WriteLine("Student updated..!!");
                getStudents();
            }
            else
            {
                Console.WriteLine("No such student Found!!!");
            }
        }

    }
    static void RemoveStudent(int id)
    {

        // this is class that are delete user in the table


        if (students.Count == 0)
        {
            Console.WriteLine("No such Student present!!");
        }
        else
        {

            for (int i = 0; i < students.Count; i++)
            {


                if (students[i].Id == id)
                {
                    students.RemoveAt(i);
                }
            }
            Console.WriteLine("Student deleted..!!");

            getStudents();
        }
    }
    static void getStudent(int id)
    {

        if (students.Count <= 0)
        {

            Console.WriteLine("There is no students presnet!!");
        }
        else
        {

            Student s1;
            bool isFaund = false;
            foreach (Student student in students)
            {
                if (student.Id == id)
                {
                    Console.WriteLine("=======================================");
                    Console.WriteLine("           STUDENT DETAILS             ");
                    Console.WriteLine("=======================================");
                    Console.WriteLine("ID            : {0}", student.Id);
                    Console.WriteLine("First Name    : {0}", student.FirstName);
                    Console.WriteLine("Last Name     : {0}", student.LastName);
                    Console.WriteLine("Email         : {0}", student.Email);
                    Console.WriteLine("Mobile No     : {0}", student.PhoneNumber);
                    Console.WriteLine("Class         : {0}", student.Standard);
                    Console.WriteLine("Date of Birth : {0}", student.DateOfBirth);
                    Console.WriteLine("=======================================");
                    isFaund = true;
                }
            }

            if (!isFaund)
            {
                Console.WriteLine("No such student Found...!");
            }
        }
    }
    static void getStudents()
    {
        if (students.Count > 0)
        {

            // Print table header
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("-------------------------------------------------STUDENTS-----------------------------------------------------");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("| {0,-5} | {1,-12} | {2,-12} | {3,-25} | {4,-12} | {5,-12} | {6,-10} |", "ID", "First Name", "Last Name", "Email", "DOB", "Mobile No", "Standard");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");

            foreach (Student student in students)
            {
                // Print student details
                Console.WriteLine("| {0,-5} | {1,-12} | {2,-12} | {3,-25} | {4,-12} | {5,-12} | {6,-10} |",
                                  student.Id, student.FirstName, student.LastName, student.Email, student.DateOfBirth, student.PhoneNumber, student.Standard);

            }
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
        }
        else
        {
            Console.WriteLine("No students Presents!!");
        }

    }
    // teachers
    static void AddTeacher(int id, string firstName, string lastName, string email, string dob, string mobileNo, string Profession)
    {

        // this is class that are save the user in the table
        Teacher teacher = new Teacher();
        teacher.TeacherId = id;
        teacher.FirstName = firstName;
        teacher.LastName = lastName;
        teacher.Email = email;
        teacher.DateOfJoin = dob;
        teacher.Experties = Profession;
        teacher.PhoneNumber = mobileNo;
        teachers.Add(teacher);
        Console.WriteLine("Teacher Added...!!");
        getTeachers();
    }
    static void UpdateTeacher(int id, string firstName, string lastName, string email, string dob, string mobileNo, string Profession)
    {

        if (!(teachers.Count > 0))
        {
            Console.WriteLine("There is No teachers Present");
        }
        else
        {
            bool isFound = false;
            for (int i = 0; i < teachers.Count; i++)
            {

                if (teachers[i].TeacherId == id)
                {

                    if (!(firstName == "N/A"))
                        teachers[i].FirstName = firstName;
                    if (!(lastName == "N/A"))
                        teachers[i].LastName = lastName;
                    if (!(email == "N/A"))
                        teachers[i].Email = email;
                    if (!(dob == "N/A"))
                        teachers[i].DateOfJoin = dob;
                    if (!(mobileNo == "N/A"))
                        teachers[i].PhoneNumber = mobileNo;
                    if (!(Profession == "N/A"))
                        teachers[i].Experties = Profession;

                    isFound = true;
                    break;
                }
            }

            if (isFound)
            {
                Console.WriteLine("Teacher updated..!!");
                getTeachers();
            }
            else
            {
                Console.WriteLine("No such teacher Found!!!");
            }
        }
    }
    static void RemoveTeacher(int id)
    {
        if (teachers.Count == 0)
        {
            Console.WriteLine("No such Teachers present!!");
        }
        else
        {

            for (int i = 0; i < teachers.Count; i++)
            {


                if (teachers[i].TeacherId == id)
                {
                    teachers.RemoveAt(i);
                }
            }
            Console.WriteLine("Teacher deleted..!!");

            getTeachers();
        }
    }
    static void getTeacher(int id)
    {

        if (teachers.Count <= 0)
        {

            Console.WriteLine("There is no teachers presnet!!");
        }
        else
        {

            Teacher s1;
            bool isFaund = false;
            foreach (Teacher teacher in teachers)
            {
                if (teacher.TeacherId == id)
                {
                    Console.WriteLine("=======================================");
                    Console.WriteLine("           TEACHER DETAILS             ");
                    Console.WriteLine("=======================================");
                    Console.WriteLine("ID             : {0}", teacher.TeacherId);
                    Console.WriteLine("First Name     : {0}", teacher.FirstName);
                    Console.WriteLine("Last Name      : {0}", teacher.LastName);
                    Console.WriteLine("Email          : {0}", teacher.Email);
                    Console.WriteLine("Mobile No      : {0}", teacher.PhoneNumber);
                    Console.WriteLine("Experies       : {0}", teacher.Experties);
                    Console.WriteLine("Date of Joining: {0}", teacher.DateOfJoin);
                    Console.WriteLine("=======================================");
                    isFaund = true;
                }
            }

            if (!isFaund)
            {
                Console.WriteLine("No such teacher Found...!");
            }
        }
    }
    static void getTeachers()
    {

        if (teachers.Count > 0)
        {

            // Print table header
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("-------------------------------------------------TEACHERS-----------------------------------------------------");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("| {0,-5} | {1,-12} | {2,-12} | {3,-25} | {4,-12} | {5,-12} | {6,-10} |", "ID", "First Name", "Last Name", "Email", "DOJ", "Mobile No", "Experties");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");

            foreach (Teacher teacher in teachers)
            {
                // Print student details
                Console.WriteLine("| {0,-5} | {1,-12} | {2,-12} | {3,-25} | {4,-12} | {5,-12} | {6,-10} |",
                                  teacher.TeacherId, teacher.FirstName, teacher.LastName, teacher.Email, teacher.DateOfJoin, teacher.PhoneNumber, teacher.Experties);

            }
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
        }
        else
        {
            Console.WriteLine("No Teachers Presents!!");
        }
    }
    static void Main(string[] args)
    {
        do
        {
            Console.WriteLine("1.Add student");
            Console.WriteLine("2.Remove student");
            Console.WriteLine("3.Update student");
            Console.WriteLine("4.Get student");
            Console.WriteLine("5.Get students");
            Console.WriteLine("6.Add teacher");
            Console.WriteLine("7.Remove teacher");
            Console.WriteLine("8.Update teacher");
            Console.WriteLine("9.Get teacher");
            Console.WriteLine("10.Get teachers");
            Console.WriteLine("-1.Exit");
            int choice, id;
            string firstName, lastName, email, mobileNo, dt, standard;
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);  // Read and discard the key
            }
            Console.WriteLine("Enter Option:");
            try
            {
                choice = Convert.ToInt32(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Do not Provide a non numberic values");
                Console.WriteLine(ex.Message);
                continue;
            }
            switch (choice)
            {
                case 1:
                    // provide a manually student id
                    Console.WriteLine("Enter Student Id:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    Console.WriteLine("Enter Student First Name:");
                    firstName = Console.ReadLine();
                    Console.WriteLine("Enter Student Last Name:");
                    lastName = Console.ReadLine();
                    Console.WriteLine("Enter Email:");
                    email = Console.ReadLine();
                    Console.WriteLine("Enter Mobile no:");
                    mobileNo = Console.ReadLine();
                    Console.WriteLine("Enter Class of the student:");
                    standard = Console.ReadLine();
                    Console.WriteLine("Enter student Date of Birth(DD/MM/YYYY):");
                    dt = Console.ReadLine();
                    AddStudent(id, firstName, lastName, email, dt, mobileNo, standard);
                    // call to add student method
                    break;
                case 2:
                    Console.WriteLine("Enter Student id to Remove:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                        RemoveStudent(id);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    break;
                case 3:
                    // for update student
                    Console.WriteLine("Enter Student  Id For Update:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    Console.WriteLine("(If You don't want to change the info then put the N/A)");
                    Console.WriteLine("Enter Student First Name:");
                    firstName = Console.ReadLine();
                    Console.WriteLine("Enter Student Last Name:");
                    lastName = Console.ReadLine();
                    Console.WriteLine("Enter Email:");
                    email = Console.ReadLine();
                    Console.WriteLine("Enter Mobile no:");
                    mobileNo = Console.ReadLine();
                    Console.WriteLine("Enter Class of the student:");
                    standard = Console.ReadLine();
                    Console.WriteLine("Enter student Date of Birth(DD/MM/YYYY):");
                    dt = Console.ReadLine();
                    UpdateStudent(id, firstName, lastName, email, dt, mobileNo, standard);
                    break;
                case 4:
                    Console.WriteLine("Enter Student id to Fetch:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                        getStudent(id);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    break;
                case 5:
                    getStudents();
                    break;
                // Teacher
                case 6:
                    Console.WriteLine("Enter Teacher Id:");
                    try
                    {

                        id = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    Console.WriteLine("Enter Teacher First Name:");
                    firstName = Console.ReadLine();
                    Console.WriteLine("Enter Teacher Last Name:");
                    lastName = Console.ReadLine();
                    Console.WriteLine("Enter Email:");
                    email = Console.ReadLine();
                    Console.WriteLine("Enter Mobile no:");
                    mobileNo = Console.ReadLine();
                    Console.WriteLine("Enter Experties of the Teacaher:");
                    standard = Console.ReadLine();
                    Console.WriteLine("Enter Teacher Joining Date(DD/MM/YYYY):");
                    dt = Console.ReadLine();
                    AddTeacher(id, firstName, lastName, email, dt, mobileNo, standard);

                    // call to add student method
                    break;
                case 7:
                    Console.WriteLine("Enter Teacher id to Remove:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                        RemoveTeacher(id);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    break;
                case 8:
                    //update teachers

                    Console.WriteLine("Enter Teacher Id For Update:");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    Console.WriteLine("(If You don't want to change the info then put the N/A)");
                    Console.WriteLine("Enter Teacher First Name:");
                    firstName = Console.ReadLine();
                    Console.WriteLine("Enter Teacher Last Name:");
                    lastName = Console.ReadLine();
                    Console.WriteLine("Enter Email:");
                    email = Console.ReadLine();
                    Console.WriteLine("Enter Mobile no:");
                    mobileNo = Console.ReadLine();
                    Console.WriteLine("Enter Experties Of Teacher:");
                    standard = Console.ReadLine();
                    Console.WriteLine("Enter Teacher Date of Joining(DD/MM/YYYY):");
                    dt = Console.ReadLine();
                    UpdateTeacher(id, firstName, lastName, email, dt, mobileNo, standard);
                    break;
                case 9:
                    // get teacher info
                    Console.WriteLine("Enter Teacher id to Fetch:");
                    try
                    {

                        id = Convert.ToInt32(Console.ReadLine());
                        getTeacher(id);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Do not provide a Non Numberic values!");
                        continue;
                    }
                    break;
                case 10:
                    getTeachers();
                    break;
                default:
                    Console.WriteLine("Invalid choice!!!");
                    break;
            }
        }
        while (true);
    }
}



