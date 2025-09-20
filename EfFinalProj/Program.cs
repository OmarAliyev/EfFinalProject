using EfFinalProj;
using EfFinalProj.Context;
using EfFinalProj.Exceptions;
using EfFinalProj.Helper;
using EfFinalProj.Services;
using EfFinalProj.Services.Abstract;

var context = new HospitalDbContext();

IUserService userService = new UserService(context);
IDoctorService docService = new DoctorService(context);
IPatientService patientService = new PatientService(context);
IAppointmentService appointmentService = new AppointmentService(context);

//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
DefaultObjects.Objects(context);//default hekimlerdir bir defe isledin eger programi baglasaniz bunu commentleyib isledin(Ismayıl müəllimə)
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
Console.WriteLine("Hospital Reservation System");
while (true)
{
    Console.WriteLine("\n0 - Exit");
    Console.WriteLine("1 - Sign Up");
    Console.WriteLine("2 - Sign In");
    Console.WriteLine("3 - Reset Password");
    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice. Please enter a number.");
        Thread.Sleep(1000);
        Console.Clear();
        continue;
    }
    Thread.Sleep(100);
    Console.Clear();

    switch (choice)
    {
        case 0: return;
        case 1:
            {
                var (user, password) = EfFinalProj.Helper.InputSignUpHelper.ConsoleInput();
                var otp = EfFinalProj.Helper.OtpGenerator.GenerateCode();
                EfFinalProj.Helper.EmailSender.SendCode(user.Email, otp);
                Console.Write("Enter OTP: ");
                var input = Console.ReadLine();
                if (input != otp)
                {
                    Console.WriteLine("Wrong OTP.");
                    Thread.Sleep(1000);
                    Console.Clear();
                    break;
                }
                try
                {
                    userService.SignUp(user, password);
                    EfFinalProj.Helper.EmailSender.SendEmail(user.Email);
                    Console.WriteLine("Sign up complete.");
                    break;
                }
                catch (UsingUsernameException)
                {
                    Console.WriteLine("Username already exists.");

                }
                catch (UsingEmailException)
                {
                    Console.WriteLine("Email already registered.");
                }
                catch (UsingPhoneException)
                {
                    Console.WriteLine("Phone number already registered.");
                }

                Thread.Sleep(1500);
                Console.Clear();
                break;
            }

        case 2:
            {
                var (username, password) = EfFinalProj.Helper.InputSignInHelper.ConsoleInput();
                var user = userService.SignIn(username, password);
                if (user == null)
                {
                    throw new AuthenticationException("Username or password is incorrect :(");
                }

                Console.WriteLine($"Welcome {user.Name}!");
                Thread.Sleep(1000);
                Console.Clear();

                while (true)
                {
                    Console.WriteLine("\nUser Menu:");
                    Console.WriteLine("0 - Logout");
                    Console.WriteLine("1 - Make Reservation");
                    Console.WriteLine("2 - My Appointments");
                    if (!int.TryParse(Console.ReadLine(), out int um))
                    {
                        Console.WriteLine("Invalid");
                        Thread.Sleep(800);
                        Console.Clear(); continue;
                    }
                    if (um == 0) break;
                    if (um == 1)
                    {
                        var depts = context.Departments.ToList();
                        Console.WriteLine("Departments:");
                        for (int i = 0; i < depts.Count; i++) Console.WriteLine($"{i + 1} - {depts[i].Name}");
                        Console.Write("Choose department: ");
                        if (!int.TryParse(Console.ReadLine(), out int di) || di < 1 || di > depts.Count)
                        {
                            Console.WriteLine("Invalid");
                            Thread.Sleep(800);
                            Console.Clear();
                            continue;
                        }
                        var selectedDep = depts[di - 1];

                        var doctors = context.Doctors.Where(d => d.DepartmentId == selectedDep.Id).ToList();
                        for (int i = 0; i < doctors.Count; i++) Console.WriteLine($"{i + 1} - {doctors[i].Name} {doctors[i].Surname} ({doctors[i].Experience}y)");
                        Console.Write("Choose doctor: ");
                        if (!int.TryParse(Console.ReadLine(), out int doci) || doci < 1 || doci > doctors.Count)
                        {
                            Console.WriteLine("Invalid");
                            Thread.Sleep(800);
                            Console.Clear();
                            continue;
                        }
                        var selDoc = doctors[doci - 1];

                        var slots = context.TimeSlots.Where(s => s.DoctorId == selDoc.Id).ToList();
                        for (int i = 0; i < slots.Count; i++) Console.WriteLine($"{i + 1} - {slots[i].Range} — {(slots[i].IsReserved ? "Reserved" : "Free")}");
                        Console.Write("Choose slot (by number): ");
                        if (!int.TryParse(Console.ReadLine(), out int si) || si < 1 || si > slots.Count)
                        {
                            Console.WriteLine("Invalid");
                            Thread.Sleep(800);
                            Console.Clear();
                            continue;
                        }
                        var chosen = slots[si - 1];
                        if (chosen.IsReserved)
                        {
                            Console.WriteLine("Already reserved.");
                            Thread.Sleep(800);
                            Console.Clear();
                            continue;
                        }

                        var patient = new EfFinalProj.Models.Patient { Name = user.Name, Surname = user.Surname, BirthDate = DateTime.Now.AddYears(-20) };
                        patientService.Add(patient);

                        var appointment = appointmentService.Create(selDoc.Id, patient.Id, DateTime.Now.Date, new List<int> { chosen.Id });
                        if (appointment != null)
                        {
                            EfFinalProj.Helper.EmailSender.SendEmail(user.Email);
                            Console.WriteLine("Reservation successful. Check email.");
                        }
                        else Console.WriteLine("Could not create appointment.");
                        Thread.Sleep(1500);
                        Console.Clear();
                    }
                    else if (um == 2)
                    {
                        var apps = appointmentService.GetAll().Where(a => a.Patient.Name == user.Name && a.Patient.Surname == user.Surname).ToList();
                        if (!apps.Any()) Console.WriteLine("No appointments.");
                        else
                        {
                            foreach (var a in apps)
                            {
                                Console.WriteLine($"Appointment {a.Id} - Doctor {a.Doctor.Name} {a.Doctor.Surname} Date {a.Date}");
                            }
                        }
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                }
                break;
            }
        case 3:
            {
                Console.Write("Enter email: ");
                var email = Console.ReadLine() ?? "";
                if (!userService.SendResetCode(email)) { throw new UserNotFoundException(); }
                Console.Write("Enter code: ");
                var code = Console.ReadLine() ?? "";
                Console.Write("Enter new password: ");
                var newPass = Console.ReadLine() ?? "";
                if (!userService.ResetPassword(email, code, newPass)) { throw new WrongResetCodeException(); }
                Console.WriteLine("Password changed.");
                Thread.Sleep(1500);
                Console.Clear();
                break;
            }
        default: throw new InvalidChoiceException();
    }
}
