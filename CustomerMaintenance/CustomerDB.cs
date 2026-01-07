using System;
using System.Collections.Generic;
using System.IO;

namespace CustomerMaintenance
{
    public static class CustomerDB
    {
        // directory (ensure trailing slash)
        private const string Dir = @"C:\Users\dtharp1s\Downloads\C#\BookApps-20250819T190704Z-1-001\ExStarts-20250819T190711Z-1-001\ExStarts\Files\";
        private const string Path = Dir + "Customers.dat";

        public static void SaveCustomers(List<Customer> customers)
        {
            if (!Directory.Exists(Dir))
                Directory.CreateDirectory(Dir);

            // Write a simple binary format:
            // [int count][string first][string last][string email] ...
            using FileStream fs = new(Path, FileMode.Create, FileAccess.Write, FileShare.None);
            using BinaryWriter bw = new(fs);

            bw.Write(customers.Count);
            foreach (Customer customer in customers)
            {
                bw.Write(customer.FirstName ?? string.Empty);
                bw.Write(customer.LastName ?? string.Empty);
                bw.Write(customer.Email ?? string.Empty);
            }
        }

        public static List<Customer> GetCustomers()
        {
            List<Customer> customers = new();

            if (!Directory.Exists(Dir))
                Directory.CreateDirectory(Dir);

            if (!File.Exists(Path) || new FileInfo(Path).Length == 0)
                return customers;

            using FileStream fs = new(Path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using BinaryReader br = new(fs);

            try
            {
                int count = br.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    string first = br.ReadString();
                    string last = br.ReadString();
                    string email = br.ReadString();

                    customers.Add(new Customer(first, last, email));
                }
            }
            catch (EndOfStreamException)
            {
                // File truncated/corrupt: return what was read so far
            }

            return customers;
        }
    }
}
