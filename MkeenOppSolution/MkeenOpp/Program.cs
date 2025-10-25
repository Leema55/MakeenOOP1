using MkeenOpp.Models;
using MkeenOpp.Models.Animals;
using MkeenOpp.Models.BankAccount;
using MkeenOpp.Models.Employees;
using MkeenOpp.Models.HomeDevice;
using MkeenOpp.Models.Products;
using MkeenOpp.Models.VehicleHierarchy;

namespace MkeenOpp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1//----------------------------------------------------------------------------
            //Book book1 = new Book("Oman History", "Mohammed Ahmed", 1949, 1234567890);
            //book1.PrintInfo();
            //Book book2 = new Book("Faraj", "Hamood Al-Shukaili", 2015, 978-99969-0-9012);
            //book2.PrintInfo();
            //Book book3 = new Book("Bin Ruzaiq", "Saud Al-Mudhaffar", 1986, 978-99969-0-1234);
            //book3.PrintInfo();
            //----------------------------------------------------------------------------





            //2//----------------------------------------------------------------------------
            //StudentGrade student1 = new StudentGrade("Leema", 2019393060, new int[] { });
            //student1.AddGrade(85);
            //student1.AddGrade(90);
            //student1.PrintStudentReport();


            //StudentGrade student2 = new StudentGrade("Fatima", 2019393079, new int[] { });
            //student2.AddGrade(78);
            //student2.AddGrade(88);
            //student2.PrintStudentReport();


            //StudentGrade student3 = new StudentGrade("Hanadi", 2020393006, new int[] { });
            //student3.AddGrade(92);
            //student3.AddGrade(81);
            //student3.PrintStudentReport();




            //----------------------------------------------------------------------------
            //3//----------------------------------------------------------------------------
            //Car car1 = new Car("Toyota", "Camry", 2022, 4);
            //Truck truck1 = new Truck("Ford", "F150", 2019, 12000);

            //car1.DisplayCarInfo();
            //truck1.DisplayTruckInfo();


            //----------------------------------------------------------------------------
            //4----------------------------------------------------------------------------

            // Product p1 = new Product("Eyeliner", 13.5 , 2);
            // p1.DisplayInfo();

            // Product p2 = new Product("Lipstick", 15.600 , 3);
            // p2.DisplayInfo();

            //Product p3 = new Product("Eye shadow", 10.9 , 5);
            // p3.DisplayInfo();


            // Order order = new Order();
            // order.Products = new Product[5]; // تحديد حجم المصفوفة 
            // order.AddProduct(p1);
            // order.AddProduct(p2);
            // order.AddProduct(p3);
            // order.PrintOrder();



            //5-----------------------------------------------------------------------------------
            //List<Animal> animals = new List<Animal>()
            //{
            //    new Dog(), 
            //    new Cat(),
            //    new Cow(),
            //};

            //foreach (var animal in animals) // هنا استخدما Polymorphism قائمة فيها أنواع مختلفة  
            //{

            //    animal.MakeSound();

            //}




            //6----------------------------------------------------------------------------------------

            //BankAccount acc1 = new BankAccount("Leema" , 10000);
            //BankAccount acc2 = new BankAccount("Hanadi" , 1500);
            //BankAccount acc3 = new BankAccount("Fatima" , 800);

            //acc1.Deposit(500);
            //acc2.Deposit(700);
            //acc3.Deposit(800);


            //acc1.Withdraw(20000);
            //acc2.Withdraw(500);
            //acc3.Withdraw(100);

            //BankAccount.ShowTotalAccounts();




            //7-----------------------------------------------------------------------------------------

            //Light L = new Light(80);
            //Thermostat myThermostat = new Thermostat(28.5);

            //Cotroller lightController = new Cotroller(L);
            //Cotroller thermostatController = new Cotroller(myThermostat);

            //lightController.TurnOnDevice();
            //lightController.ShowDeviceStatus();

            //thermostatController.TurnOnDevice();
            //thermostatController.ShowDeviceStatus();

            //lightController.TurnOffDevice();
            //thermostatController.TurnOffDevice();

            //lightController.ShowDeviceStatus();
            //thermostatController.ShowDeviceStatus();





            //8----------------------------------------------------------------------------------------------


            List<Employee> employees = new List<Employee>()
        {
            new Employee("Salim", 5000),
            new Manager("Leema", 8000),
            new Developer("Mohammed" , 6000)
        };

            HR hr = new HR();
            hr.printBonuses(employees);

            Console.ReadKey();
        }


    }
    }
