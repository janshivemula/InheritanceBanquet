namespace Banquet
{
    class Banquet
    {
        public int BanquetId;
        public string BanquetName;
        public int Capacity;

        public Banquet(int id, string name, int capacity)
        {
            BanquetId = id;
            BanquetName = name;
            Capacity = capacity;
        }
        public virtual int CalculateEarnings()
        {
            return 2000;
        }
        public virtual void  Display()
        {
            Console.WriteLine("Banquet Id  : " + BanquetId);
            Console.WriteLine("Banquet Name  : " + BanquetName);
            Console.WriteLine("Banquet Capacity  : " + Capacity);
        }
    }
    class Event : Banquet
    {
        public int TotalPax;

        public Event(int id, string name, int capacity, int pax) : base(id, name, capacity)
        {
            if(pax < capacity)
            {
                TotalPax = pax;
            }
            else
            {
                Console.WriteLine("TotalPax should be less than the Capacity");
                TotalPax = Capacity;
            }
        }
        public override int CalculateEarnings()
        {
            return TotalPax * base.CalculateEarnings();
            
        }
        public override void Display()
        {
            base.Display();
            Console.WriteLine("TotalPax : " + TotalPax);
        }
    }
    class Exhibition : Banquet
    {
        public int TotalStalls;
        public int StallRent;

        public Exhibition(int id, string name, int capacity, int stalls, int rent) : base(id, name, capacity)
        {
            TotalStalls = stalls;
            StallRent = rent;
        }

        public override int CalculateEarnings()
        {
            return 2000 + (TotalStalls * StallRent);
        }
        public override void Display()
        {
            base.Display();
            Console.WriteLine("TotalStalls : " + TotalStalls);
            Console.WriteLine("Stall Rent : " + StallRent); ;

        }

        
        }
    class PartTimeEmployee : Banquet
    {
        int NoOfHours;
        int RatePerHour;
        int salary = 0;
        public PartTimeEmployee(int id, string name, int capacity, int hours, int rate) : base(id, name, capacity)
        {
            NoOfHours = hours;
            RatePerHour = rate;
        }
        public override void Display()
        {
            salary = NoOfHours * RatePerHour;
            base.Display();
            Console.WriteLine("No of Hours: " + NoOfHours);
            Console.WriteLine("Rate Per Hour: " + RatePerHour);
            Console.WriteLine("Salary: " + salary);
        }
    }
    }
 

