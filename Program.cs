using System;
using System.ServiceModel;

namespace TaskHostWCF
{
    class Program
    {
        static void Main(string[] args)
        {
            using (ServiceHost host = new ServiceHost(typeof(TaskAssignmentServiceWCFTraditional.TaskService)))
            {
                host.Open();
                Console.WriteLine("WCF Service hosted. Please Enter to terminate");
                Console.ReadLine();
            }
        }
    }
}
