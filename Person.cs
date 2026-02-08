using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class Person
    {
        public string FullName {  get; set; }
        public int Id { get; private set; }
        private string name;
        public string Name { 
            get { return name;}
            set
            {
                if (value != "")
                {
                    name = value;
                }
                else {
                    Console.WriteLine("Name is null!!!");
                }

            }
            
        }
        public string Address { get; set; }
        private int age;
        
        public int Age
        {
            get {  return age; }
            set
            {
                if (value > 0)
                {
                    age = value;
                }
                else
                {
                    age = 1;
                    Console.WriteLine("Age is Invalid");
                }
            }
        
        
        }

        public Person(string name, int id, string address,int age)
        {
            Name = name;
            Id = id;
            Address = address;
            Age = age;
        }
     
    }
}
